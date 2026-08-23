using LegalFlow.Entities.Models.SubscriptionPlans;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LegalFlow.Persistence.Configurations.SubscriptionPlans;

public class SubscriptionPlanConfiguration : IEntityTypeConfiguration<SubscriptionPlan>
{
    public void Configure(EntityTypeBuilder<SubscriptionPlan> builder)
    {
        builder.ToTable("SubscriptionPlans");

        builder.HasKey(sp => sp.Id);

        builder.Property(sp => sp.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(sp => sp.Price)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(sp => sp.DailyAiQuota)
            .IsRequired();

        builder.Property(sp => sp.MaxFileSizeInBytes)
            .IsRequired();

        builder.Property(sp => sp.StorageLimitInBytes)
            .IsRequired();

        builder.Property(sp => sp.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(sp => sp.IsLawyer)
            .IsRequired()
            .HasDefaultValue(true);

        // SubscriptionPlan -> UserSubscriptions
        builder.HasMany(sp => sp.Subscriptions)
            .WithOne(us => us.Plan)
            .HasForeignKey(us => us.PlanId)
            .OnDelete(DeleteBehavior.NoAction);

        // Admin -> SubscriptionPlans
        builder.HasOne(sp => sp.CreatedByAdmin)
            .WithMany()
            .HasForeignKey(sp => sp.CreatedByAdminId)
            .OnDelete(DeleteBehavior.SetNull);

        // Helps when getting active plans
        // separately for lawyers and clients.
        builder.HasIndex(sp => new
        {
            sp.IsLawyer,
            sp.IsActive
        });
        builder.HasIndex(sp => new
        {
            sp.Name,
            sp.IsLawyer
        }).IsUnique();
    }

}


public class UserSubscriptionConfiguration
    : IEntityTypeConfiguration<UserSubscription>
{
    public void Configure(EntityTypeBuilder<UserSubscription> builder)
    {
        builder.ToTable("UserSubscriptions");

        builder.HasKey(us => us.Id);

        builder.Property(us => us.StartDate)
            .IsRequired();

        builder.Property(us => us.EndDate)
            .IsRequired(false);

        builder.Property(us => us.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(us => us.AutoRenew)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(us => us.CancelledAt)
            .IsRequired(false);

        builder.Property(us => us.CancellationReason)
            .HasMaxLength(250)
            .IsRequired(false);

        // User -> UserSubscription
        builder.HasOne(us => us.User)
            .WithMany()
            .HasForeignKey(us => us.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        // SubscriptionPlan -> UserSubscription
        builder.HasOne(us => us.Plan)
            .WithMany(sp => sp.Subscriptions)
            .HasForeignKey(us => us.PlanId)
            .OnDelete(DeleteBehavior.NoAction);

        // Quickly find user's active subscription.
        builder.HasIndex(us => new
        {
            us.UserId,
            us.IsActive
        });
    }
}


public class UserDailyUsageConfiguration
    : IEntityTypeConfiguration<UserDailyUsage>
{
    public void Configure(EntityTypeBuilder<UserDailyUsage> builder)
    {
        builder.ToTable("UserDailyUsages");

        builder.HasKey(udu => udu.Id);

        builder.Property(udu => udu.Date)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(udu => udu.RequestCount)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(udu => udu.BlockedUntil)
            .IsRequired(false);

        // User -> Daily Usage
        builder.HasOne(udu => udu.User)
            .WithMany()
            .HasForeignKey(udu => udu.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // One usage record per user per day.
        builder.HasIndex(udu => new
        {
            udu.UserId,
            udu.Date
        })
        .IsUnique();
    }
}


public class UserFileConfiguration
    : IEntityTypeConfiguration<UserFile>
{
    public void Configure(EntityTypeBuilder<UserFile> builder)
    {
        builder.ToTable("UserFiles");

        builder.HasKey(uf => uf.Id);

        builder.Property(uf => uf.FileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(uf => uf.FileSizeBytes)
            .IsRequired();

        builder.Property(uf => uf.UploadedAt)
            .IsRequired();

        // User -> UserFile
        builder.HasOne(uf => uf.User)
            .WithMany()
            .HasForeignKey(uf => uf.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Used for counting files and calculating storage.
        builder.HasIndex(uf => uf.UserId);
    }
}


public class InvoicePlanConfiguration
    : IEntityTypeConfiguration<InvoicePlan>
{
    public void Configure(EntityTypeBuilder<InvoicePlan> builder)
    {
        builder.ToTable("InvoicePlans");

        builder.HasKey(ip => ip.Id);

        builder.Property(ip => ip.InvoiceNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(ip => ip.InvoiceNumber)
            .IsUnique();

        // Financial values
        builder.Property(ip => ip.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(ip => ip.TaxAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(ip => ip.TotalAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(ip => ip.Currency)
            .IsRequired()
            .HasMaxLength(3)
            .HasDefaultValue("SAR");

        builder.Property(ip => ip.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(ip => ip.IssueDate)
            .IsRequired();

        builder.Property(ip => ip.PaidAt)
            .IsRequired(false);

        // Stripe
        builder.Property(ip => ip.StripePaymentIntentId)
            .HasMaxLength(150)
            .IsRequired(false);

        builder.Property(ip => ip.StripeCheckoutSessionId)
            .HasMaxLength(150)
            .IsRequired(false);

        builder.Property(ip => ip.StripeCustomerId)
            .HasMaxLength(150)
            .IsRequired(false);

        builder.Property(ip => ip.StripeSubscriptionId)
            .HasMaxLength(150)
            .IsRequired(false);

        // Payment method
        builder.Property(ip => ip.PaymentMethodType)
            .HasMaxLength(50)
            .IsRequired(false);

        builder.Property(ip => ip.CardLast4)
            .HasMaxLength(10)
            .IsRequired(false);

        builder.Property(ip => ip.CardBrand)
            .HasMaxLength(50)
            .IsRequired(false);

        // Receipt
        builder.Property(ip => ip.ReceiptUrl)
            .IsRequired(false);

        // Failure information
        builder.Property(ip => ip.FailureCode)
            .HasMaxLength(100)
            .IsRequired(false);

        builder.Property(ip => ip.FailureMessage)
            .IsRequired(false);

        // User -> Invoice
        builder.HasOne(ip => ip.User)
            .WithMany()
            .HasForeignKey(ip => ip.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        // UserSubscription -> Invoice
        builder.HasOne(ip => ip.Subscription)
            .WithMany(us => us.Invoices)
            .HasForeignKey(ip => ip.SubscriptionId)
            .OnDelete(DeleteBehavior.NoAction);

        // Indexes
        builder.HasIndex(ip => ip.UserId);

        builder.HasIndex(ip => ip.SubscriptionId);

        builder.HasIndex(ip => ip.StripePaymentIntentId);

        builder.HasIndex(ip => ip.StripeCheckoutSessionId);

        builder.HasIndex(ip => ip.StripeSubscriptionId);
    }
}