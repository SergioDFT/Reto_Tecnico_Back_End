namespace RiskScreening.Application.DTOs;

public class ScreeningSearchRequestDto
{
    public string SearchTerm { get; set; } = string.Empty;
}

public class ScreeningItemDto
{
    public string? EntityName { get; set; }
    public string? Jurisdiction { get; set; }
    public string? LinkedTo { get; set; }
    public string? DataFrom { get; set; }
}

public class ScreeningSearchResponseDto
{
    public string Source { get; set; } = "Offshore Leaks";
    public int Hits { get; set; }
    public List<ScreeningItemDto> Data { get; set; } = new();
}