using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RiskScreening.Infrastructure.Data.Entities;

[Index("ApiKey", Name = "IX_ApiClients_ApiKey", IsUnique = true)]
public partial class ApiClient
{
    [Key]
    public int Id { get; set; }

    [StringLength(150)]
    public string ClientName { get; set; } = null!;

    [StringLength(200)]
    public string ApiKey { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }
}
