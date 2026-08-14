using LegalFlow.Entities.Models.SubscriptionPlans;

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

        builder.Property(sp => sp.MaxFileSizeInMB)
            .IsRequired();

        builder.Property(sp => sp.StorageLimitInMB)
            .IsRequired();

        builder.Property(sp => sp.IsActive)
            .HasDefaultValue(true);

        builder.Property(sp => sp.IsLawyer)
            .HasDefaultValue(true);

        // One-to-Many: SubscriptionPlan -> UserSubscriptions
        builder.HasMany(sp => sp.Subscriptions)
            .WithOne(us => us.Plan)
            .HasForeignKey(us => us.PlanId)
            .OnDelete(DeleteBehavior.NoAction);

        // Optional/Required relationship to Admin (assuming AdminId exists on BaseEntity/Admin)
        builder.HasOne(sp => sp.Admin)
            .WithMany()
            .OnDelete(DeleteBehavior.NoAction);
    }
}
public class UserSubscriptionConfiguration : IEntityTypeConfiguration<UserSubscription>
{
    public void Configure(EntityTypeBuilder<UserSubscription> builder)
    {
        builder.ToTable("UserSubscriptions");

        builder.HasKey(us => us.Id);

        // Foreign Key: User (Changed to Restrict to avoid cascade cycles)
        builder.HasOne(us => us.User)
            .WithMany()
            .HasForeignKey(us => us.UserId)
            .OnDelete(DeleteBehavior.NoAction); // <-- FIX HERE

        // Foreign Key: Plan
        builder.HasOne(us => us.Plan)
            .WithMany(p => p.Subscriptions)
            .HasForeignKey(us => us.PlanId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(us => new { us.UserId, us.IsActive });
    }
}

public class UserDailyUsageConfiguration : IEntityTypeConfiguration<UserDailyUsage>
{
    public void Configure(EntityTypeBuilder<UserDailyUsage> builder)
    {
        builder.ToTable("UserDailyUsages");

        builder.HasKey(udu => udu.Id);

        builder.Property(udu => udu.Date)
            .HasColumnType("date") // Stores date only without time part
            .IsRequired();

        builder.Property(udu => udu.RequestCount)
            .HasDefaultValue(0);

        builder.Property(udu => udu.BlockedUntil)
            .IsRequired(false);

        // Foreign Key: User
        builder.HasOne(udu => udu.User)
            .WithMany()
            .HasForeignKey(udu => udu.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Unique Constraint: One daily usage record per user per day
        builder.HasIndex(udu => new { udu.UserId, udu.Date })
            .IsUnique();
    }
}

public class UserFileConfiguration : IEntityTypeConfiguration<UserFile>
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

        // Foreign Key: User
        builder.HasOne(uf => uf.User)
            .WithMany()
            .HasForeignKey(uf => uf.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(uf => uf.UserId);
    }
}


public class InvoicePlanConfiguration : IEntityTypeConfiguration<InvoicePlan>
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

        builder.Property(ip => ip.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(ip => ip.Currency)
            .IsRequired()
            .HasMaxLength(10)
            .HasDefaultValue("SAR");

        builder.Property(ip => ip.Status)
            .HasConversion<int>() // Stores enum as integer
            .IsRequired();

        builder.Property(ip => ip.PaymentTransactionId)
            .HasMaxLength(100)
            .IsRequired(false);

        // Foreign Key: User
        builder.HasOne(ip => ip.User)
            .WithMany()
            .HasForeignKey(ip => ip.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Foreign Key: Subscription
        builder.HasOne(ip => ip.Subscription)
            .WithMany()
            .HasForeignKey(ip => ip.SubscriptionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

