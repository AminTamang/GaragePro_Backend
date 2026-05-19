using GaragePro.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GaragePro.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Staff> Staffs => Set<Staff>();
    public DbSet<Admin> Admins => Set<Admin>();
    public DbSet<Vendor> Vendors => Set<Vendor>();
    public DbSet<Part> Parts => Set<Part>();
    public DbSet<OrderPart> OrderParts => Set<OrderPart>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<OrderPartInvoice> OrderPartInvoices => Set<OrderPartInvoice>();
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<OrderPartPurchase> OrderPartPurchases => Set<OrderPartPurchase>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<OrderPartPurchaseAppt> OrderPartPurchaseAppts => Set<OrderPartPurchaseAppt>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<UnavailablePartRequest> UnavailablePartRequests => Set<UnavailablePartRequest>();
    public DbSet<OrderPartPurchaseApptReview> OrderPartPurchaseApptReviews => Set<OrderPartPurchaseApptReview>();
    public DbSet<AiAlert> AiAlerts => Set<AiAlert>();
    public DbSet<OrderPartPurchaseApptReviewAiAlert> OrderPartPurchaseApptReviewAiAlerts => Set<OrderPartPurchaseApptReviewAiAlert>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<OrderPartPurchaseApptReviewAiAlertNotification> OrderPartPurchaseApptReviewAiAlertNotifications => Set<OrderPartPurchaseApptReviewAiAlertNotification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Staff>().HasKey(x => x.StaffId);
        modelBuilder.Entity<Admin>().HasKey(x => x.AdminId);
        modelBuilder.Entity<Customer>().HasKey(x => x.CustomerId);
        modelBuilder.Entity<Vendor>().HasKey(x => x.VendorId);
        modelBuilder.Entity<Part>().HasKey(x => x.PartId);
        modelBuilder.Entity<Order>().HasKey(x => x.OrderId);
        modelBuilder.Entity<Invoice>().HasKey(x => x.InvoiceId);
        modelBuilder.Entity<Purchase>().HasKey(x => x.PurchaseId);
        modelBuilder.Entity<Appointment>().HasKey(x => x.AppointmentId);
        modelBuilder.Entity<Review>().HasKey(x => x.ReviewId);
        modelBuilder.Entity<UnavailablePartRequest>().HasKey(x => x.UnavailablePartRequestId);
        modelBuilder.Entity<AiAlert>().HasKey(x => x.AiAlertId);
        modelBuilder.Entity<Notification>().HasKey(x => x.NotificationId);
        modelBuilder.Entity<StockMovement>().HasKey(x => x.StockMovementId);

        modelBuilder.Entity<StockMovement>()
            .HasOne(x => x.Part)
            .WithMany()
            .HasForeignKey(x => x.PartId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Staff>().HasIndex(x => x.StaffEmail).IsUnique();
        modelBuilder.Entity<Customer>().HasIndex(x => x.CustomerEmail).IsUnique();

        modelBuilder.Entity<Vehicle>().HasKey(x => x.VehiclePlate);

        modelBuilder.Entity<OrderPart>().HasKey(x => new { x.OrderId, x.PartId });
        modelBuilder.Entity<OrderPartInvoice>().HasKey(x => new { x.OrderId, x.PartId, x.InvoiceId });
        modelBuilder.Entity<OrderPartPurchase>().HasKey(x => new { x.OrderId, x.PartId, x.InvoiceId, x.PurchaseId });
        modelBuilder.Entity<OrderPartPurchaseAppt>().HasKey(x => new { x.OrderId, x.PartId, x.InvoiceId, x.PurchaseId, x.AppointmentId });
        modelBuilder.Entity<OrderPartPurchaseApptReview>().HasKey(x => new { x.OrderId, x.PartId, x.InvoiceId, x.PurchaseId, x.AppointmentId, x.ReviewId });
        modelBuilder.Entity<OrderPartPurchaseApptReviewAiAlert>().HasKey(x => new { x.OrderId, x.PartId, x.InvoiceId, x.PurchaseId, x.AppointmentId, x.ReviewId, x.AiAlertId });
        modelBuilder.Entity<OrderPartPurchaseApptReviewAiAlertNotification>().HasKey(x => new { x.OrderId, x.PartId, x.InvoiceId, x.PurchaseId, x.AppointmentId, x.ReviewId, x.AiAlertId, x.NotificationId });

        modelBuilder.Entity<Part>().Property(x => x.PartUnitPrice).HasPrecision(10, 2);
        modelBuilder.Entity<OrderPart>().Property(x => x.LineTotal).HasPrecision(10, 2);
        modelBuilder.Entity<Invoice>().Property(x => x.InvoiceTotal).HasPrecision(10, 2);
        modelBuilder.Entity<Invoice>().Property(x => x.DiscountPct).HasPrecision(5, 2);
        modelBuilder.Entity<Purchase>().Property(x => x.PurchaseTotal).HasPrecision(10, 2);

        modelBuilder.Entity<Order>()
            .HasOne(x => x.Customer)
            .WithMany(x => x.Orders)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .HasOne(x => x.Vehicle)
            .WithMany(x => x.Orders)
            .HasForeignKey(x => x.VehiclePlate)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .HasOne(x => x.Staff)
            .WithMany(x => x.Orders)
            .HasForeignKey(x => x.StaffId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .HasOne(x => x.Admin)
            .WithMany(x => x.Orders)
            .HasForeignKey(x => x.AdminId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .HasOne(x => x.Vendor)
            .WithMany(x => x.Orders)
            .HasForeignKey(x => x.VendorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Vehicle>()
            .HasOne(x => x.Customer)
            .WithMany(x => x.Vehicles)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderPart>()
            .HasOne(x => x.Order)
            .WithMany(x => x.OrderParts)
            .HasForeignKey(x => x.OrderId);

        modelBuilder.Entity<OrderPart>()
            .HasOne(x => x.Part)
            .WithMany(x => x.OrderParts)
            .HasForeignKey(x => x.PartId);

        modelBuilder.Entity<Invoice>()
            .HasOne(x => x.Customer)
            .WithMany(x => x.Invoices)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Invoice>()
            .HasOne(x => x.Staff)
            .WithMany(x => x.Invoices)
            .HasForeignKey(x => x.StaffId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<OrderPartInvoice>()
            .HasOne(x => x.OrderPart)
            .WithMany(x => x.OrderPartInvoices)
            .HasForeignKey(x => new { x.OrderId, x.PartId });

        modelBuilder.Entity<OrderPartInvoice>()
            .HasOne(x => x.Invoice)
            .WithMany(x => x.OrderPartInvoices)
            .HasForeignKey(x => x.InvoiceId);

        modelBuilder.Entity<Purchase>()
            .HasOne(x => x.Vendor)
            .WithMany(x => x.Purchases)
            .HasForeignKey(x => x.VendorId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<OrderPartPurchase>()
            .HasOne(x => x.OrderPartInvoice)
            .WithMany(x => x.OrderPartPurchases)
            .HasForeignKey(x => new { x.OrderId, x.PartId, x.InvoiceId });

        modelBuilder.Entity<OrderPartPurchase>()
            .HasOne(x => x.Purchase)
            .WithMany(x => x.OrderPartPurchases)
            .HasForeignKey(x => x.PurchaseId);

        modelBuilder.Entity<Appointment>()
            .HasOne(x => x.Customer)
            .WithMany(x => x.Appointments)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Appointment>()
            .HasOne(x => x.Vehicle)
            .WithMany(x => x.Appointments)
            .HasForeignKey(x => x.VehiclePlate)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<OrderPartPurchaseAppt>()
            .HasOne(x => x.OrderPartPurchase)
            .WithMany(x => x.OrderPartPurchaseAppts)
            .HasForeignKey(x => new { x.OrderId, x.PartId, x.InvoiceId, x.PurchaseId });

        modelBuilder.Entity<OrderPartPurchaseAppt>()
            .HasOne(x => x.Appointment)
            .WithMany(x => x.OrderPartPurchaseAppts)
            .HasForeignKey(x => x.AppointmentId);

        modelBuilder.Entity<OrderPartPurchaseApptReview>()
            .HasOne(x => x.OrderPartPurchaseAppt)
            .WithMany(x => x.OrderPartPurchaseApptReviews)
            .HasForeignKey(x => new { x.OrderId, x.PartId, x.InvoiceId, x.PurchaseId, x.AppointmentId });

        modelBuilder.Entity<OrderPartPurchaseApptReview>()
            .HasOne(x => x.Review)
            .WithMany(x => x.OrderPartPurchaseApptReviews)
            .HasForeignKey(x => x.ReviewId);

        modelBuilder.Entity<Review>()
            .HasOne(x => x.Customer)
            .WithMany(x => x.Reviews)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Review>()
            .HasOne(x => x.Appointment)
            .WithMany()
            .HasForeignKey(x => x.AppointmentId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Review>()
            .HasOne(x => x.Vehicle)
            .WithMany(x => x.Reviews)
            .HasForeignKey(x => x.VehiclePlate)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<UnavailablePartRequest>()
            .HasOne(x => x.Customer)
            .WithMany(x => x.UnavailablePartRequests)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UnavailablePartRequest>()
            .HasOne(x => x.Vehicle)
            .WithMany(x => x.UnavailablePartRequests)
            .HasForeignKey(x => x.VehiclePlate)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<AiAlert>()
            .HasOne(x => x.Customer)
            .WithMany()
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<AiAlert>()
            .HasOne(x => x.Vehicle)
            .WithMany(x => x.AiAlerts)
            .HasForeignKey(x => x.VehiclePlate)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<OrderPartPurchaseApptReviewAiAlert>()
            .HasOne(x => x.OrderPartPurchaseApptReview)
            .WithMany(x => x.OrderPartPurchaseApptReviewAiAlerts)
            .HasForeignKey(x => new { x.OrderId, x.PartId, x.InvoiceId, x.PurchaseId, x.AppointmentId, x.ReviewId });

        modelBuilder.Entity<OrderPartPurchaseApptReviewAiAlert>()
            .HasOne(x => x.AiAlert)
            .WithMany(x => x.OrderPartPurchaseApptReviewAiAlerts)
            .HasForeignKey(x => x.AiAlertId);

        modelBuilder.Entity<OrderPartPurchaseApptReviewAiAlertNotification>()
            .HasOne(x => x.OrderPartPurchaseApptReviewAiAlert)
            .WithMany(x => x.OrderPartPurchaseApptReviewAiAlertNotifications)
            .HasForeignKey(x => new { x.OrderId, x.PartId, x.InvoiceId, x.PurchaseId, x.AppointmentId, x.ReviewId, x.AiAlertId });

        modelBuilder.Entity<OrderPartPurchaseApptReviewAiAlertNotification>()
            .HasOne(x => x.Notification)
            .WithMany(x => x.OrderPartPurchaseApptReviewAiAlertNotifications)
            .HasForeignKey(x => x.NotificationId);
    }
}
