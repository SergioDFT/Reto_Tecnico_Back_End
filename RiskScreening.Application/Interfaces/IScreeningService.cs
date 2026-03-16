using RiskScreening.Application.DTOs;

namespace RiskScreening.Application.Interfaces;

public interface IScreeningService
{
    Task<ScreeningSearchResponseDto> SearchAsync(string searchTerm);
}