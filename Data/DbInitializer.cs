using GaragePro.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GaragePro.Data;

public static class DbInitializer
{
    private const string DemoPassword = "Password123!";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<AppDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        await EnsureRolesAsync(roleManager);

        var admin = await GetOrCreateAdminAsync(context);
        var staffs = await GetOrCreateStaffAsync(context);
        var vendors = await GetOrCreateVendorsAsync(context);
        var customers = await GetOrCreateCustomersAsync(context);
        var vehicles = await GetOrCreateVehiclesAsync(context, customers);
        var parts = await GetOrCreatePartsAsync(context);

        await GetOrCreateSaleGraphAsync(
            context,
            admin,
            staffs[0],
            vendors[0],
            customers[0],
            vehicles[0],
            new[]
            {
                (parts[0], 2),
                (parts[2], 1)
            },
            DateTime.UtcNow.AddDays(-3),
            isPaid: true,
            invoiceEmailed: false);

        await GetOrCreateSaleGraphAsync(
            context,
            admin,
            staffs[0],
            vendors[1],
            customers[0],
            vehicles[0],
            new[]
            {
                (parts[1], 2)
            },
            DateTime.UtcNow.AddDays(-1),
            isPaid: true,
            invoiceEmailed: false);

        await GetOrCreateOverdueInvoiceAsync(
            context,
            admin,
            staffs[0],
            vendors[1],
            customers[1],
            vehicles[1],
            new[]
            {
                (parts[0], 1),
                (parts[3], 4)
            });

        await GetOrCreateSaleGraphAsync(
            context,
            admin,
            staffs[1],
            vendors[2],
            customers[2],
            vehicles[2],
            new[]
            {
                (parts[4], 1),
                (parts[5], 2)
            },
            DateTime.UtcNow.AddDays(-6),
            isPaid: false,
            invoiceEmailed: false);

        await GetOrCreateSaleGraphAsync(
            context,
            admin,
            staffs[1],
            vendors[0],
            customers[3],
            vehicles[3],
            new[]
            {
                (parts[1], 3),
                (parts[3], 4)
            },
            DateTime.UtcNow.AddDays(-12),
            isPaid: true,
            invoiceEmailed: true);

        await GetOrCreatePurchaseAsync(context, vendors[2], parts);
        var appointment = await GetOrCreateAppointmentAsync(context, customers[0], vehicles[0], DateTime.UtcNow.AddDays(2), "Scheduled", "Routine maintenance and inspection");
        var completedAppointment = await GetOrCreateAppointmentAsync(context, customers[1], vehicles[1], DateTime.UtcNow.AddDays(-8), "Completed", "Brake pad fitting and oil change");
        await GetOrCreateReviewAsync(context, customers[0], vehicles[0], appointment, 5, "Quick service and helpful staff.", DateTime.UtcNow.AddDays(-1));
        await GetOrCreateReviewAsync(context, customers[1], vehicles[1], completedAppointment, 4, "Good service and clear explanation.", DateTime.UtcNow.AddDays(-7));
        await GetOrCreateUnavailablePartRequestAsync(context, customers[2], vehicles[2], "Alloy Wheel", "Need a matching alloy wheel for current vehicle setup.", DateTime.UtcNow.AddDays(-2));
        await GetOrCreateUnavailablePartRequestAsync(context, customers[3], vehicles[3], "Radiator Fan", "Requested urgently for overheating issue.", DateTime.UtcNow.AddDays(-4));

        await EnsureUserAsync(userManager, "admin@garagepro.local", "GaragePro Admin", "Admin", null, null);
        foreach (var staff in staffs)
        {
            await EnsureUserAsync(userManager, staff.StaffEmail, staff.StaffName, "Staff", null, staff.StaffId);
        }

        var customerForLogin = customers.FirstOrDefault(x => x.CustomerEmail == "customer.demo@garagepro.local")
            ?? await GetOrCreateCustomerAsync(context, "Customer Demo", "customer.demo@garagepro.local", "9844444444", "Biratnagar");

        if (!await context.Vehicles.AnyAsync(x => x.VehiclePlate == "BA-3-PA-9999"))
        {
            context.Vehicles.Add(new Vehicle
            {
                CustomerId = customerForLogin.CustomerId,
                VehiclePlate = "BA-3-PA-9999",
                VehicleMake = "Suzuki",
                VehicleModel = "Swift",
                VehicleType = "Car",
                VehicleYear = 2021
            });
            await context.SaveChangesAsync();
        }

