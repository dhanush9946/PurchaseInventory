using PurchaseApp.Models.DTOs;
using PurchaseApp.Models.Entities;

namespace PurchaseApp.Services.Interfaces;

public interface ISalesService
{
    Task<int> CreateSaleAsync(SalesCreateDto dto);
    Task<IEnumerable<SalesMaster>> GetAllSalesAsync();
    Task<SalesMaster?> GetSaleDetailAsync(int id);
}
