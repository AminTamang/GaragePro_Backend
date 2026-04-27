using GaragePro.Data;
using GaragePro.DTOs.Requests;
using GaragePro.DTOs.Responses;
using GaragePro.Models;
using GaragePro.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GaragePro.Services.Implementations;

public class PurchaseService : IPurchaseService
{
    private readonly AppDbContext _context;

    public PurchaseService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PurchaseResponse>> GetAllAsync()
    {
        return await _context.Purchases
            .Include(x => x.Vendor)
            .Include(x => x.OrderPartPurchases)
            .ThenInclude(x => x.OrderPartInvoice!)
            .ThenInclude(x => x.OrderPart!)
            .ThenInclude(x => x.Part)
            .OrderByDescending(x => x.PurchaseId)
            .Select(MapPurchaseResponse())
            .ToListAsync();
    }

    public async Task<PurchaseResponse?> GetByIdAsync(int id)
    {
        return await _context.Purchases
            .Include(x => x.Vendor)
            .Include(x => x.OrderPartPurchases)
            .ThenInclude(x => x.OrderPartInvoice!)
            .ThenInclude(x => x.OrderPart!)
            .ThenInclude(x => x.Part)
            .Where(x => x.PurchaseId == id)
            .Select(MapPurchaseResponse())
            .FirstOrDefaultAsync();
    }

    public async Task<(bool Success, string Message, PurchaseResponse? Data)> CreateAsync(CreatePurchaseRequest request)
    {
        var vendor = request.VendorId > 0
            ? await _context.Vendors.FindAsync(request.VendorId)
            : await GetOrCreateDefaultVendorAsync();

        if (vendor is null)
        {
            return (false, "Vendor not found.", null);
        }

        var partIds = request.Items.Select(x => x.PartId).Distinct().ToList();
        var parts = await _context.Parts.Where(x => partIds.Contains(x.PartId)).ToListAsync();

        if (parts.Count != partIds.Count)
        {
            return (false, "One or more selected parts were not found.", null);
        }

        var admin = await GetOrCreateDefaultAdminAsync();
        var staff = await GetOrCreateDefaultStaffAsync();
        var customer = await GetOrCreateDefaultCustomerAsync();
        var vehicle = await GetOrCreateDefaultVehicleAsync(customer.CustomerId);

        var order = new Order
        {
            CustomerId = customer.CustomerId,
            VehiclePlate = vehicle.VehiclePlate,
            StaffId = staff.StaffId,
            AdminId = admin.AdminId,
            VendorId = vendor.VendorId,
            OrderStatus = "Completed"
        };

        var invoice = new Invoice
        {
            CustomerId = customer.CustomerId,
            StaffId = staff.StaffId,
            InvoiceDate = DateTime.UtcNow,
            IsPaid = true,
            InvoiceEmailed = false,
            DiscountPct = 0
        };

        var purchase = new Purchase
        {
            VendorId = vendor.VendorId,
            PurchaseDate = DateTime.UtcNow
        };

        foreach (var item in request.Items)
        {
            var part = parts.First(x => x.PartId == item.PartId);
            var lineTotal = item.Quantity * item.UnitCost;

            order.OrderParts.Add(new OrderPart
            {
                PartId = item.PartId,
                QtyOrdered = item.Quantity,
                LineTotal = lineTotal
            });

            part.PartStockQty += item.Quantity;
            purchase.PurchaseTotal += lineTotal;
            invoice.InvoiceTotal += lineTotal;
        }

        _context.Orders.Add(order);
        _context.Invoices.Add(invoice);
        _context.Purchases.Add(purchase);
        await _context.SaveChangesAsync();

        foreach (var orderPart in order.OrderParts)
        {
            var orderPartInvoice = new OrderPartInvoice
            {
                OrderId = order.OrderId,
                PartId = orderPart.PartId,
                InvoiceId = invoice.InvoiceId
            };

            _context.OrderPartInvoices.Add(orderPartInvoice);
            _context.OrderPartPurchases.Add(new OrderPartPurchase
            {
                OrderId = order.OrderId,
                PartId = orderPart.PartId,
                InvoiceId = invoice.InvoiceId,
                PurchaseId = purchase.PurchaseId
            });
        }

        await _context.SaveChangesAsync();

        return (true, "Purchase created successfully.", await GetByIdAsync(purchase.PurchaseId));
    }

