using Microsoft.EntityFrameworkCore;
using PurchaseApp.Infrastructure;
using PurchaseApp.Models.DTOs;
using PurchaseApp.Models.Entities;
using PurchaseApp.Services.Interfaces;

namespace PurchaseApp.Services.Implementations;

public class SalesService : ISalesService
{
    private readonly AppDbContext _db;
    private readonly ILogger<SalesService> _logger;

    public SalesService(AppDbContext db, ILogger<SalesService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<int> CreateSaleAsync(SalesCreateDto dto)
    {
        // 1. Validate Invoice Uniqueness
        if (await _db.SalesMasters.AnyAsync(s => s.InvoiceNumber == dto.InvoiceNumber))
        {
            throw new InvalidOperationException($"Invoice Number '{dto.InvoiceNumber}' already exists.");
        }

        using var transaction = await _db.Database.BeginTransactionAsync();

        try
        {
            var salesMaster = new SalesMaster
            {
                CustomerName = dto.CustomerName,
                InvoiceNumber = dto.InvoiceNumber,
                InvoiceDate = dto.InvoiceDate,
                Status = "Posted"
            };

            decimal totalAmount = 0;
            decimal totalTax = 0;

            foreach (var line in dto.Lines)
            {
                var product = await _db.Products
                    .Include(p => p.Tax)
                    .FirstOrDefaultAsync(p => p.Id == line.ProductId);

                if (product == null || !product.IsActive)
                {
                    throw new InvalidOperationException($"Product ID {line.ProductId} is invalid or inactive.");
                }

                // 2. FIFO Stock Deduction
                decimal remainingToDeduct = line.Quantity;

                // Fetch available lots ordered by ExpiryDate (FIFO)
                var availableLots = await _db.InventoryStocks
                    .Where(s => s.ProductId == line.ProductId && s.Quantity > 0)
                    .OrderBy(s => s.ExpiryDate)
                    .ToListAsync();

                decimal totalAvailable = availableLots.Sum(l => l.Quantity);

                if (totalAvailable < line.Quantity)
                {
                    throw new InvalidOperationException($"Insufficient stock for product '{product.Name}'. Available: {totalAvailable}, Requested: {line.Quantity}");
                }

                foreach (var lot in availableLots)
                {
                    if (remainingToDeduct <= 0) break;

                    decimal deduction = Math.Min(lot.Quantity, remainingToDeduct);
                    lot.Quantity -= deduction;
                    lot.LastUpdated = DateTime.UtcNow;
                    remainingToDeduct -= deduction;
                }

                // 3. Line Calculations
                decimal taxPercentage = product.Tax?.Percentage ?? 0;
                decimal lineSubTotal = line.Quantity * line.Rate;
                decimal lineTax = (lineSubTotal * taxPercentage) / 100;
                decimal lineNet = lineSubTotal + lineTax;

                var salesDetail = new SalesDetail
                {
                    ProductId = line.ProductId,
                    Quantity = line.Quantity,
                    Rate = line.Rate,
                    TaxPercentage = taxPercentage,
                    TaxAmount = lineTax,
                    LineTotal = lineSubTotal,
                    NetAmount = lineNet
                };

                salesMaster.SalesDetails.Add(salesDetail);

                totalAmount += lineSubTotal;
                totalTax += lineTax;
            }

            salesMaster.TotalAmount = totalAmount;
            salesMaster.TaxAmount = totalTax;
            salesMaster.NetAmount = totalAmount + totalTax;

            _db.SalesMasters.Add(salesMaster);
            await _db.SaveChangesAsync();

            await transaction.CommitAsync();
            return salesMaster.Id;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Error creating sale");
            throw;
        }
    }

    public async Task<IEnumerable<SalesMaster>> GetAllSalesAsync()
    {
        return await _db.SalesMasters
            .AsNoTracking()
            .OrderByDescending(s => s.InvoiceDate)
            .ToListAsync();
    }

    public async Task<SalesMaster?> GetSaleDetailAsync(int id)
    {
        return await _db.SalesMasters
            .AsNoTracking()
            .Include(s => s.SalesDetails)
                .ThenInclude(d => d.Product)
            .FirstOrDefaultAsync(s => s.Id == id);
    }
}
