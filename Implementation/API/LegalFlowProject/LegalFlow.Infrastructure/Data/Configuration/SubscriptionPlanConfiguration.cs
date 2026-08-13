using LegalFlow.Entities.Models.SubscriptionPlans;

namespace LegalFlow.Infrastructure.Data.Configuration;


public class SubscriptionPlanConfiguration : IEntityTypeConfiguration<SubscriptionPlan>
{
    public void Configure(EntityTypeBuilder<SubscriptionPlan> builder)
    {
        // Primary Key
        builder.HasKey(p => p.Id);

        // Properties Configuration
        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.Price)
            .HasColumnType("decimal(18,2)");

        builder.HasMany(p => p.Subscriptions)
            .WithOne(s => s.Plan)
            .HasForeignKey(s => s.PlanId)
            .OnDelete(DeleteBehavior.Restrict); // يمنع الحذف التلقائي لتجنب الـ Cycle

        //builder.HasData(
        //    new SubscriptionPlan
        //    {
        //        Id = Guid.Parse("B9003BA1-47C8-4078-8EC1-CF4539CB289F"),
        //        Name = "Free",
        //        Price = 0,
        //        DailyAiQuota = 3,
        //        MaxFileSizeInMB = 2,
        //        StorageLimitInMB = 10,
        //        IsActive = true
        //    },
        //    new SubscriptionPlan
        //    {
        //        Id = Guid.Parse("S9003BA1-47C8-4078-8EC1-CF4539CB289F"),
        //        Name = "Professional",
        //        Price = 499,
        //        DailyAiQuota = 20,
        //        MaxFileSizeInMB = 5,
        //        StorageLimitInMB = 50,
        //        IsActive = true
        //    },
        //    new SubscriptionPlan
        //    {
        //        Id = Guid.Parse("S9303BA1-47C8-4078-8EC1-CF4539CB289F"),
        //        Name = "Enterprise",
        //        Price = 999,
        //        DailyAiQuota = 60, // Unlimited
        //        MaxFileSizeInMB = 10,
        //        StorageLimitInMB = 150, // Unlimited
        //        IsActive = true
        //    }
        //);
    }
}