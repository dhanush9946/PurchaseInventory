using Microsoft.EntityFrameworkCore;
using PurchaseApp.Infrastructure;
using PurchaseApp.Models.DTOs;
using PurchaseApp.Models.Entities;
using PurchaseApp.Services.Interfaces;

namespace PurchaseApp.Services.Implementations;

public class ProductService : IProductService
{
    private readonly AppDbContext _db;

    public ProductService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _db.Products
            .Include(p => p.Tax)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _db.Products
            .Include(p => p.Tax)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<int> CreateAsync(ProductCreateDto dto)
    {
        bool codeExists = await _db.Products
            .AnyAsync(p => p.Code.ToLower() == dto.Code.ToLower());

        if (codeExists)
        {
            throw new InvalidOperationException("A product with this code already exists.");
        }

        var product = new Product
        {
            Code = dto.Code,
            Name = dto.Name,
            Category = dto.Category,
            CostPrice = dto.CostPrice,
            SellingPrice = dto.SellingPrice,
            TaxId = dto.TaxId,
            IsLotTracking = dto.IsLotTracking,
            IsActive = true
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        return product.Id;
    }

    public async Task UpdateAsync(ProductEditDto dto)
    {
        var product = await _db.Products.FindAsync(dto.Id);

        if (product == null)
        {
            throw new InvalidOperationException("Product not found.");
        }

        bool codeExists = await _db.Products
            .AnyAsync(p => p.Id != dto.Id && p.Code.ToLower() == dto.Code.ToLower());

        if (codeExists)
        {
            throw new InvalidOperationException("Another product with this code already exists.");
        }

        product.Code = dto.Code;
        product.Name = dto.Name;
        product.Category = dto.Category;
        product.CostPrice = dto.CostPrice;
        product.SellingPrice = dto.SellingPrice;
        product.TaxId = dto.TaxId;
        product.IsLotTracking = dto.IsLotTracking;
        product.IsActive = dto.IsActive;

        await _db.SaveChangesAsync();
    }

    public async Task SoftDeleteAsync(int id)
    {
        var product = await _db.Products.FindAsync(id);

        if (product == null)
        {
            throw new InvalidOperationException("Product not found.");
        }

        // Check if the product has been used in any purchase transactions
        bool usedInPurchases = await _db.PurchaseDetails
            .AnyAsync(pd => pd.ProductId == id);

        if (usedInPurchases)
        {
            throw new InvalidOperationException("Cannot deactivate this product because it is linked to existing purchase records.");
        }

        product.IsActive = false;
        await _db.SaveChangesAsync();
    }
}
