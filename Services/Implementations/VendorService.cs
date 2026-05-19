using GaragePro.Data;
using GaragePro.DTOs.Requests;
using GaragePro.DTOs.Responses;
using GaragePro.Helpers;
using GaragePro.Models;
using GaragePro.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GaragePro.Services.Implementations;

public class VendorService : IVendorService
{
    private readonly AppDbContext _context;

    public VendorService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse> GetAllAsync()
    {
        var vendors = await _context.Vendors
            .OrderBy(x => x.VendorName)
            .Select(MapVendor())
            .ToListAsync();

        return ApiResponse.Ok("Vendors retrieved successfully.", vendors);
    }

    public async Task<ApiResponse> GetByIdAsync(int id)
    {
        var vendor = await _context.Vendors
            .Where(x => x.VendorId == id)
            .Select(MapVendor())
            .FirstOrDefaultAsync();

        return vendor is null
            ? ApiResponse.Fail("Vendor not found.")
            : ApiResponse.Ok("Vendor retrieved successfully.", vendor);
    }

    public async Task<ApiResponse> GetHistoryAsync(int id, PagedQuery query)
    {
        var vendorExists = await _context.Vendors.AnyAsync(x => x.VendorId == id);
        if (!vendorExists)
        {
            return ApiResponse.Fail("Vendor not found.");
        }

        var baseQuery = _context.Purchases
            .Where(p => p.VendorId == id)
            .AsQueryable();

        var totalCount = await baseQuery.CountAsync();

        // Sort
        baseQuery = query.SortAscending
            ? baseQuery.OrderBy(p => p.PurchaseDate)
            : baseQuery.OrderByDescending(p => p.PurchaseDate);

        var items = await baseQuery
            .Skip((query.SafePage - 1) * query.SafePageSize)
            .Take(query.SafePageSize)
            .Select(p => new PurchaseResponse
            {
                Id = p.PurchaseId,
                VendorId = id,
                PurchaseDate = p.PurchaseDate,
                PurchaseTotal = p.PurchaseTotal,
                Notes = null,
                Items = new List<PurchaseItemResponse>()
            })
            .ToListAsync();

        var paged = new PagedResult<PurchaseResponse>
        {
            Items = items,
            Page = query.SafePage,
            PageSize = query.SafePageSize,
            TotalCount = totalCount
        };

        return ApiResponse.Ok("Vendor purchase history retrieved successfully.", paged);
    }

    public async Task<ApiResponse> CreateAsync(CreateVendorRequestDto request)
    {
        var duplicateMessage = await ValidateDuplicateAsync(null, request.Name, request.Phone, request.Email);
        if (duplicateMessage is not null)
        {
            return ApiResponse.Fail(duplicateMessage);
        }

        var vendor = new Vendor
        {
            VendorName = request.Name.Trim(),
            VendorPhone = NormalizeOptional(request.Phone),
            VendorEmail = NormalizeOptional(request.Email),
            Address = NormalizeOptional(request.Address)
        };

        _context.Vendors.Add(vendor);
        await _context.SaveChangesAsync();

        return ApiResponse.Ok("Vendor created successfully.", MapVendor(vendor));
    }

    public async Task<ApiResponse> UpdateAsync(int id, UpdateVendorRequestDto request)
    {
        var vendor = await _context.Vendors.FindAsync(id);
        if (vendor is null)
        {
            return ApiResponse.Fail("Vendor not found.");
        }

        var duplicateMessage = await ValidateDuplicateAsync(id, request.Name, request.Phone, request.Email);
        if (duplicateMessage is not null)
        {
            return ApiResponse.Fail(duplicateMessage);
        }

        vendor.VendorName = request.Name.Trim();
        vendor.VendorPhone = NormalizeOptional(request.Phone);
        vendor.VendorEmail = NormalizeOptional(request.Email);
        vendor.Address = NormalizeOptional(request.Address);

        await _context.SaveChangesAsync();

        return ApiResponse.Ok("Vendor updated successfully.", MapVendor(vendor));
    }

    public async Task<ApiResponse> DeleteAsync(int id)
    {
        var vendor = await _context.Vendors.FindAsync(id);
        if (vendor is null)
        {
            return ApiResponse.Fail("Vendor not found.");
        }

        var isLinked = await _context.Orders.AnyAsync(x => x.VendorId == id) ||
                       await _context.Purchases.AnyAsync(x => x.VendorId == id);
        if (isLinked)
        {
            return ApiResponse.Fail("Vendor cannot be deleted because it is linked to existing orders or purchases.");
        }

        _context.Vendors.Remove(vendor);
        await _context.SaveChangesAsync();
        return ApiResponse.Ok("Vendor deleted successfully.");
    }

    private async Task<string?> ValidateDuplicateAsync(int? vendorId, string name, string? phone, string? email)
    {
        var normalizedName = name.Trim();
        var normalizedPhone = NormalizeOptional(phone);
        var normalizedEmail = NormalizeOptional(email);

        var duplicateName = await _context.Vendors.AnyAsync(x =>
            x.VendorId != vendorId &&
            x.VendorName.ToLower() == normalizedName.ToLower());
        if (duplicateName)
        {
            return "A vendor with the same name already exists.";
        }

        if (!string.IsNullOrWhiteSpace(normalizedPhone))
        {
            var duplicatePhone = await _context.Vendors.AnyAsync(x =>
                x.VendorId != vendorId &&
                x.VendorPhone == normalizedPhone);
            if (duplicatePhone)
            {
                return "A vendor with the same phone number already exists.";
            }
        }

        if (!string.IsNullOrWhiteSpace(normalizedEmail))
        {
            var duplicateEmail = await _context.Vendors.AnyAsync(x =>
                x.VendorId != vendorId &&
                x.VendorEmail != null &&
                x.VendorEmail.ToLower() == normalizedEmail.ToLower());
            if (duplicateEmail)
            {
                return "A vendor with the same email already exists.";
            }
        }

        return null;
    }

    private static System.Linq.Expressions.Expression<Func<Vendor, VendorResponseDto>> MapVendor()
    {
        return vendor => new VendorResponseDto
        {
            Id = vendor.VendorId,
            Name = vendor.VendorName,
            Phone = vendor.VendorPhone,
            Email = vendor.VendorEmail,
            Address = vendor.Address
        };
    }

    private static VendorResponseDto MapVendor(Vendor vendor)
    {
        return new VendorResponseDto
        {
            Id = vendor.VendorId,
            Name = vendor.VendorName,
            Phone = vendor.VendorPhone,
            Email = vendor.VendorEmail,
            Address = vendor.Address
        };
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
