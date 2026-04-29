using GaragePro.Data;
using GaragePro.DTOs.Requests;
using GaragePro.DTOs.Responses;
using GaragePro.Models;
using GaragePro.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GaragePro.Services.Implementations;

public class CustomerService : ICustomerService
{
    private readonly AppDbContext _context;

    public CustomerService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Success, string Message, CustomerResponse? Data)> RegisterAsync(CustomerRegisterRequest request)
    {
        var emailExists = await _context.Customers.AnyAsync(x => x.CustomerEmail == request.Email);
        if (emailExists)
        {
            return (false, "A customer with this email already exists.", null);
        }

        var customer = new Customer
        {
            CustomerName = request.FullName,
            CustomerEmail = request.Email,
            CustomerPhone = request.PhoneNumber,
            Address = request.Address
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        return (true, "Customer registered successfully.", await GetByIdAsync(customer.CustomerId));
    }

    public async Task<CustomerResponse?> GetByIdAsync(int id)
    {
        return await _context.Customers
            .Include(x => x.Vehicles)
            .Where(x => x.CustomerId == id)
            .Select(MapCustomerResponse())
            .FirstOrDefaultAsync();
    }

    public async Task<(bool Success, string Message, CustomerResponse? Data)> UpdateAsync(int id, UpdateCustomerRequest request)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer is null)
        {
            return (false, "Customer not found.", null);
        }

        var emailExists = await _context.Customers.AnyAsync(x => x.CustomerEmail == request.Email && x.CustomerId != id);
        if (emailExists)
        {
            return (false, "Another customer already uses this email.", null);
        }

        customer.CustomerName = request.FullName;
        customer.CustomerEmail = request.Email;
        customer.CustomerPhone = request.PhoneNumber;
        customer.Address = request.Address;

        await _context.SaveChangesAsync();

        return (true, "Customer updated successfully.", await GetByIdAsync(id));
    }

    public async Task<(bool Success, string Message, VehicleResponse? Data)> AddVehicleAsync(int customerId, AddVehicleRequest request)
    {
        var customerExists = await _context.Customers.AnyAsync(x => x.CustomerId == customerId);
        if (!customerExists)
        {
            return (false, "Customer not found.", null);
        }

        var vehicleExists = await _context.Vehicles.AnyAsync(x => x.VehiclePlate == request.VehiclePlate);
        if (vehicleExists)
        {
            return (false, "Vehicle plate already exists.", null);
        }

        var vehicle = new Vehicle
        {
            CustomerId = customerId,
            VehiclePlate = request.VehiclePlate,
            VehicleMake = request.Make,
            VehicleModel = request.Model,
            VehicleType = request.VehicleType,
            VehicleYear = request.ManufactureYear.HasValue ? (short?)request.ManufactureYear.Value : null
        };

        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();

        return (true, "Vehicle added successfully.", MapVehicle(vehicle));
    }

    public async Task<(bool Success, string Message, VehicleResponse? Data)> UpdateVehicleAsync(int customerId, string vehiclePlate, UpdateVehicleRequest request)
    {
        var vehicle = await _context.Vehicles.FirstOrDefaultAsync(x => x.CustomerId == customerId && x.VehiclePlate == vehiclePlate);
        if (vehicle is null)
        {
            return (false, "Vehicle not found for this customer.", null);
        }

        vehicle.VehicleMake = request.Make;
        vehicle.VehicleModel = request.Model;
        vehicle.VehicleType = request.VehicleType;
        vehicle.VehicleYear = request.ManufactureYear.HasValue ? (short?)request.ManufactureYear.Value : null;

        await _context.SaveChangesAsync();

        return (true, "Vehicle updated successfully.", MapVehicle(vehicle));
    }

    public async Task<List<CustomerSearchResponseDto>> SearchCustomersAsync(string keyword)
    {
        var searchText = keyword.Trim();
        var customerId = int.TryParse(searchText, out var parsedId) ? parsedId : (int?)null;

        return await _context.Customers
            .Include(x => x.Vehicles)
            .Where(x =>
                EF.Functions.ILike(x.CustomerName, $"%{searchText}%") ||
                EF.Functions.ILike(x.CustomerEmail, $"%{searchText}%") ||
                (x.CustomerPhone != null && EF.Functions.ILike(x.CustomerPhone, $"%{searchText}%")) ||
                (customerId.HasValue && x.CustomerId == customerId.Value) ||
                x.Vehicles.Any(v => EF.Functions.ILike(v.VehiclePlate, $"%{searchText}%")))
            .OrderBy(x => x.CustomerName)
            .Select(x => new CustomerSearchResponseDto
            {
                Id = x.CustomerId,
                Name = x.CustomerName,
                Email = x.CustomerEmail,
                Phone = x.CustomerPhone,
                Address = x.Address,
                Vehicles = x.Vehicles
                    .OrderBy(v => v.VehiclePlate)
                    .Select(v => new VehicleResponse
                    {
                        VehiclePlate = v.VehiclePlate,
                        Make = v.VehicleMake,
                        Model = v.VehicleModel,
                        VehicleType = v.VehicleType,
                        ManufactureYear = v.VehicleYear
                    })
                    .ToList()
            })
            .ToListAsync();
    }

    private static System.Linq.Expressions.Expression<Func<Customer, CustomerResponse>> MapCustomerResponse()
    {
        return customer => new CustomerResponse
        {
            Id = customer.CustomerId,
            FullName = customer.CustomerName,
            Email = customer.CustomerEmail,
            PhoneNumber = customer.CustomerPhone,
            Address = customer.Address,
            CreatedAt = customer.CreatedAt,
            Vehicles = customer.Vehicles.Select(vehicle => new VehicleResponse
            {
                VehiclePlate = vehicle.VehiclePlate,
                Make = vehicle.VehicleMake,
                Model = vehicle.VehicleModel,
                VehicleType = vehicle.VehicleType,
                ManufactureYear = vehicle.VehicleYear
            }).ToList()
        };
    }

    private static VehicleResponse MapVehicle(Vehicle vehicle)
    {
        return new VehicleResponse
        {
            VehiclePlate = vehicle.VehiclePlate,
            Make = vehicle.VehicleMake,
            Model = vehicle.VehicleModel,
            VehicleType = vehicle.VehicleType,
            ManufactureYear = vehicle.VehicleYear
        };
    }
}
