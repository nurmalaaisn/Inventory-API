using System.ComponentModel.DataAnnotations;

namespace InventoryApi.DTOs;

public class AssignKategoriDto
{
    [Required]
    [MinLength(1)]
    public List<int> KategoriIds { get; set; } = new();
}
