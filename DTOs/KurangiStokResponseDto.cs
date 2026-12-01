
namespace InventoryApi.DTOs;

public class KurangiStokResponseDto
{
    public int Id { get; set; }
    public string NamaProduk { get; set; } = string.Empty;
    public int StokSebelum { get; set; }
    public int JumlahKeluar { get; set; }
    public int StokSesudah { get; set; }
    public string Message { get; set; } = string.Empty;
}
