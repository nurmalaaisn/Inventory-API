
using InventoryApi.DTOs;

namespace InventoryApi.Services.Interfaces;

public interface IKategoriService
{
    Task<List<KategoriResponseDto>> GetAllAsync();

    Task<KategoriResponseDto> CreateAsync(CreateKategoriDto dto);

    Task<KategoriDetailResponseDto> GetDetailAsync(int id);
    Task<KategoriResponseDto> UpdateAsync(int id, UpdateKategoriDto dto);
    Task DeleteAsync(int id);
}
