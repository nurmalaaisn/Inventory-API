using System.ComponentModel.DataAnnotations;

namespace InventoryApi.DTOs;

public class CreateTransactionItemRequest
{
    [Range(1, int.MaxValue,
        ErrorMessage = "ProductId harus lebih besar dari 0.")]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "Quantity minimal 1.")]
    public int Quantity { get; set; }
}
