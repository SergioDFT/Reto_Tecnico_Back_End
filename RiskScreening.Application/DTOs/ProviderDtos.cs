namespace RiskScreening.Application.DTOs;

public class ProviderCreateRequestDto
{
    public string BusinessName { get; set; } = string.Empty;
    public string? TradeName { get; set; }
    public string TaxId { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    public string? AddressLine { get; set; }
    public string Country { get; set; } = string.Empty;
    public decimal? AnnualBillingUsd { get; set; }
}

public class ProviderUpdateRequestDto
{
    public string BusinessName { get; set; } = string.Empty;
    public string? TradeName { get; set; }
    public string TaxId { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    public string? AddressLine { get; set; }
    public string Country { get; set; } = string.Empty;
    public decimal? AnnualBillingUsd { get; set; }
}

public class ProviderResponseDto
{
    public int Id { get; set; }
    public string BusinessName { get; set; } = string.Empty;
    public string? TradeName { get; set; }
    public string TaxId { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    public string? AddressLine { get; set; }
    public string Country { get; set; } = string.Empty;
    public decimal? AnnualBillingUsd { get; set; }
    public DateTime LastModifiedAt { get; set; }
}