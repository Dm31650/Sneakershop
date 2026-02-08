
using SneakerShop.DTOs;

namespace SneakerShop.Repositories;

public interface ISneakerRepository
{
    Task<List<SneakerReadDto>> GetAllAsync(string? search, int? brandId, int? categoryId, decimal? minPrice, decimal? maxPrice);
    Task<SneakerReadDto?> GetByIdAsync(int id);

    Task<int> CreateAsync(SneakerCreateDto dto);
    Task<bool> UpdateAsync(int id, SneakerUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}
