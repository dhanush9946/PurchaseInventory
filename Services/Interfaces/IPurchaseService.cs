using PurchaseApp.Models.DTOs;

namespace PurchaseApp.Services.Interfaces;

public interface IPurchaseService
{
    Task<int> CreatePurchaseAsync(PurchaseCreateDto dto);
}