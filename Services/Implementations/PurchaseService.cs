using Microsoft.EntityFrameworkCore;
using PurchaseApp.Infrastructure;
using PurchaseApp.Models.Entities;
using PurchaseApp.Models.DTOs;
using PurchaseApp.Services.Interfaces;

namespace PurchaseApp.Services.Implementations;

public class PurchaseService : IPurchaseService
{
    private readonly AppDbContext _db;

    public PurchaseService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<int> CreatePurchaseAsync(PurchaseCreateDto dto)
    {
        // =========================
        // BASIC VALIDATION
        // =========================

        if (dto.Lines == null || !dto.Lines.Any())
        {
            throw new InvalidOperationException(
                "At least one line item is required.");
        }

        bool invoiceExists = await _db.PurchaseMasters
            .AnyAsync(x => x.InvoiceNumber == dto.InvoiceNumber);

        if (invoiceExists)
        {
            throw new InvalidOperationException(
                "Invoice number already exists.");
        }

        // =========================
        // DUPLICATE PRODUCT + LOT
        // SAME INVOICE VALIDATION
        // =========================

        var duplicateCheck = dto.Lines
            .GroupBy(x => new
            {
                x.ProductId,
                x.LotNumber
            })
            .Any(g => g.Count() > 1);

        if (duplicateCheck)
        {
            throw new InvalidOperationException(
                "Duplicate Product + Lot found in same invoice.");
        }

        // =========================
        // LOAD PRODUCTS ONCE
        // =========================

        var productIds = dto.Lines
            .Select(x => x.ProductId)
            .Distinct()
            .ToList();

        var products = await _db.Products
            .Include(x => x.Tax)
            .Where(x => productIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id);

        // =========================
        // LINE VALIDATION
        // =========================

        foreach (var line in dto.Lines)
        {
            // Lot validation
            if (string.IsNullOrWhiteSpace(line.LotNumber))
            {
                throw new InvalidOperationException(
                    "Lot number is required.");
            }

            // Expiry validation
            if (line.ExpiryDate <= dto.InvoiceDate)
            {
                throw new InvalidOperationException(
                    "Expiry date must be greater than invoice date.");
            }

            // Quantity validation
            if (line.Quantity <= 0)
            {
                throw new InvalidOperationException(
                    "Quantity must be greater than zero.");
            }

            // Rate validation
            if (line.Rate < 0)
            {
                throw new InvalidOperationException(
                    "Rate cannot be negative.");
            }

            // Discount validation
            if (line.DiscountAmount < 0)
            {
                throw new InvalidOperationException(
                    "Discount cannot be negative.");
            }

            // Product existence validation
            if (!products.ContainsKey(line.ProductId))
            {
                throw new InvalidOperationException(
                    "Product not found.");
            }

            var product = products[line.ProductId];

            // Product active validation
            if (!product.IsActive)
            {
                throw new InvalidOperationException(
                    $"{product.Name} is inactive.");
            }
        }

        // =========================
        // CREATE PURCHASE MASTER
        // =========================

        var purchaseMaster = new PurchaseMaster
        {
            SupplierId = dto.SupplierId,
            InvoiceNumber = dto.InvoiceNumber,
            InvoiceDate = dto.InvoiceDate,
            Status = "Draft"
        };

        var purchaseDetails = new List<PurchaseDetail>();

        decimal totalAmount = 0;
        decimal totalTax = 0;
        decimal netAmount = 0;

        // =========================
        // CALCULATE LINE VALUES
        // =========================

        foreach (var line in dto.Lines)
        {
            var product = products[line.ProductId];

            decimal taxPercentage =
                product.Tax?.Percentage ?? 0;

            decimal lineTotal =
                (line.Quantity * line.Rate)
                - line.DiscountAmount;

            decimal taxAmount =
                Math.Round(
                    lineTotal * taxPercentage / 100,
                    2);

            decimal lineNetAmount =
                lineTotal + taxAmount;

            purchaseDetails.Add(new PurchaseDetail
            {
                ProductId = line.ProductId,
                LotNumber = line.LotNumber,
                ExpiryDate = line.ExpiryDate,
                Quantity = line.Quantity,
                Rate = line.Rate,
                DiscountAmount = line.DiscountAmount,
                TaxPercentage = taxPercentage,
                TaxAmount = taxAmount,
                LineTotal = lineTotal,
                NetAmount = lineNetAmount
            });

            totalAmount += lineTotal;
            totalTax += taxAmount;
            netAmount += lineNetAmount;
        }

        // =========================
        // MASTER TOTALS
        // =========================

        purchaseMaster.TotalAmount = totalAmount;
        purchaseMaster.TaxAmount = totalTax;
        purchaseMaster.NetAmount = netAmount;

        // =========================
        // BEGIN TRANSACTION
        // =========================

        await using var transaction =
            await _db.Database.BeginTransactionAsync();

        try
        {
            // =========================
            // SAVE PURCHASE MASTER
            // =========================

            _db.PurchaseMasters.Add(purchaseMaster);

            await _db.SaveChangesAsync();

            // =========================
            // SAVE PURCHASE DETAILS
            // =========================

            foreach (var detail in purchaseDetails)
            {
                detail.PurchaseMasterId =
                    purchaseMaster.Id;
            }

            _db.PurchaseDetails.AddRange(purchaseDetails);

            await _db.SaveChangesAsync();

            // =========================
            // UPDATE INVENTORY
            // =========================

            foreach (var detail in purchaseDetails)
            {
                var stock = await _db.InventoryStocks
                    .FirstOrDefaultAsync(x =>
                        x.ProductId == detail.ProductId &&
                        x.LotNumber == detail.LotNumber);

                if (stock == null)
                {
                    stock = new InventoryStock
                    {
                        ProductId = detail.ProductId,
                        LotNumber = detail.LotNumber,
                        ExpiryDate = detail.ExpiryDate,
                        Quantity = detail.Quantity
                    };

                    _db.InventoryStocks.Add(stock);
                }
                else
                {
                    stock.Quantity += detail.Quantity;
                    stock.LastUpdated = DateTime.UtcNow;
                }
            }

            // =========================
            // MARK AS POSTED
            // =========================

            purchaseMaster.Status = "Posted";

            // =========================
            // FINAL SAVE
            // =========================

            await _db.SaveChangesAsync();

            // =========================
            // COMMIT TRANSACTION
            // =========================

            await transaction.CommitAsync();

            return purchaseMaster.Id;
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}