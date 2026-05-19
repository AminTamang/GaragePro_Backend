using GaragePro.Data;
using GaragePro.DTOs.Requests;
using GaragePro.DTOs.Responses;
using GaragePro.Models;
using GaragePro.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GaragePro.Services.Implementations;

public class StaffService : IStaffService
{
    private readonly AppDbContext _context;

    public StaffService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<StaffResponse>> GetAllAsync()
    {
        return await _context.Staffs
            .OrderBy(x => x.StaffId)
            .Select(x => new StaffResponse
            {
                Id = x.StaffId,
                FullName = x.StaffName,
                Email = x.StaffEmail,
                StaffRole = x.StaffRole,
                PhoneNumber = x.StaffPhone,
                CreatedAt = x.CreatedAt,
                IsActive = x.IsActive
            })
            .ToListAsync();
    }

    public async Task<StaffResponse?> GetByIdAsync(int id)
    {
        return await _context.Staffs
            .Where(x => x.StaffId == id)
            .Select(x => new StaffResponse
            {
                Id = x.StaffId,
                FullName = x.StaffName,
                Email = x.StaffEmail,
                StaffRole = x.StaffRole,
                PhoneNumber = x.StaffPhone,
                CreatedAt = x.CreatedAt,
                IsActive = x.IsActive
            })
            .FirstOrDefaultAsync();
    }

    public async Task<(bool Success, string Message, StaffResponse? Data)> CreateAsync(CreateStaffRequest request)
    {
        var emailExists = await _context.Staffs.AnyAsync(x => x.StaffEmail == request.Email);
        if (emailExists)
        {
            return (false, "A staff member with this email already exists.", null);
        }

        var staff = new Staff
        {
            StaffName = request.FullName,
            StaffEmail = request.Email,
            StaffRole = request.StaffRole,
            StaffPhone = request.PhoneNumber
        };

        _context.Staffs.Add(staff);
        await _context.SaveChangesAsync();

        return (true, "Staff created successfully.", await GetByIdAsync(staff.StaffId));
    }

    public async Task<(bool Success, string Message, StaffResponse? Data)> UpdateAsync(int id, UpdateStaffRequest request)
    {
        var staff = await _context.Staffs.FindAsync(id);
        if (staff is null)
        {
            return (false, "Staff not found.", null);
        }

        var emailExists = await _context.Staffs.AnyAsync(x => x.StaffEmail == request.Email && x.StaffId != id);
        if (emailExists)
        {
            return (false, "Another staff member already uses this email.", null);
        }

        staff.StaffName = request.FullName;
        staff.StaffEmail = request.Email;
        staff.StaffRole = request.StaffRole;
        staff.StaffPhone = request.PhoneNumber;
        
        if (request.IsActive.HasValue)
        {
            staff.IsActive = request.IsActive.Value;
        }

        await _context.SaveChangesAsync();

        return (true, "Staff updated successfully.", await GetByIdAsync(id));
    }

    public async Task<(bool Success, string Message)> DeleteAsync(int id)
    {
        var staff = await _context.Staffs.FindAsync(id);
        if (staff is null)
        {
            return (false, "Staff not found.");
        }

        _context.Staffs.Remove(staff);
        await _context.SaveChangesAsync();

        return (true, "Staff deleted successfully.");
    }
}
