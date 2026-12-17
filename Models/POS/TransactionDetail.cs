using System.Text.Json.Serialization;

namespace InventoryApi.Models;

public class TransactionDetail
{
    public int Id { get; set; }

    // Relasi ke transaksi
    public int TransactionId { get; set; }
    [JsonIgnore]
    public Transaction? Transaction { get; set; }

    // Relasi ke produk Inventory
    public int ProductId { get; set; }
    public Produk Produk { get; set; } = null!;

    // Snapshot data produk saat dibeli
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal SubTotal { get; set; }
}
