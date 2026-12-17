using InventoryApi.Models;

namespace InventoryApi.Repositories.POS.Interfaces;

public interface ITransactionRepository
{
    Task<List<Transaction>> GetAllAsync(int userId);
    Task<Transaction?> GetByIdAsync(int id, int userId);
    Task AddAsync(Transaction transaction);
    Task UpdateAsync(Transaction transaction);
}