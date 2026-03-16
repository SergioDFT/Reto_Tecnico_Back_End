using RiskScreening.Application.DTOs;

namespace RiskScreening.Application.Interfaces;

public interface IProviderService
{
    Task<List<ProviderResponseDto>> GetAllAsync();
    Task<ProviderResponseDto?> GetByIdAsync(int id);
    Task<ProviderResponseDto> CreateAsync(ProviderCreateRequestDto request);
    Task<ProviderResponseDto?> UpdateAsync(int id, ProviderUpdateRequestDto request);
    Task<bool> DeleteAsync(int id);
}