using InventoryApi.DTOs;
using InventoryApi.Models;

namespace InventoryApi.Services.POS.Interfaces;

public interface ITransactionService
{
    Task<List<Transaction>> GetAllAsync(int userId);

    Task<Transaction?> GetByIdAsync(int id, int userId);

    Task<Transaction> CreateAsync(
        CreateTransactionRequest request,
        int userId
    );
}