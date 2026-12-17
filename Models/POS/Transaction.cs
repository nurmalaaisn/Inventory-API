namespace InventoryApi.Models;

public class Transaction
{
    public int Id { get; set; }
    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
    public decimal TotalAmount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string Status { get; set; } = "Completed";

    // Relasi ke User (pembeli)
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    // Relasi ke detail transaksi
    public ICollection<TransactionDetail> Details { get; set; }
        = new List<TransactionDetail>();
}
