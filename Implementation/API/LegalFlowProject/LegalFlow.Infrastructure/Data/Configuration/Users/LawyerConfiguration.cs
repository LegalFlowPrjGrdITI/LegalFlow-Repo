
﻿using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Infrastructure.Data.Configuration.Users
{
    
     public   class LawyerConfiguration : IEntityTypeConfiguration<Lawyer>
    {
        public void Configure(EntityTypeBuilder<Lawyer> builder)
        {
           
            builder.Property(l => l.BarNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(l => l.Rate)
                .HasColumnType("decimal(10,2)");
            builder.ToTable("Lawyers");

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

}