using System.ComponentModel.DataAnnotations;

namespace InventoryApi.DTOs;

public class CreateTransactionRequest
{
    [Required(ErrorMessage = "Payment method wajib diisi.")]
    public string PaymentMethod { get; set; } = string.Empty;

    [Required(ErrorMessage = "Items wajib diisi.")]
    [MinLength(1, ErrorMessage = "Minimal harus ada satu produk.")]
    public List<CreateTransactionItemRequest> Items { get; set; }
        = new List<CreateTransactionItemRequest>();
}
