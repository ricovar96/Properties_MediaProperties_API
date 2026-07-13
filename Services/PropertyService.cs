using System.Data;
using Microsoft.EntityFrameworkCore;
using Properties_MediaProperties_API.Data;
using Properties_MediaProperties_API.Entities;
using Properties_MediaProperties_API.Models;

namespace Properties_MediaProperties_API.Services;

public class PropertyService
{
    private readonly RealStateDbContext _context;

    public PropertyService(RealStateDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Property>> SearchPropertiesAsync(
        string? status,
        string? city,
        string? propertyType,
        string? propertySubType,
        decimal? minPrice,
        decimal? maxPrice,
        int? beds,
        decimal? baths,
        int page,
        int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _context.Properties
            .AsNoTracking()
            .Where(x => x.IsActive && x.IsVisibleOnWebsite);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.StandardStatus == status || x.MlsStatus == status);

        if (!string.IsNullOrWhiteSpace(city))
            query = query.Where(x => x.City == city.ToUpper());

        if (!string.IsNullOrWhiteSpace(propertyType))
            query = query.Where(x => x.PropertyType == propertyType);

        if (!string.IsNullOrWhiteSpace(propertySubType))
            query = query.Where(x => x.PropertySubType == propertySubType);

        if (minPrice.HasValue)
            query = query.Where(x => x.ListPrice >= minPrice);

        if (maxPrice.HasValue)
            query = query.Where(x => x.ListPrice <= maxPrice);

        if (beds.HasValue)
            query = query.Where(x => x.BedroomsTotal >= beds);

        if (baths.HasValue)
            query = query.Where(x => x.BathroomsTotal >= baths);

        var total = await query.CountAsync();

        var items = await query
            .OrderByDescending(x => x.ModificationTimestamp ?? x.UpdatedDate ?? x.CreatedDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Property>
        {
            Page = page,
            TotalCount = total,
            PageSize = pageSize,
            Items = items
        };
    }

    public async Task<Property?> GetPropertyByListingKeyAsync(string listingKey)
    {
        return await _context.Properties
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.ListingKey == listingKey &&
                x.IsActive &&
                x.IsVisibleOnWebsite);
    }

    public async Task<PagedResult<PropertyMediaDto>> GetPropertyMediaAsync(
     string? listingKey,
     int page = 1,
     int pageSize = 100)
    {
        if (string.IsNullOrWhiteSpace(listingKey))
        {
            return new PagedResult<PropertyMediaDto>
            {
                Items = new List<PropertyMediaDto>(),
                TotalCount = 0,
                Page = page,
                PageSize = pageSize
            };
        }

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _context.PropertyMedia
            .AsNoTracking()
            .Where(x => x.IsActive && x.ListingKey == listingKey);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(x => x.MediaOrder ?? 9999)
            .ThenBy(x => x.MediaId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new PropertyMediaDto
            {
                MediaId = x.MediaId,
                ListingKey = x.ListingKey,
                ListingId = x.ListingId,
                MediaKey = x.MediaKey,
                MediaCategory = x.MediaCategory,
                MediaUrl = x.MediaUrl,
                MimeType = x.MimeType,
                MediaOrder = x.MediaOrder,
                ShortDescription = x.ShortDescription,
                Permission = x.Permission,
                IsPrimary = x.IsPrimary,
                IsActive = x.IsActive,
                ModificationTimestamp = x.ModificationTimestamp,
                CreatedDate = x.CreatedDate,
                UpdatedDate = x.UpdatedDate
            })
            .ToListAsync();

        return new PagedResult<PropertyMediaDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

}
