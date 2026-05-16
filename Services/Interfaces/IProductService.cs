using PurchaseApp.Models.DTOs;
using PurchaseApp.Models.Entities;

namespace PurchaseApp.Services.Interfaces;

public interface IProductService
{
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<int> CreateAsync(ProductCreateDto dto);
    Task UpdateAsync(ProductEditDto dto);
    Task SoftDeleteAsync(int id);
}
