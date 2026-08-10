public class ConsultationFeeConfiguration : IEntityTypeConfiguration<ConsultationFee>
{
    public void Configure(EntityTypeBuilder<ConsultationFee> builder)
    {
        builder.Property(f => f.Price).HasColumnType("decimal(10,2)");

        builder.HasOne(f => f.Lawyer)
               .WithMany(l => l.ConsultationFees)
               .HasForeignKey(f => f.LawyerId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}