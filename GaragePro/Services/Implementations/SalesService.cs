using GaragePro.Data;
using GaragePro.DTOs.Requests;
using GaragePro.DTOs.Responses;
using GaragePro.Models;
using GaragePro.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GaragePro.Services.Implementations;

public class SalesService : ISalesService
{
    private readonly AppDbContext _context;

    public SalesService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<SaleInvoiceResponse?> GetByOrderIdAsync(int orderId)
    {
        var order = await _context.Orders
            .Include(x => x.Customer)
            .Include(x => x.Staff)
            .Include(x => x.OrderParts)
                .ThenInclude(x => x.Part)
            .Include(x => x.OrderParts)
                .ThenInclude(x => x.OrderPartInvoices)
                .ThenInclude(x => x.Invoice)
            .FirstOrDefaultAsync(x => x.OrderId == orderId);

        if (order is null)
        {
            return null;
        }

        var invoice = order.OrderParts
            .SelectMany(x => x.OrderPartInvoices)
            .Select(x => x.Invoice)
            .FirstOrDefault(x => x != null);

        if (invoice is null)
        {
            return null;
        }

        var subtotal = order.OrderParts.Sum(x => x.LineTotal);
        var discountAmount = subtotal * (invoice.DiscountPct / 100m);

        return new SaleInvoiceResponse
        {
            OrderId = order.OrderId,
            InvoiceId = invoice.InvoiceId,
            CustomerId = order.CustomerId,
            CustomerName = order.Customer?.CustomerName ?? string.Empty,
            VehiclePlate = order.VehiclePlate,
            StaffId = order.StaffId,
            StaffName = order.Staff?.StaffName ?? string.Empty,
            InvoiceDate = invoice.InvoiceDate,
            Subtotal = subtotal,
            DiscountPct = invoice.DiscountPct,
            DiscountAmount = discountAmount,
            InvoiceTotal = invoice.InvoiceTotal,
            IsPaid = invoice.IsPaid,
            DueDate = invoice.DueDate,
            Items = order.OrderParts.Select(x => new SaleInvoiceItemResponse
            {
                PartId = x.PartId,
                PartName = x.Part?.PartName ?? string.Empty,
                Quantity = x.QtyOrdered,
                UnitPrice = x.QtyOrdered > 0 ? x.LineTotal / x.QtyOrdered : 0,
                LineTotal = x.LineTotal
            }).ToList()
        };
    }

    public async Task<(bool Success, string Message, SaleInvoiceResponse? Data)> CreateAsync(CreateSaleRequest request)
    {
        var customer = await _context.Customers
            .Include(x => x.Vehicles)
            .FirstOrDefaultAsync(x => x.CustomerId == request.CustomerId);

        if (customer is null)
        {
            return (false, "Customer not found.", null);
        }

        var vehicle = customer.Vehicles.FirstOrDefault(x => x.VehiclePlate == request.VehiclePlate);
        if (vehicle is null)
        {
            return (false, "Vehicle not found for this customer.", null);
        }

        var staff = await _context.Staffs.FindAsync(request.StaffId);
        if (staff is null)
        {
            return (false, "Staff not found.", null);
        }

        var partIds = request.Items.Select(x => x.PartId).Distinct().ToList();
        var parts = await _context.Parts
            .Where(x => partIds.Contains(x.PartId))
            .ToListAsync();

        if (parts.Count != partIds.Count)
        {
            return (false, "One or more selected parts were not found.", null);
        }

        foreach (var item in request.Items)
        {
            var part = parts.First(x => x.PartId == item.PartId);
            if (part.PartStockQty < item.Quantity)
            {
                return (false, $"Not enough stock for part: {part.PartName}.", null);
            }
        }

        var admin = await GetOrCreateDefaultAdminAsync();
        var vendor = await GetOrCreateDefaultVendorAsync();

        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var order = new Order
            {
                CustomerId = customer.CustomerId,
                VehiclePlate = vehicle.VehiclePlate,
                StaffId = staff.StaffId,
                AdminId = admin.AdminId,
                VendorId = vendor.VendorId,
                OrderStatus = "Completed"
            };

            decimal subtotal = 0;

            // Create the order lines and reduce stock in the same transaction.
            foreach (var item in request.Items)
            {
                var part = parts.First(x => x.PartId == item.PartId);
                var lineTotal = part.PartUnitPrice * item.Quantity;

                order.OrderParts.Add(new OrderPart
                {
                    PartId = part.PartId,
                    QtyOrdered = item.Quantity,
                    LineTotal = lineTotal
                });

                part.PartStockQty -= item.Quantity;
                subtotal += lineTotal;
            }

            // Loyalty discount can be connected later here without changing controller code.
            var discountPct = GetLoyaltyDiscountPct(subtotal);
            var discountAmount = subtotal * (discountPct / 100m);

            var invoice = new Invoice
            {
                CustomerId = customer.CustomerId,
                StaffId = staff.StaffId,
                InvoiceDate = DateTime.UtcNow,
                InvoiceTotal = subtotal - discountAmount,
                DiscountPct = discountPct,
                IsPaid = request.IsPaid,
                DueDate = request.DueDate,
                InvoiceEmailed = false
            };

            _context.Orders.Add(order);
            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();

            foreach (var orderPart in order.OrderParts)
            {
                _context.OrderPartInvoices.Add(new OrderPartInvoice
                {
                    OrderId = order.OrderId,
                    PartId = orderPart.PartId,
                    InvoiceId = invoice.InvoiceId
                });
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return (true, "Sale created successfully.", await GetByOrderIdAsync(order.OrderId));
        }
        catch
        {
            await transaction.RollbackAsync();
            return (false, "Could not create the sale.", null);
        }
    }

    private static decimal GetLoyaltyDiscountPct(decimal subtotal)
    {
        // Ryan's loyalty feature can plug in here later.
        return 0m;
    }

    private async Task<Admin> GetOrCreateDefaultAdminAsync()
    {
        var admin = await _context.Admins.FirstOrDefaultAsync();
        if (admin is not null)
        {
            return admin;
        }

        admin = new Admin
        {
            AdminName = "Default Admin"
        };

        _context.Admins.Add(admin);
        await _context.SaveChangesAsync();
        return admin;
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
