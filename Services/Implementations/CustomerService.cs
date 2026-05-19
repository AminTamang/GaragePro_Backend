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
            CustomerName = request.FullName.Trim(),
            CustomerEmail = request.Email.Trim(),
            CustomerPhone = request.PhoneNumber?.Trim(),
            Address = request.Address?.Trim()
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        return (true, "Customer registered successfully.", await GetByIdAsync(customer.CustomerId));
    }

    public async Task<(bool Success, string Message, CustomerResponse? Data)> RegisterWithVehicleAsync(StaffRegisterCustomerWithVehicleRequest request)
    {
        var emailExists = await _context.Customers.AnyAsync(x => x.CustomerEmail == request.Email);
        if (emailExists)
        {
            return (false, "A customer with this email already exists.", null);
        }

        var vehicleExists = await _context.Vehicles.AnyAsync(x => x.VehiclePlate == request.VehiclePlate);
        if (vehicleExists)
        {
            return (false, "Vehicle plate already exists.", null);
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var customer = new Customer
        {
            CustomerName = request.FullName.Trim(),
            CustomerEmail = request.Email.Trim(),
            CustomerPhone = request.PhoneNumber?.Trim(),
            Address = request.Address?.Trim()
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        _context.Vehicles.Add(new Vehicle
        {
            CustomerId = customer.CustomerId,
            VehiclePlate = request.VehiclePlate.Trim(),
            VehicleMake = request.Make.Trim(),
            VehicleModel = request.Model.Trim(),
            VehicleType = request.VehicleType?.Trim(),
            VehicleYear = request.ManufactureYear.HasValue ? (short?)request.ManufactureYear.Value : null
        });

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return (true, "Customer and vehicle registered successfully.", await GetByIdAsync(customer.CustomerId));
    }

    public async Task<CustomerResponse?> GetByIdAsync(int id)
    {
        return await _context.Customers
            .Include(x => x.Vehicles)
            .Where(x => x.CustomerId == id)
            .Select(MapCustomerResponse())
            .FirstOrDefaultAsync();
    }

    public async Task<CustomerDetailResponse?> GetCustomerDetailAsync(int id)
    {
        var customer = await LoadCustomerAggregateAsync(id);
        return customer is null ? null : MapCustomerDetail(customer);
    }

    public async Task<CustomerHistoryResponse?> GetCustomerHistoryAsync(int id)
    {
        var customer = await LoadCustomerAggregateAsync(id);
        if (customer is null)
        {
            return null;
        }

        return new CustomerHistoryResponse
        {
            Customer = MapCustomerSummary(customer),
            Orders = customer.Orders
                .OrderByDescending(x => x.OrderDate)
                .Select(MapOrderSummary)
                .ToList(),
            Invoices = customer.Invoices
                .OrderByDescending(x => x.InvoiceDate)
                .Select(MapInvoiceSummary)
                .ToList(),
            Appointments = customer.Appointments
                .OrderByDescending(x => x.ApptDate)
                .Select(x => MapAppointment(x, customer.CustomerName))
                .ToList(),
            Reviews = customer.Reviews
                .OrderByDescending(x => x.ReviewDate)
                .Select(x => MapReview(x, customer.CustomerName))
                .ToList()
        };
    }

    public async Task<(bool Success, string Message, CustomerResponse? Data)> UpdateAsync(int id, UpdateCustomerRequest request)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer is null)
        {
            return (false, "Customer not found.", null);
        }

        var normalizedEmail = request.Email.Trim();
        var emailExists = await _context.Customers.AnyAsync(x => x.CustomerEmail == normalizedEmail && x.CustomerId != id);
        if (emailExists)
        {
            return (false, "Another customer already uses this email.", null);
        }

        customer.CustomerName = request.FullName.Trim();
        customer.CustomerEmail = normalizedEmail;
        customer.CustomerPhone = request.PhoneNumber?.Trim();
        customer.Address = request.Address?.Trim();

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
            VehiclePlate = request.VehiclePlate.Trim(),
            VehicleMake = request.Make.Trim(),
            VehicleModel = request.Model.Trim(),
            VehicleType = request.VehicleType?.Trim(),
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

        vehicle.VehicleMake = request.Make.Trim();
        vehicle.VehicleModel = request.Model.Trim();
        vehicle.VehicleType = request.VehicleType?.Trim();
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

    public async Task<List<CustomerReportItemResponse>> GetRegularCustomersAsync()
    {
        return await BuildCustomerReportQuery()
            .Where(x => x.OrderCount >= 2 || x.InvoiceCount >= 2)
            .OrderByDescending(x => x.OrderCount)
            .ThenByDescending(x => x.TotalSpent)
            .ToListAsync();
    }

    public async Task<List<CustomerReportItemResponse>> GetHighSpendersAsync()
    {
        return await BuildCustomerReportQuery()
            .Where(x => x.TotalSpent > 5000m)
            .OrderByDescending(x => x.TotalSpent)
            .ThenBy(x => x.CustomerName)
            .ToListAsync();
    }

    public async Task<List<CustomerReportItemResponse>> GetPendingCreditsAsync()
    {
        return await BuildCustomerReportQuery()
            .Where(x => x.PendingCreditTotal > 0)
            .OrderByDescending(x => x.PendingCreditTotal)
            .ThenBy(x => x.CustomerName)
            .ToListAsync();
    }

    public async Task<List<LoyaltyOfferResponse>> GetLoyaltyOffersAsync()
    {
        var highSpenderCount = await BuildCustomerReportQuery()
            .CountAsync(x => x.TotalSpent > 5000m);
        var regularCount = await BuildCustomerReportQuery()
            .CountAsync(x => x.OrderCount >= 2 || x.InvoiceCount >= 2);

        var validUntil = DateTime.UtcNow.Date.AddMonths(1).AddDays(-1);

        return new List<LoyaltyOfferResponse>
        {
            new()
            {
                Offer = "High-Spender Service Discount",
                Discount = "10%",
                Eligibility = $"{highSpenderCount} customers over Rs. 5,000 spend",
                Status = highSpenderCount > 0 ? "Active" : "No eligible customers",
                ValidUntil = validUntil
            },
            new()
            {
                Offer = "Regular Customer Free Inspection",
                Discount = "100%",
                Eligibility = $"{regularCount} customers with 2+ visits or invoices",
                Status = regularCount > 0 ? "Active" : "No eligible customers",
                ValidUntil = validUntil
            }
        };
    }

    private IQueryable<CustomerReportItemResponse> BuildCustomerReportQuery()
    {
        return _context.Customers.Select(customer => new CustomerReportItemResponse
        {
            CustomerId = customer.CustomerId,
            CustomerName = customer.CustomerName,
            CustomerEmail = customer.CustomerEmail,
            CustomerPhone = customer.CustomerPhone,
            OrderCount = customer.Orders.Count(),
            InvoiceCount = customer.Invoices.Count(),
            TotalSpent = customer.Invoices.Sum(invoice => (decimal?)invoice.InvoiceTotal) ?? 0m,
            PendingCreditTotal = customer.Invoices.Where(invoice => !invoice.IsPaid).Sum(invoice => (decimal?)invoice.InvoiceTotal) ?? 0m,
            LastPurchaseDate = customer.Invoices.Max(invoice => (DateTime?)invoice.InvoiceDate)
        });
    }

    private async Task<Customer?> LoadCustomerAggregateAsync(int id)
    {
        return await _context.Customers
            .Include(x => x.Vehicles)
            .Include(x => x.Invoices)
            .Include(x => x.Appointments)
            .Include(x => x.Reviews)
            .Include(x => x.UnavailablePartRequests)
            .Include(x => x.Orders)
                .ThenInclude(order => order.OrderParts)
            .FirstOrDefaultAsync(x => x.CustomerId == id);
    }

    private static CustomerDetailResponse MapCustomerDetail(Customer customer)
    {
        return new CustomerDetailResponse
        {
            Customer = MapCustomerSummary(customer),
            Vehicles = customer.Vehicles
                .OrderBy(x => x.VehiclePlate)
                .Select(MapVehicle)
                .ToList(),
            Invoices = customer.Invoices
                .OrderByDescending(x => x.InvoiceDate)
                .Select(MapInvoiceSummary)
                .ToList(),
            Orders = customer.Orders
                .OrderByDescending(x => x.OrderDate)
                .Select(MapOrderSummary)
                .ToList(),
            Appointments = customer.Appointments
                .OrderByDescending(x => x.ApptDate)
                .Select(x => MapAppointment(x, customer.CustomerName))
                .ToList(),
            Reviews = customer.Reviews
                .OrderByDescending(x => x.ReviewDate)
                .Select(x => MapReview(x, customer.CustomerName))
                .ToList(),
            UnavailablePartRequests = customer.UnavailablePartRequests
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new UnavailablePartRequestResponse
                {
                    UnavailablePartRequestId = x.UnavailablePartRequestId,
                    CustomerId = x.CustomerId,
                    CustomerName = customer.CustomerName,
                    VehiclePlate = x.VehiclePlate,
                    PartName = x.PartName,
                    Description = x.Description,
                    Status = x.Status,
                    CreatedAt = x.CreatedAt
                })
                .ToList()
        };
    }

    private static CustomerSummaryResponse MapCustomerSummary(Customer customer)
    {
        return new CustomerSummaryResponse
        {
            CustomerId = customer.CustomerId,
            CustomerName = customer.CustomerName,
            CustomerEmail = customer.CustomerEmail,
            CustomerPhone = customer.CustomerPhone,
            Address = customer.Address
        };
    }

    private static CustomerOrderSummaryResponse MapOrderSummary(Order order)
    {
        return new CustomerOrderSummaryResponse
        {
            OrderId = order.OrderId,
            OrderDate = order.OrderDate,
            OrderStatus = order.OrderStatus,
            VehiclePlate = order.VehiclePlate,
            TotalAmount = order.OrderParts.Sum(x => x.LineTotal),
            TotalItems = order.OrderParts.Sum(x => x.QtyOrdered)
        };
    }

    private static CustomerInvoiceSummaryResponse MapInvoiceSummary(Invoice invoice)
    {
        return new CustomerInvoiceSummaryResponse
        {
            InvoiceId = invoice.InvoiceId,
            InvoiceDate = invoice.InvoiceDate,
            InvoiceTotal = invoice.InvoiceTotal,
            DiscountPct = invoice.DiscountPct,
            IsPaid = invoice.IsPaid,
            DueDate = invoice.DueDate,
            InvoiceEmailed = invoice.InvoiceEmailed
        };
    }

    private static AppointmentResponse MapAppointment(Appointment appointment, string customerName)
    {
        return new AppointmentResponse
        {
            AppointmentId = appointment.AppointmentId,
            CustomerId = appointment.CustomerId,
            CustomerName = customerName,
            VehiclePlate = appointment.VehiclePlate,
            AppointmentDate = appointment.ApptDate,
            Status = appointment.ApptStatus,
            Notes = appointment.ApptNotes
        };
    }

    private static ReviewResponse MapReview(Review review, string customerName)
    {
        return new ReviewResponse
        {
            ReviewId = review.ReviewId,
            CustomerId = review.CustomerId,
            CustomerName = customerName,
            AppointmentId = review.AppointmentId,
            VehiclePlate = review.VehiclePlate,
            Rating = review.Rating,
            Comment = review.Comment,
            ReviewDate = review.ReviewDate
        };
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
