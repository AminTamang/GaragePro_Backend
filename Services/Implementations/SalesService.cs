using GaragePro.Data;
using GaragePro.DTOs.Requests;
using GaragePro.DTOs.Responses;
using GaragePro.Helpers;
using GaragePro.Models;
using GaragePro.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GaragePro.Services.Implementations;

public class SalesService : ISalesService
{
    private const decimal LoyaltyThreshold = 5000m;
    private const decimal LoyaltyDiscountPct = 10m;

    private readonly AppDbContext _context;
    private readonly IStockMovementService _stockMovementService;

    public SalesService(AppDbContext context, IStockMovementService stockMovementService)
    {
        _context = context;
        _stockMovementService = stockMovementService;
    }

    public async Task<PagedResult<SaleListItemResponse>> GetSalesHistoryAsync(PagedQuery query)
    {
        var page = query.SafePage;
        var pageSize = query.SafePageSize;

        var source = _context.Invoices
            .Include(x => x.Customer)
            .Include(x => x.Staff)
            .Include(x => x.OrderPartInvoices)
            .ThenInclude(x => x.OrderPart!)
            .ThenInclude(x => x.Order)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            source = source.Where(x =>
                x.InvoiceId.ToString().Contains(term) ||
                (x.Customer != null && x.Customer.CustomerName.ToLower().Contains(term)) ||
                x.OrderPartInvoices.Any(opi => opi.OrderPart != null && opi.OrderPart.Order != null &&
                    opi.OrderPart.Order.VehiclePlate.ToLower().Contains(term)));
        }

        source = (query.SortBy?.ToLowerInvariant()) switch
        {
            "customer" => query.SortAscending
                ? source.OrderBy(x => x.Customer!.CustomerName)
                : source.OrderByDescending(x => x.Customer!.CustomerName),
            "total" => query.SortAscending
                ? source.OrderBy(x => x.InvoiceTotal)
                : source.OrderByDescending(x => x.InvoiceTotal),
            _ => query.SortAscending
                ? source.OrderBy(x => x.InvoiceDate)
                : source.OrderByDescending(x => x.InvoiceDate)
        };

