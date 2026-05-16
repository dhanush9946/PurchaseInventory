using Microsoft.EntityFrameworkCore;
using PurchaseApp.Infrastructure;
using PurchaseApp.Models.DTOs;
using PurchaseApp.Models.Entities;
using PurchaseApp.Services.Interfaces;

namespace PurchaseApp.Services.Implementations;

public class SupplierService : ISupplierService
{
    private readonly AppDbContext _db;

    public SupplierService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Supplier>> GetAllAsync()
    {
        return await _db.Suppliers
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<Supplier?> GetByIdAsync(int id)
    {
        return await _db.Suppliers
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<int> CreateAsync(SupplierCreateDto dto)
    {
        bool codeExists = await _db.Suppliers
            .AnyAsync(s => s.Code.ToLower() == dto.Code.ToLower());

        if (codeExists)
        {
            throw new InvalidOperationException("A supplier with this code already exists.");
        }

        var supplier = new Supplier
        {
            Code = dto.Code,
            Name = dto.Name,
            ContactPhone = dto.ContactPhone,
            IsActive = true
        };

        _db.Suppliers.Add(supplier);
        await _db.SaveChangesAsync();

        return supplier.Id;
    }

    public async Task UpdateAsync(SupplierEditDto dto)
    {
        var supplier = await _db.Suppliers.FindAsync(dto.Id);

        if (supplier == null)
        {
            throw new InvalidOperationException("Supplier not found.");
        }

        bool codeExists = await _db.Suppliers
            .AnyAsync(s => s.Id != dto.Id && s.Code.ToLower() == dto.Code.ToLower());

        if (codeExists)
        {
            throw new InvalidOperationException("Another supplier with this code already exists.");
        }

        supplier.Code = dto.Code;
        supplier.Name = dto.Name;
        supplier.ContactPhone = dto.ContactPhone;
        supplier.IsActive = dto.IsActive;

        await _db.SaveChangesAsync();
    }

    public async Task SoftDeleteAsync(int id)
    {
        var supplier = await _db.Suppliers.FindAsync(id);

        if (supplier == null)
        {
            throw new InvalidOperationException("Supplier not found.");
        }

        // Check if the supplier has been used in any purchase transactions
        bool usedInPurchases = await _db.PurchaseMasters
            .AnyAsync(pm => pm.SupplierId == id);

        if (usedInPurchases)
        {
            throw new InvalidOperationException("Cannot deactivate this supplier because they are linked to existing purchase records.");
        }

        supplier.IsActive = false;
        await _db.SaveChangesAsync();
    }
}
