using LegalFlow.Entities.Models.Conversations;

namespace LegalFlow.Infrastructure.Data.Configuration.Conversations;

internal sealed class ClientMessageConfiguration : IEntityTypeConfiguration<ClientMessage>
{
    public void Configure(EntityTypeBuilder<ClientMessage> builder)
    {
        builder.ToTable("ClientMessages");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Text)
            .HasMaxLength(4000)
            .IsRequired();

        builder.Property(x => x.MessageType)
            .IsRequired();

        builder.Property(x => x.ReadAt);

        builder.HasOne(x => x.Conversation)
            .WithMany(x => x.Messages)
            .HasForeignKey(x => x.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Sender)
            .WithMany()
            .HasForeignKey(x => x.SenderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Attachments)
            .WithOne(x => x.Message)
            .HasForeignKey(x => x.MessageId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.ConversationId);

        builder.HasIndex(x => new
        {
            x.ConversationId,
            x.CreatedAt
        });
    }
}
