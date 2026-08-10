
namespace LegalFlow.Infrastructure.Data.Configuration;

internal class ConsultationConfiguration : IEntityTypeConfiguration<Consultation>
{
    public void Configure(EntityTypeBuilder<Consultation> builder)
    {
        builder.HasOne(c => c.Case)
            .WithMany()
            .HasForeignKey(c => c.CaseId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
