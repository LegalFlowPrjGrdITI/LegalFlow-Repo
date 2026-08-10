using LegalFlow.Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class SpecializationConfiguration
    : IEntityTypeConfiguration<Specialization>
{
    public void Configure(
        EntityTypeBuilder<Specialization> builder)
    {
        builder.ToTable("Specialization");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired();
    }
}