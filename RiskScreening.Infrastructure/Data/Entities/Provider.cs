using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RiskScreening.Infrastructure.Data.Entities;

public partial class Provider
{
    [Key]
    public int Id { get; set; }

    [StringLength(200)]
    public string BusinessName { get; set; } = null!;

    [StringLength(200)]
    public string? TradeName { get; set; }

    [StringLength(11)]
    public string TaxId { get; set; } = null!;

    [StringLength(30)]
    public string? Phone { get; set; }

    [StringLength(150)]
    public string? Email { get; set; }

    [StringLength(250)]
    public string? Website { get; set; }

    [StringLength(250)]
    public string? AddressLine { get; set; }

    [StringLength(100)]
    public string Country { get; set; } = null!;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? AnnualBillingUsd { get; set; }

    public DateTime LastModifiedAt { get; set; }

    public bool IsDeleted { get; set; }
}