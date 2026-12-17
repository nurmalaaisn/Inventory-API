using InventoryApi.Data;
using InventoryApi.DTOs;
using InventoryApi.Models;
using InventoryApi.Repositories.Interfaces;
using InventoryApi.Repositories.POS.Interfaces;
using InventoryApi.Services.POS.Interfaces;

namespace InventoryApi.Services.POS;

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IProdukRepository _produkRepository;
    private readonly AppDbContext _context;

    public TransactionService(
        ITransactionRepository transactionRepository,
        IProdukRepository produkRepository,
        AppDbContext context)
    {
        _transactionRepository = transactionRepository;
        _produkRepository = produkRepository;
        _context = context;
    }

    public async Task<List<Transaction>> GetAllAsync(int userId)
    {
        return await _transactionRepository.GetAllAsync(userId);
    }

    public async Task<Transaction?> GetByIdAsync(int id, int userId)
    {
        if (id <= 0)
            return null;

        return await _transactionRepository.GetByIdAsync(id, userId);
    }

    public async Task<Transaction> CreateAsync(
        CreateTransactionRequest request,
        int userId)
    {
        // 1. Validasi user dan daftar produk.
        if (userId <= 0)
            throw new InvalidOperationException("User tidak valid.");

        if (request.Items == null || request.Items.Count == 0)
            throw new InvalidOperationException(
                "Minimal harus ada satu produk."
            );

        // 2. Cegah produk yang sama dimasukkan dua kali.
        if (request.Items
            .GroupBy(item => item.ProductId)
            .Any(group => group.Count() > 1))
        {
            throw new InvalidOperationException(
                "Produk yang sama tidak boleh dimasukkan dua kali."
            );
        }

        // 3. Mulai database transaction.
        await using var dbTransaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            var transaction = new Transaction
            {
                UserId = userId,
                TransactionDate = DateTime.UtcNow,
                PaymentMethod = request.PaymentMethod,
                Status = "Completed"
            };

            // 4. Ambil produk dan periksa stok.
            foreach (var item in request.Items)
            {
                if (item.Quantity <= 0)
                {
                    throw new InvalidOperationException(
                        "Quantity minimal harus 1."
                    );
                }

                var produk = await _produkRepository.GetByIdAsync(
                    item.ProductId
                );

                if (produk == null)
                {
                    throw new InvalidOperationException(
                        $"Produk dengan ID {item.ProductId} tidak ditemukan."
                    );
                }

                if (produk.Stok < item.Quantity)
                {
                    throw new InvalidOperationException(
                        $"Stok produk {produk.NamaProduk} tidak mencukupi."
                    );
                }

                // 5. Kurangi stok produk.
                produk.Stok -= item.Quantity;

                // 6. Hitung subtotal.
                var subTotal = produk.Harga * item.Quantity;

                // 7. Buat detail transaksi.
                transaction.Details.Add(new TransactionDetail
                {
                    ProductId = produk.Id,
                    ProductName = produk.NamaProduk,
                    UnitPrice = produk.Harga,
                    Quantity = item.Quantity,
                    SubTotal = subTotal
                });

                // 8. Tambahkan ke total transaksi.
                transaction.TotalAmount += subTotal;
            }

            // 9. Tambahkan transaksi ke repository.
            await _transactionRepository.AddAsync(transaction);

            // 10. Simpan perubahan stok dan transaksi sekaligus.
            await _context.SaveChangesAsync();

            // 11. Jika berhasil, commit.
            await dbTransaction.CommitAsync();

            return transaction;
        }
        catch
        {
            // Jika gagal, batalkan seluruh perubahan database.
            await dbTransaction.RollbackAsync();

            throw;
        }
    }
}