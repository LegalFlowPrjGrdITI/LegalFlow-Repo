
﻿namespace LegalFlow.Infrastructure.Data.Configuration.Sessions;


﻿internal class SessionConfiguration : IEntityTypeConfiguration<Session>

{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.Property(d => d.ReminderSent);
    }
}
