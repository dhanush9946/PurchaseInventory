using PurchaseApp.Models.DTOs;
using PurchaseApp.Models.Entities;

namespace PurchaseApp.Services.Interfaces;

public interface ISupplierService
{
    Task<IEnumerable<Supplier>> GetAllAsync();
    Task<Supplier?> GetByIdAsync(int id);
    Task<int> CreateAsync(SupplierCreateDto dto);
    Task UpdateAsync(SupplierEditDto dto);
    Task SoftDeleteAsync(int id);
}
