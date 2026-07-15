
﻿namespace LegalFlow.Infrastructure.Data.Configuration.Cases;


﻿internal class CaseConfiguration : IEntityTypeConfiguration<Case>

{
    public void Configure(EntityTypeBuilder<Case> builder)
    {
        builder.HasMany(c => c.CaseAssignments)
            .WithOne(c => c.Case)
            .HasForeignKey(c => c.CaseId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