        await EnsureUserAsync(userManager, customerForLogin.CustomerEmail, customerForLogin.CustomerName, "Customer", customerForLogin.CustomerId, null);

        await GetOrCreateSeedStockMovementsAsync(context);
        await GetOrCreateSeedNotificationsAsync(context);

        await context.SaveChangesAsync();
    }

    private static async Task GetOrCreateSeedStockMovementsAsync(AppDbContext context)
    {
        if (await context.StockMovements.AnyAsync())
        {
            return;
        }

        var orderParts = await context.OrderParts
            .Include(x => x.Part)
            .Include(x => x.Order)
            .ToListAsync();

        foreach (var orderPart in orderParts)
        {
            if (orderPart.Part is null) continue;

            context.StockMovements.Add(new StockMovement
            {
                PartId = orderPart.PartId,
                MovementType = "Sale",
                QuantityChange = -orderPart.QtyOrdered,
                QuantityAfter = orderPart.Part.PartStockQty,
                ReferenceId = orderPart.OrderId,
                Notes = $"Seed sale for order #{orderPart.OrderId}",
                CreatedAt = orderPart.Order?.OrderDate ?? DateTime.UtcNow
            });
        }

        var purchases = await context.Purchases.OrderBy(x => x.PurchaseId).ToListAsync();
        foreach (var purchase in purchases)
        {
            var linkedPart = await context.OrderPartPurchases
                .Where(x => x.PurchaseId == purchase.PurchaseId)
                .Select(x => x.PartId)
                .FirstOrDefaultAsync();

            if (linkedPart == 0) continue;

            var part = await context.Parts.FindAsync(linkedPart);
            if (part is null) continue;

            context.StockMovements.Add(new StockMovement
            {
                PartId = part.PartId,
                MovementType = "Purchase",
                QuantityChange = 5,
                QuantityAfter = part.PartStockQty,
                ReferenceId = purchase.PurchaseId,
                Notes = $"Seed purchase #{purchase.PurchaseId}",
                CreatedAt = purchase.PurchaseDate
            });
        }

        await context.SaveChangesAsync();
    }

    private static async Task GetOrCreateSeedNotificationsAsync(AppDbContext context)
    {
        var lowStockPart = await context.Parts.FirstOrDefaultAsync(x => x.PartSku == "BP-1001");
        if (lowStockPart is not null &&
            !await context.Notifications.AnyAsync(x => x.NotifType == "LowStock" && x.PartId == lowStockPart.PartId))
        {
            context.Notifications.Add(new Notification
            {
                NotifType = "LowStock",
                PartId = lowStockPart.PartId,
                NotifMessage = $"Part '{lowStockPart.PartName}' is low in stock. Remaining quantity: {lowStockPart.PartStockQty}.",
                NotifSent = false,
                IsRead = false,
                CreatedAt = DateTime.UtcNow.AddHours(-2)
            });
        }

        var overdueInvoice = await context.Invoices
            .FirstOrDefaultAsync(x => !x.IsPaid && x.DueDate.HasValue && x.DueDate.Value < DateTime.UtcNow);

        if (overdueInvoice is not null &&
            !await context.Notifications.AnyAsync(x => x.NotifType == "OverdueCreditReminder" && x.InvoiceId == overdueInvoice.InvoiceId))
        {
            context.Notifications.Add(new Notification
            {
                NotifType = "OverdueCreditReminder",
                CustomerId = overdueInvoice.CustomerId,
                InvoiceId = overdueInvoice.InvoiceId,
                NotifMessage = $"Invoice {overdueInvoice.InvoiceId} is overdue. Please clear the unpaid amount.",
                NotifSent = true,
                IsRead = false,
                CreatedAt = DateTime.UtcNow.AddDays(-3)
            });
        }

        if (!await context.Notifications.AnyAsync(x => x.NotifType == "System" && x.CustomerId == null))
        {
            context.Notifications.Add(new Notification
            {
                NotifType = "System",
                NotifMessage = "GaragePro demo data loaded. Use Admin notifications to run low-stock checks.",
                NotifSent = false,
                IsRead = false,
                CreatedAt = DateTime.UtcNow.AddMinutes(-30)
            });
        }

        await context.SaveChangesAsync();
    }

    private static async Task EnsureRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        foreach (var role in new[] { "Admin", "Staff", "Customer" })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    private static async Task EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string fullName,
        string role,
        int? customerId,
        int? staffId)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = fullName,
                AppRole = role,
                CustomerId = customerId,
                StaffId = staffId,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(user, DemoPassword);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Failed to seed identity user '{email}': {string.Join(", ", result.Errors.Select(x => x.Description))}");
            }
        }
        else
        {
            user.FullName = fullName;
            user.AppRole = role;
            user.CustomerId = customerId;
            user.StaffId = staffId;
            user.EmailConfirmed = true;
            await userManager.UpdateAsync(user);
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            var existingRoles = await userManager.GetRolesAsync(user);
            if (existingRoles.Count > 0)
            {
                await userManager.RemoveFromRolesAsync(user, existingRoles);
            }

            await userManager.AddToRoleAsync(user, role);
        }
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

    private static async Task<List<Staff>> GetOrCreateStaffAsync(AppDbContext context)
    {
        var staffSeeds = new[]
        {
            new Staff
            {
                StaffName = "Amin Tamang",
                StaffEmail = "amin.staff@example.com",
                StaffPhone = "9800000100",
                StaffRole = "Staff"
            },
            new Staff
            {
                StaffName = "Sanjog Shrestha",
                StaffEmail = "sanjog.staff@example.com",
                StaffPhone = "9800000101",
                StaffRole = "Staff"
            }
        };

        var staffs = new List<Staff>();
        foreach (var seed in staffSeeds)
        {
            var staff = await context.Staffs.FirstOrDefaultAsync(x => x.StaffEmail == seed.StaffEmail);
            if (staff is null)
            {
                staff = seed;
                context.Staffs.Add(staff);
                await context.SaveChangesAsync();
            }

            staffs.Add(staff);
        }

        return staffs;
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
        var customers = new List<Customer>
        {
            await GetOrCreateCustomerAsync(context, "Amit Sharma", "amit.sharma@example.com", "9811111111", "Kathmandu"),
            await GetOrCreateCustomerAsync(context, "Nisha Rai", "nisha.rai@example.com", "9822222222", "Pokhara"),
            await GetOrCreateCustomerAsync(context, "Prakash Gurung", "prakash.gurung@example.com", "9833333333", "Butwal"),
            await GetOrCreateCustomerAsync(context, "Sita Karki", "sita.karki@example.com", "9845555555", "Lalitpur")
        };

        return customers;
    }

    private static async Task<Customer> GetOrCreateCustomerAsync(AppDbContext context, string name, string email, string? phone, string? address)
    {
        var customer = await context.Customers.FirstOrDefaultAsync(x => x.CustomerEmail == email);
        if (customer is not null)
        {
            return customer;
        }

        customer = new Customer
        {
            CustomerName = name,
            CustomerEmail = email,
            CustomerPhone = phone,
            Address = address
        };

        context.Customers.Add(customer);
        await context.SaveChangesAsync();
        return customer;
    }

    private static async Task<List<Vehicle>> GetOrCreateVehiclesAsync(AppDbContext context, IReadOnlyList<Customer> customers)
    {
        var vehicleSeeds = new[]
        {
            new Vehicle { VehiclePlate = "BA-2-PA-1234", CustomerId = customers[0].CustomerId, VehicleMake = "Toyota", VehicleModel = "Yaris", VehicleType = "Car", VehicleYear = 2018 },
            new Vehicle { VehiclePlate = "LU-4-PA-4321", CustomerId = customers[1].CustomerId, VehicleMake = "Honda", VehicleModel = "Shine", VehicleType = "Bike", VehicleYear = 2020 },
            new Vehicle { VehiclePlate = "GA-1-CHA-5678", CustomerId = customers[2].CustomerId, VehicleMake = "Mahindra", VehicleModel = "Bolero", VehicleType = "Jeep", VehicleYear = 2017 },
            new Vehicle { VehiclePlate = "BA-4-PA-2468", CustomerId = customers[3].CustomerId, VehicleMake = "Hyundai", VehicleModel = "i20", VehicleType = "Car", VehicleYear = 2019 }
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
            new Part { PartName = "Engine Oil Filter", PartSku = "EOF-2001", PartCategory = "Engine", PartUnitPrice = 700m, PartStockQty = 25 },
            new Part { PartName = "Clutch Plate", PartSku = "CP-3001", PartCategory = "Transmission", PartUnitPrice = 3100m, PartStockQty = 14 },
            new Part { PartName = "Spark Plug", PartSku = "SP-4001", PartCategory = "Ignition", PartUnitPrice = 450m, PartStockQty = 40 },
            new Part { PartName = "Air Filter", PartSku = "AF-5001", PartCategory = "Engine", PartUnitPrice = 950m, PartStockQty = 18 },
            new Part { PartName = "Headlight Bulb", PartSku = "HB-6001", PartCategory = "Electrical", PartUnitPrice = 350m, PartStockQty = 30 }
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

    private static async Task<(Order Order, Invoice Invoice)> GetOrCreateSaleGraphAsync(
        AppDbContext context,
        Admin admin,
        Staff staff,
        Vendor vendor,
        Customer customer,
        Vehicle vehicle,
        IEnumerable<(Part Part, int Quantity)> items,
        DateTime orderDate,
        bool isPaid,
        bool invoiceEmailed)
    {
        var itemList = items.ToList();
        var totalQuantity = itemList.Sum(x => x.Quantity);
        var subtotal = itemList.Sum(x => x.Part.PartUnitPrice * x.Quantity);
        var discountPct = subtotal > 5000m ? 10m : 0m;
        var finalTotal = subtotal - (subtotal * discountPct / 100m);

        var existingInvoice = await context.Invoices.FirstOrDefaultAsync(x =>
            x.CustomerId == customer.CustomerId &&
            x.StaffId == staff.StaffId &&
            x.InvoiceTotal == finalTotal &&
            x.InvoiceDate.Date == orderDate.Date);

        if (existingInvoice is not null)
        {
            var existingOrder = await context.Orders.FirstAsync(x =>
                x.CustomerId == customer.CustomerId &&
                x.VehiclePlate == vehicle.VehiclePlate &&
                x.StaffId == staff.StaffId &&
                x.OrderDate.Date == orderDate.Date);

            return (existingOrder, existingInvoice);
        }

        var order = new Order
        {
            OrderDate = orderDate,
            OrderStatus = "Completed",
            CustomerId = customer.CustomerId,
            VehiclePlate = vehicle.VehiclePlate,
            StaffId = staff.StaffId,
            AdminId = admin.AdminId,
            VendorId = vendor.VendorId
        };

        context.Orders.Add(order);
        await context.SaveChangesAsync();

        foreach (var (part, quantity) in itemList)
        {
            context.OrderParts.Add(new OrderPart
            {
                OrderId = order.OrderId,
                PartId = part.PartId,
                QtyOrdered = quantity,
                LineTotal = part.PartUnitPrice * quantity
            });
        }

        var invoice = new Invoice
        {
            InvoiceDate = orderDate.AddHours(2),
            InvoiceTotal = finalTotal,
            InvoiceEmailed = invoiceEmailed,
            DiscountPct = discountPct,
            IsPaid = isPaid,
            DueDate = isPaid ? null : orderDate.AddDays(30),
            CustomerId = customer.CustomerId,
            StaffId = staff.StaffId
        };

        context.Invoices.Add(invoice);
        await context.SaveChangesAsync();

        foreach (var (part, _) in itemList)
        {
            context.OrderPartInvoices.Add(new OrderPartInvoice
            {
                OrderId = order.OrderId,
                PartId = part.PartId,
                InvoiceId = invoice.InvoiceId
            });
        }

        await context.SaveChangesAsync();
        return (order, invoice);
    }

    private static async Task GetOrCreateOverdueInvoiceAsync(
        AppDbContext context,
        Admin admin,
        Staff staff,
        Vendor vendor,
        Customer customer,
        Vehicle vehicle,
        IEnumerable<(Part Part, int Quantity)> items)
    {
        var existing = await context.Invoices.FirstOrDefaultAsync(x =>
            x.CustomerId == customer.CustomerId &&
            !x.IsPaid &&
            x.DueDate.HasValue &&
            x.DueDate.Value.Date < DateTime.UtcNow.Date &&
            x.InvoiceTotal == 4300m);

        if (existing is not null)
        {
            return;
        }

        var graph = await GetOrCreateSaleGraphAsync(
            context,
            admin,
            staff,
            vendor,
            customer,
            vehicle,
            items,
            DateTime.UtcNow.AddDays(-40),
            isPaid: false,
            invoiceEmailed: false);

        graph.Invoice.DueDate = DateTime.UtcNow.AddDays(-5);
        await context.SaveChangesAsync();
    }

    private static async Task GetOrCreatePurchaseAsync(AppDbContext context, Vendor vendor, IReadOnlyList<Part> parts)
    {
        var purchaseExists = await context.Purchases.AnyAsync(x =>
            x.VendorId == vendor.VendorId &&
            x.PurchaseTotal == 15000m);

        if (purchaseExists)
        {
            return;
        }

        var purchase = new Purchase
        {
            PurchaseDate = DateTime.UtcNow.AddDays(-10),
            PurchaseTotal = 15000m,
            VendorId = vendor.VendorId
        };

        context.Purchases.Add(purchase);
        await context.SaveChangesAsync();

        var invoiceLink = await context.OrderPartInvoices.OrderBy(x => x.InvoiceId).FirstOrDefaultAsync();
        if (invoiceLink is not null)
        {
            context.OrderPartPurchases.Add(new OrderPartPurchase
            {
                OrderId = invoiceLink.OrderId,
                PartId = invoiceLink.PartId,
                InvoiceId = invoiceLink.InvoiceId,
                PurchaseId = purchase.PurchaseId
            });
        }

        if (parts[0].PartStockQty < 8)
        {
            parts[0].PartStockQty = 8;
        }

        parts[1].PartStockQty = Math.Max(parts[1].PartStockQty, 25);
        await context.SaveChangesAsync();
    }

    private static async Task<Appointment> GetOrCreateAppointmentAsync(
        AppDbContext context,
        Customer customer,
        Vehicle vehicle,
        DateTime appointmentDate,
        string status,
        string notes)
    {
        var appointment = await context.Appointments.FirstOrDefaultAsync(x =>
            x.CustomerId == customer.CustomerId &&
            x.VehiclePlate == vehicle.VehiclePlate &&
            x.ApptDate.Date == appointmentDate.Date);

        if (appointment is not null)
        {
            return appointment;
        }

        appointment = new Appointment
        {
            CustomerId = customer.CustomerId,
            VehiclePlate = vehicle.VehiclePlate,
            ApptDate = appointmentDate,
            ApptStatus = status,
            ApptNotes = notes
        };

        context.Appointments.Add(appointment);
        await context.SaveChangesAsync();
        return appointment;
    }

    private static async Task GetOrCreateReviewAsync(
        AppDbContext context,
        Customer customer,
        Vehicle vehicle,
        Appointment appointment,
        byte rating,
        string comment,
        DateTime reviewDate)
    {
        var reviewExists = await context.Reviews.AnyAsync(x =>
            x.CustomerId == customer.CustomerId &&
            x.AppointmentId == appointment.AppointmentId);

        if (reviewExists)
        {
            return;
        }

        context.Reviews.Add(new Review
        {
            CustomerId = customer.CustomerId,
            AppointmentId = appointment.AppointmentId,
            VehiclePlate = vehicle.VehiclePlate,
            Rating = rating,
            Comment = comment,
            ReviewDate = reviewDate
        });

        await context.SaveChangesAsync();
    }

    private static async Task GetOrCreateUnavailablePartRequestAsync(
        AppDbContext context,
        Customer customer,
        Vehicle vehicle,
        string partName,
        string description,
        DateTime createdAt)
    {
        var exists = await context.UnavailablePartRequests.AnyAsync(x =>
            x.CustomerId == customer.CustomerId &&
            x.PartName == partName);

        if (exists)
        {
            return;
        }

        context.UnavailablePartRequests.Add(new UnavailablePartRequest
        {
            CustomerId = customer.CustomerId,
            VehiclePlate = vehicle.VehiclePlate,
            PartName = partName,
            Description = description,
            Status = "Pending",
            CreatedAt = createdAt
        });

        await context.SaveChangesAsync();
    }
}
