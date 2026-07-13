using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Infrastructure.Data.Configuration.Users
{
    public class ClientConfiguration : IEntityTypeConfiguration<Client>
    {
        public void Configure(EntityTypeBuilder<Client> builder)
        {
          
            builder.Property(c => c.NationalId)
                .IsRequired()
                .HasMaxLength(20);

            builder.HasIndex(c => c.NationalId)
                .IsUnique()
                .HasFilter("[NationalId] IS NOT NULL");

            builder.HasMany(c => c.CaseAssignments)
                .WithOne(ca => ca.Client)  
                .HasForeignKey(ca => ca.ClientId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