    private static System.Linq.Expressions.Expression<Func<Purchase, PurchaseResponse>> MapPurchaseResponse()
    {
        return purchase => new PurchaseResponse
        {
            Id = purchase.PurchaseId,
            VendorId = purchase.VendorId ?? 0,
            VendorName = purchase.Vendor != null ? purchase.Vendor.VendorName : string.Empty,
            PurchaseDate = purchase.PurchaseDate,
            PurchaseTotal = purchase.PurchaseTotal,
            Notes = null,
            Items = purchase.OrderPartPurchases
                .Select(item => new PurchaseItemResponse
                {
                    PartId = item.PartId,
                    PartName = item.OrderPartInvoice != null && item.OrderPartInvoice.OrderPart != null && item.OrderPartInvoice.OrderPart.Part != null
                        ? item.OrderPartInvoice.OrderPart.Part.PartName
                        : string.Empty,
                    Quantity = item.OrderPartInvoice != null && item.OrderPartInvoice.OrderPart != null ? item.OrderPartInvoice.OrderPart.QtyOrdered : 0,
                    UnitCost = item.OrderPartInvoice != null && item.OrderPartInvoice.OrderPart != null && item.OrderPartInvoice.OrderPart.QtyOrdered > 0
                        ? item.OrderPartInvoice.OrderPart.LineTotal / item.OrderPartInvoice.OrderPart.QtyOrdered
                        : 0,
                    LineTotal = item.OrderPartInvoice != null && item.OrderPartInvoice.OrderPart != null ? item.OrderPartInvoice.OrderPart.LineTotal : 0
                })
                .ToList()
        };
    }

    private async Task<Admin> GetOrCreateDefaultAdminAsync()
    {
        var admin = await _context.Admins.FirstOrDefaultAsync();
        if (admin is not null)
        {
            return admin;
        }

        admin = new Admin { AdminName = "Default Admin" };
        _context.Admins.Add(admin);
        await _context.SaveChangesAsync();
        return admin;
    }

    private async Task<Staff> GetOrCreateDefaultStaffAsync()
    {
        var staff = await _context.Staffs.FirstOrDefaultAsync();
        if (staff is not null)
        {
            return staff;
        }

        staff = new Staff
        {
            StaffName = "System Staff",
            StaffEmail = "system.staff@garagepro.local",
            StaffRole = "Staff"
        };
        _context.Staffs.Add(staff);
        await _context.SaveChangesAsync();
        return staff;
    }

    private async Task<Customer> GetOrCreateDefaultCustomerAsync()
    {
        var customer = await _context.Customers.FirstOrDefaultAsync();
        if (customer is not null)
        {
            return customer;
        }

        customer = new Customer
        {
            CustomerName = "Walk In Customer",
            CustomerEmail = $"walkin{DateTime.UtcNow.Ticks}@garagepro.local"
        };
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        return customer;
    }

    private async Task<Vehicle> GetOrCreateDefaultVehicleAsync(int customerId)
    {
        var vehicle = await _context.Vehicles.FirstOrDefaultAsync(x => x.CustomerId == customerId);
        if (vehicle is not null)
        {
            return vehicle;
        }

        vehicle = new Vehicle
        {
            CustomerId = customerId,
            VehiclePlate = $"TEMP-{customerId}",
            VehicleMake = "Unknown",
            VehicleModel = "Unknown"
        };
        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();
        return vehicle;
    }

    private async Task<Vendor> GetOrCreateDefaultVendorAsync()
    {
        var vendor = await _context.Vendors.FirstOrDefaultAsync();
        if (vendor is not null)
        {
            return vendor;
        }

        vendor = new Vendor
        {
            VendorName = "Default Vendor",
            VendorEmail = "vendor@garagepro.local",
            VendorPhone = "9800000000",
            Address = "GaragePro Store"
        };

        _context.Vendors.Add(vendor);
        await _context.SaveChangesAsync();
        return vendor;
    }
}
