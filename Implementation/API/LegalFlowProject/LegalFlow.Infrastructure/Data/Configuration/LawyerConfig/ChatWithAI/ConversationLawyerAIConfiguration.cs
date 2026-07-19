using LegalFlow.Entities.Models.Chats.LawyerChatAI;

namespace LegalFlow.Infrastructure.Data.Configuration.LawyerConfig.ChatWithAI;

internal class ConversationLawyerAIConfiguration : IEntityTypeConfiguration<ConversationLawyerAI>
{
    public void Configure(EntityTypeBuilder<ConversationLawyerAI> builder)
    {

        builder.ToTable("ConversationLawyerAIs");


        builder.HasOne(dc => dc.Lawyer)
            .WithMany(dc => dc.ConversationLawyerAIs)
            .HasForeignKey(dc => dc.LawyerId)
            .OnDelete(DeleteBehavior.NoAction);

    }
}