        var totalCount = await source.CountAsync();
        var items = await source
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new SaleListItemResponse
            {
                OrderId = x.OrderPartInvoices.Select(opi => opi.OrderId).FirstOrDefault(),
                InvoiceId = x.InvoiceId,
                CustomerId = x.CustomerId ?? 0,
                CustomerName = x.Customer != null ? x.Customer.CustomerName : string.Empty,
                VehiclePlate = x.OrderPartInvoices
                    .Where(opi => opi.OrderPart != null && opi.OrderPart.Order != null)
                    .Select(opi => opi.OrderPart!.Order!.VehiclePlate)
                    .FirstOrDefault() ?? string.Empty,
                StaffName = x.Staff != null ? x.Staff.StaffName : string.Empty,
                FinalTotal = x.InvoiceTotal,
                DiscountPct = x.DiscountPct,
                IsPaid = x.IsPaid,
                InvoiceDate = x.InvoiceDate
            })
            .ToListAsync();

        return new PagedResult<SaleListItemResponse>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<(bool Success, string Message, SaleResponse? Data)> CreateSaleAsync(CreateSaleRequest request, string? staffEmail)
    {
        if (request.Items.Count == 0)
        {
            return (false, "At least one sale item is required.", null);
        }

        var customer = await _context.Customers.FindAsync(request.CustomerId);
        if (customer is null)
        {
            return (false, "Customer not found.", null);
        }

        var vehicle = await _context.Vehicles.FirstOrDefaultAsync(x => x.CustomerId == request.CustomerId && x.VehiclePlate == request.VehiclePlate);
        if (vehicle is null)
        {
            return (false, "Vehicle not found for this customer.", null);
        }

        var staff = await ResolveStaffAsync(request.StaffId, staffEmail);
        if (staff is null)
        {
            return (false, "Staff record could not be resolved for this sale.", null);
        }

        var admin = await _context.Admins.OrderBy(x => x.AdminId).FirstOrDefaultAsync();
        if (admin is null)
        {
            return (false, "No admin record is available to complete the sale.", null);
        }

        var vendor = request.VendorId.HasValue
            ? await _context.Vendors.FindAsync(request.VendorId.Value)
            : await _context.Vendors.OrderBy(x => x.VendorId).FirstOrDefaultAsync();

        if (vendor is null)
        {
            return (false, "Vendor not found.", null);
        }

        var partIds = request.Items.Select(x => x.PartId).Distinct().ToList();
        var parts = await _context.Parts
            .Where(x => partIds.Contains(x.PartId))
            .ToDictionaryAsync(x => x.PartId);

        foreach (var item in request.Items)
        {
            if (!parts.TryGetValue(item.PartId, out var part))
            {
                return (false, $"Part with ID {item.PartId} was not found.", null);
            }

            if (part.PartStockQty < item.Quantity)
            {
                return (false, $"Insufficient stock for part '{part.PartName}'.", null);
            }
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var order = new Order
        {
            OrderDate = DateTime.UtcNow,
            OrderStatus = "Completed",
            CustomerId = customer.CustomerId,
            VehiclePlate = vehicle.VehiclePlate,
            StaffId = staff.StaffId,
            AdminId = admin.AdminId,
            VendorId = vendor.VendorId
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        decimal subtotal = 0m;
        var saleItems = new List<SaleItemResponse>();

        foreach (var item in request.Items)
        {
            var part = parts[item.PartId];
            var lineTotal = part.PartUnitPrice * item.Quantity;
            subtotal += lineTotal;

            _context.OrderParts.Add(new OrderPart
            {
                OrderId = order.OrderId,
                PartId = part.PartId,
                QtyOrdered = item.Quantity,
                LineTotal = lineTotal
            });

            part.PartStockQty -= item.Quantity;
            await _stockMovementService.RecordMovementAsync(
                part.PartId,
                "Sale",
                -item.Quantity,
                part.PartStockQty,
                order.OrderId,
                $"Sale order #{order.OrderId}");

            saleItems.Add(new SaleItemResponse
            {
                PartId = part.PartId,
                PartName = part.PartName,
                Quantity = item.Quantity,
                UnitPrice = part.PartUnitPrice,
                LineTotal = lineTotal
            });
        }

        var discountPct = subtotal > LoyaltyThreshold ? LoyaltyDiscountPct : 0m;
        var finalTotal = subtotal - (subtotal * discountPct / 100m);

        var invoice = new Invoice
        {
            InvoiceDate = DateTime.UtcNow,
            InvoiceTotal = finalTotal,
            InvoiceEmailed = false,
            DiscountPct = discountPct,
            IsPaid = false,
            DueDate = DateTime.UtcNow.AddDays(30),
            CustomerId = customer.CustomerId,
            StaffId = staff.StaffId
        };

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();

        foreach (var item in request.Items)
        {
            _context.OrderPartInvoices.Add(new OrderPartInvoice
            {
                OrderId = order.OrderId,
                PartId = item.PartId,
                InvoiceId = invoice.InvoiceId
            });
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return (true, "Sale created successfully.", new SaleResponse
        {
            OrderId = order.OrderId,
            InvoiceId = invoice.InvoiceId,
            CustomerId = customer.CustomerId,
            CustomerName = customer.CustomerName,
            VehiclePlate = vehicle.VehiclePlate,
            StaffId = staff.StaffId,
            Subtotal = subtotal,
            DiscountPct = discountPct,
            FinalTotal = finalTotal,
            LoyaltyDiscountApplied = discountPct > 0,
            InvoiceDate = invoice.InvoiceDate,
            Items = saleItems
        });
    }

    private async Task<Staff?> ResolveStaffAsync(int? requestedStaffId, string? staffEmail)
    {
        if (requestedStaffId.HasValue)
        {
            return await _context.Staffs.FindAsync(requestedStaffId.Value);
        }

        if (!string.IsNullOrWhiteSpace(staffEmail))
        {
            var trimmedEmail = staffEmail.Trim();
            var byEmail = await _context.Staffs.FirstOrDefaultAsync(x => x.StaffEmail == trimmedEmail);
            if (byEmail is not null)
            {
                return byEmail;
            }
        }

        return await _context.Staffs.OrderBy(x => x.StaffId).FirstOrDefaultAsync();
    }
}
