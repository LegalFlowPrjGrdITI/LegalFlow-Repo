namespace LegalFlow.Infrastructure.Data.Configuration.Users;

internal class LawyerConfiguration : IEntityTypeConfiguration<Lawyer>
{
    public void Configure(EntityTypeBuilder<Lawyer> builder)
    {
        builder.HasMany(c => c.CaseAssignments)
            .WithOne(c => c.Lawyer)
            .HasForeignKey(c => c.LawyerId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(c => c.Reviews)
            .WithOne(c => c.Lawyer)
            .HasForeignKey(c => c.LawyerId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}