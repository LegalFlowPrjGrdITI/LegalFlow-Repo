using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Infrastructure.Data.Configuration.Cases
{
    public class CaseAssignmentConfiguration : IEntityTypeConfiguration<CaseAssignment>
    {
        public void Configure(EntityTypeBuilder<CaseAssignment> builder)
        {
            builder.HasOne(ca => ca.Case)
                .WithMany(c => c.CaseAssignments)
                .HasForeignKey(ca => ca.CaseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ca => ca.Lawyer)
                .WithMany(l => l.CaseAssignments)
                .HasForeignKey(ca => ca.LawyerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ca => ca.Client)
                .WithMany(c => c.CaseAssignments)
                .HasForeignKey(ca => ca.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

             builder.HasOne(ca => ca.AssignedByUser)
            .WithMany()
            .HasForeignKey(ca => ca.AssignedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
            }
    }
}
