using System.ComponentModel.DataAnnotations;

namespace InventoryApi.DTOs;

public class UpdateKategoriDto
{
    [Required]
    [MaxLength(100)]
    public string NamaKategori { get; set; } = string.Empty;
}