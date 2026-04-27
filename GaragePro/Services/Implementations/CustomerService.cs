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

    public async Task<List<CustomerResponse>> GetAllAsync()
    {
        return await _context.Customers
            .Include(x => x.Vehicles)
            .OrderBy(x => x.CustomerName)
            .Select(MapCustomerResponse())
            .ToListAsync();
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

    public async Task<List<PurchaseHistoryResponse>> GetPurchaseHistoryAsync(int customerId)
    {
        return await _context.Orders
            .Where(x => x.CustomerId == customerId)
            .Include(x => x.OrderParts)
                .ThenInclude(x => x.Part)
            .Include(x => x.OrderParts)
                .ThenInclude(x => x.OrderPartInvoices)
                .ThenInclude(x => x.Invoice)
            .OrderByDescending(x => x.OrderDate)
            .Select(order => new PurchaseHistoryResponse
            {
                OrderId = order.OrderId,
                OrderDate = order.OrderDate,
                InvoiceTotal = order.OrderParts
                    .SelectMany(x => x.OrderPartInvoices)
                    .Select(x => x.Invoice != null ? x.Invoice.InvoiceTotal : 0)
                    .FirstOrDefault(),
                DiscountPct = order.OrderParts
                    .SelectMany(x => x.OrderPartInvoices)
                    .Select(x => x.Invoice != null ? x.Invoice.DiscountPct : 0)
                    .FirstOrDefault(),
                Items = order.OrderParts.Select(item => new PurchaseHistoryItemResponse
                {
                    PartId = item.PartId,
                    PartName = item.Part != null ? item.Part.PartName : string.Empty,
                    Quantity = item.QtyOrdered,
                    LineTotal = item.LineTotal
                }).ToList()
            })
            .ToListAsync();
    }

    public async Task<List<ServiceHistoryResponse>> GetServiceHistoryAsync(int customerId)
    {
        return await _context.Appointments
            .Where(x => x.CustomerId == customerId)
            .Include(x => x.OrderPartPurchaseAppts)
                .ThenInclude(x => x.OrderPartPurchaseApptReviews)
                .ThenInclude(x => x.Review)
            .OrderByDescending(x => x.ApptDate)
            .Select(appointment => new ServiceHistoryResponse
            {
                AppointmentId = appointment.AppointmentId,
                AppointmentDate = appointment.ApptDate,
                AppointmentStatus = appointment.ApptStatus,
                AppointmentNotes = appointment.ApptNotes,
                VehiclePlate = appointment.VehiclePlate,
                Reviews = appointment.OrderPartPurchaseAppts
                    .SelectMany(x => x.OrderPartPurchaseApptReviews)
                    .Where(x => x.Review != null)
                    .Select(x => new ServiceReviewResponse
                    {
                        ReviewId = x.ReviewId,
                        Rating = x.Review != null ? x.Review.Rating : (byte)0,
                        Comment = x.Review != null ? x.Review.Comment : null,
                        ReviewDate = x.Review != null ? x.Review.ReviewDate : DateTime.MinValue
                    })
                    .ToList()
            })
            .ToListAsync();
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
