using GaragePro.Models;
using Microsoft.EntityFrameworkCore;

namespace GaragePro.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext context)
    {
        var admin = await GetOrCreateAdminAsync(context);
        var staff = await GetOrCreateStaffAsync(context);
        var vendors = await GetOrCreateVendorsAsync(context);
        var customers = await GetOrCreateCustomersAsync(context);
        var vehicles = await GetOrCreateVehiclesAsync(context, customers);
        var parts = await GetOrCreatePartsAsync(context);

        await GetOrCreateOrderGraphAsync(context, admin, staff, vendors[0], customers[0], vehicles[0], parts[0]);
        await GetOrCreateSecondInvoiceAsync(context, staff, customers[1]);
        await GetOrCreatePurchaseAsync(context, vendors[1]);
    }

    private static async Task<Admin> GetOrCreateAdminAsync(AppDbContext context)
    {
        var admin = await context.Admins.FirstOrDefaultAsync(x => x.AdminName == "System Admin");
        if (admin is not null)
        {
            return admin;
        }

        admin = new Admin { AdminName = "System Admin" };
        context.Admins.Add(admin);
        await context.SaveChangesAsync();
        return admin;
    }

    private static async Task<Staff> GetOrCreateStaffAsync(AppDbContext context)
    {
        var staff = await context.Staffs.FirstOrDefaultAsync(x => x.StaffEmail == "amin.staff@example.com");
        if (staff is not null)
        {
            return staff;
        }

        staff = new Staff
        {
            StaffName = "Amin Tamang",
            StaffEmail = "amin.staff@example.com",
            StaffPhone = "9800000100",
            StaffRole = "Staff"
        };

        context.Staffs.Add(staff);
        await context.SaveChangesAsync();
        return staff;
    }

    private static async Task<List<Vendor>> GetOrCreateVendorsAsync(AppDbContext context)
    {
        var vendorSeeds = new[]
        {
            new Vendor { VendorName = "Auto Parts Nepal", VendorPhone = "9800000001", VendorEmail = "vendor1@example.com", Address = "Kathmandu" },
            new Vendor { VendorName = "Garage Supply House", VendorPhone = "9800000002", VendorEmail = "vendor2@example.com", Address = "Lalitpur" },
            new Vendor { VendorName = "Reliable Motor Spares", VendorPhone = "9800000003", VendorEmail = "vendor3@example.com", Address = "Bhaktapur" }
        };

        var vendors = new List<Vendor>();
        foreach (var seed in vendorSeeds)
        {
            var vendor = await context.Vendors.FirstOrDefaultAsync(x => x.VendorName == seed.VendorName);
            if (vendor is null)
            {
                vendor = seed;
                context.Vendors.Add(vendor);
                await context.SaveChangesAsync();
            }

            vendors.Add(vendor);
        }

        return vendors;
    }

    private static async Task<List<Customer>> GetOrCreateCustomersAsync(AppDbContext context)
    {
        var customerSeeds = new[]
        {
            new Customer { CustomerName = "Amit Sharma", CustomerEmail = "amit.sharma@example.com", CustomerPhone = "9811111111", Address = "Kathmandu" },
            new Customer { CustomerName = "Nisha Rai", CustomerEmail = "nisha.rai@example.com", CustomerPhone = "9822222222", Address = "Pokhara" },
            new Customer { CustomerName = "Prakash Gurung", CustomerEmail = "prakash.gurung@example.com", CustomerPhone = "9833333333", Address = "Butwal" }
        };

        var customers = new List<Customer>();
        foreach (var seed in customerSeeds)
        {
            var customer = await context.Customers.FirstOrDefaultAsync(x => x.CustomerEmail == seed.CustomerEmail);
            if (customer is null)
            {
                customer = seed;
                context.Customers.Add(customer);
                await context.SaveChangesAsync();
            }

            customers.Add(customer);
        }

        return customers;
    }

    private static async Task<List<Vehicle>> GetOrCreateVehiclesAsync(AppDbContext context, IReadOnlyList<Customer> customers)
    {
        var vehicleSeeds = new[]
        {
            new Vehicle { VehiclePlate = "BA-2-PA-1234", CustomerId = customers[0].CustomerId, VehicleMake = "Toyota", VehicleModel = "Yaris", VehicleType = "Car", VehicleYear = 2018 },
            new Vehicle { VehiclePlate = "LU-4-PA-4321", CustomerId = customers[1].CustomerId, VehicleMake = "Honda", VehicleModel = "Shine", VehicleType = "Bike", VehicleYear = 2020 },
            new Vehicle { VehiclePlate = "GA-1-CHA-5678", CustomerId = customers[2].CustomerId, VehicleMake = "Mahindra", VehicleModel = "Bolero", VehicleType = "Jeep", VehicleYear = 2017 }
        };

        var vehicles = new List<Vehicle>();
        foreach (var seed in vehicleSeeds)
        {
            var vehicle = await context.Vehicles.FirstOrDefaultAsync(x => x.VehiclePlate == seed.VehiclePlate);
            if (vehicle is null)
            {
                vehicle = seed;
                context.Vehicles.Add(vehicle);
                await context.SaveChangesAsync();
            }

            vehicles.Add(vehicle);
        }

        return vehicles;
    }

    private static async Task<List<Part>> GetOrCreatePartsAsync(AppDbContext context)
    {
        var partSeeds = new[]
        {
            new Part { PartName = "Brake Pad Set", PartSku = "BP-1001", PartCategory = "Brakes", PartUnitPrice = 2500m, PartStockQty = 6 },
            new Part { PartName = "Engine Oil Filter", PartSku = "EOF-2001", PartCategory = "Engine", PartUnitPrice = 700m, PartStockQty = 25 }
        };

        var parts = new List<Part>();
        foreach (var seed in partSeeds)
        {
            var part = await context.Parts.FirstOrDefaultAsync(x => x.PartSku == seed.PartSku);
            if (part is null)
            {
                part = seed;
                context.Parts.Add(part);
                await context.SaveChangesAsync();
            }

            parts.Add(part);
        }

        return parts;
    }

    private static async Task GetOrCreateOrderGraphAsync(
        AppDbContext context,
        Admin admin,
        Staff staff,
        Vendor vendor,
        Customer customer,
        Vehicle vehicle,
        Part part)
    {
        var order = await context.Orders.FirstOrDefaultAsync(x =>
            x.CustomerId == customer.CustomerId &&
            x.VehiclePlate == vehicle.VehiclePlate &&
            x.StaffId == staff.StaffId);

        if (order is null)
        {
            order = new Order
            {
                OrderDate = DateTime.UtcNow.AddDays(-3),
                OrderStatus = "Completed",
                CustomerId = customer.CustomerId,
                VehiclePlate = vehicle.VehiclePlate,
                StaffId = staff.StaffId,
                AdminId = admin.AdminId,
                VendorId = vendor.VendorId
            };

            context.Orders.Add(order);
            await context.SaveChangesAsync();
        }

        var orderPart = await context.OrderParts.FirstOrDefaultAsync(x => x.OrderId == order.OrderId && x.PartId == part.PartId);
        if (orderPart is null)
        {
            orderPart = new OrderPart
            {
                OrderId = order.OrderId,
                PartId = part.PartId,
                QtyOrdered = 2,
                LineTotal = 5000m
            };

            context.OrderParts.Add(orderPart);
            await context.SaveChangesAsync();
        }

        var invoice = await context.Invoices.FirstOrDefaultAsync(x =>
            x.CustomerId == customer.CustomerId &&
            x.StaffId == staff.StaffId &&
            x.InvoiceTotal == 5000m);

        if (invoice is null)
        {
            invoice = new Invoice
            {
                InvoiceDate = DateTime.UtcNow.AddDays(-2),
                InvoiceTotal = 5000m,
                InvoiceEmailed = false,
                DiscountPct = 10m,
                IsPaid = false,
                DueDate = DateTime.UtcNow.AddDays(7),
                CustomerId = customer.CustomerId,
                StaffId = staff.StaffId
            };

            context.Invoices.Add(invoice);
            await context.SaveChangesAsync();
        }

        var orderPartInvoice = await context.OrderPartInvoices.FirstOrDefaultAsync(x =>
            x.OrderId == order.OrderId &&
            x.PartId == part.PartId &&
            x.InvoiceId == invoice.InvoiceId);

        if (orderPartInvoice is null)
        {
            context.OrderPartInvoices.Add(new OrderPartInvoice
            {
                OrderId = order.OrderId,
                PartId = part.PartId,
                InvoiceId = invoice.InvoiceId
            });

            await context.SaveChangesAsync();
        }
    }

    private static async Task GetOrCreateSecondInvoiceAsync(AppDbContext context, Staff staff, Customer customer)
    {
        var invoiceExists = await context.Invoices.AnyAsync(x =>
            x.CustomerId == customer.CustomerId &&
            x.InvoiceTotal == 7200m);

        if (invoiceExists)
        {
            return;
        }

        context.Invoices.Add(new Invoice
        {
            InvoiceDate = DateTime.UtcNow.AddDays(-40),
            InvoiceTotal = 7200m,
            InvoiceEmailed = false,
            DiscountPct = 0m,
            IsPaid = false,
            DueDate = DateTime.UtcNow.AddDays(-5),
            CustomerId = customer.CustomerId,
            StaffId = staff.StaffId
        });

        await context.SaveChangesAsync();
    }

    private static async Task GetOrCreatePurchaseAsync(AppDbContext context, Vendor vendor)
    {
        var purchaseExists = await context.Purchases.AnyAsync(x =>
            x.VendorId == vendor.VendorId &&
            x.PurchaseTotal == 15000m);

        if (purchaseExists)
        {
            return;
        }

        context.Purchases.Add(new Purchase
        {
            PurchaseDate = DateTime.UtcNow.AddDays(-10),
            PurchaseTotal = 15000m,
            VendorId = vendor.VendorId
        });

        await context.SaveChangesAsync();
    }
}
