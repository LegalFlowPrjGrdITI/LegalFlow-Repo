public class ConsultationConfiguration : IEntityTypeConfiguration<Consultation>
{
    public void Configure(EntityTypeBuilder<Consultation> builder)
    {
        builder.Property(c => c.Price).HasColumnType("decimal(10,2)");

        builder.HasOne(c => c.Lawyer)
               .WithMany(l => l.Consultations)
               .HasForeignKey(c => c.LawyerId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.Client)
               .WithMany()
               .HasForeignKey(c => c.ClientId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.ContactInfo)
               .WithOne(ci => ci.Consultation)
               .HasForeignKey<ContactInfo>(ci => ci.ConsultationId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}