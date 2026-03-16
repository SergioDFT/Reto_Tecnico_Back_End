using Microsoft.EntityFrameworkCore;
using RiskScreening.Application.DTOs;
using RiskScreening.Application.Interfaces;
using RiskScreening.Infrastructure.Data.Context;
using RiskScreening.Infrastructure.Data.Entities;

namespace RiskScreening.Infrastructure.Services;

public class ProviderService : IProviderService
{
    private readonly RiskScreeningDbContext _db;

    public ProviderService(RiskScreeningDbContext db)
    {
        _db = db;
    }

    public async Task<List<ProviderResponseDto>> GetAllAsync()
    {
        return await _db.Providers
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.LastModifiedAt)
            .Select(x => new ProviderResponseDto
            {
                Id = x.Id,
                BusinessName = x.BusinessName,
                TradeName = x.TradeName,
                TaxId = x.TaxId,
                Phone = x.Phone,
                Email = x.Email,
                Website = x.Website,
                AddressLine = x.AddressLine,
                Country = x.Country,
                AnnualBillingUsd = x.AnnualBillingUsd,
                LastModifiedAt = x.LastModifiedAt
            })
            .ToListAsync();
    }

    public async Task<ProviderResponseDto?> GetByIdAsync(int id)
    {
        return await _db.Providers
            .Where(x => x.Id == id && !x.IsDeleted)
            .Select(x => new ProviderResponseDto
            {
                Id = x.Id,
                BusinessName = x.BusinessName,
                TradeName = x.TradeName,
                TaxId = x.TaxId,
                Phone = x.Phone,
                Email = x.Email,
                Website = x.Website,
                AddressLine = x.AddressLine,
                Country = x.Country,
                AnnualBillingUsd = x.AnnualBillingUsd,
                LastModifiedAt = x.LastModifiedAt
            })
            .FirstOrDefaultAsync();
    }

    public async Task<ProviderResponseDto> CreateAsync(ProviderCreateRequestDto request)
    {
        var entity = new Provider
        {
            BusinessName = request.BusinessName,
            TradeName = request.TradeName,
            TaxId = request.TaxId,
            Phone = request.Phone,
            Email = request.Email,
            Website = request.Website,
            AddressLine = request.AddressLine,
            Country = request.Country,
            AnnualBillingUsd = request.AnnualBillingUsd,
            LastModifiedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        _db.Providers.Add(entity);
        await _db.SaveChangesAsync();

        return new ProviderResponseDto
        {
            Id = entity.Id,
            BusinessName = entity.BusinessName,
            TradeName = entity.TradeName,
            TaxId = entity.TaxId,
            Phone = entity.Phone,
            Email = entity.Email,
            Website = entity.Website,
            AddressLine = entity.AddressLine,
            Country = entity.Country,
            AnnualBillingUsd = entity.AnnualBillingUsd,
            LastModifiedAt = entity.LastModifiedAt
        };
    }

    public async Task<ProviderResponseDto?> UpdateAsync(int id, ProviderUpdateRequestDto request)
    {
        var entity = await _db.Providers.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        if (entity == null) return null;

        entity.BusinessName = request.BusinessName;
        entity.TradeName = request.TradeName;
        entity.TaxId = request.TaxId;
        entity.Phone = request.Phone;
        entity.Email = request.Email;
        entity.Website = request.Website;
        entity.AddressLine = request.AddressLine;
        entity.Country = request.Country;
        entity.AnnualBillingUsd = request.AnnualBillingUsd;
        entity.LastModifiedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return new ProviderResponseDto
        {
            Id = entity.Id,
            BusinessName = entity.BusinessName,
            TradeName = entity.TradeName,
            TaxId = entity.TaxId,
            Phone = entity.Phone,
            Email = entity.Email,
            Website = entity.Website,
            AddressLine = entity.AddressLine,
            Country = entity.Country,
            AnnualBillingUsd = entity.AnnualBillingUsd,
            LastModifiedAt = entity.LastModifiedAt
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _db.Providers.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        if (entity == null) return false;

        entity.IsDeleted = true;
        entity.LastModifiedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return true;
    }
}