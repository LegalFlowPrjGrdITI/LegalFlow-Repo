namespace LegalFlow.Infrastructure.Data.Configuration.Chats.ClientAI;

using LegalFlow.Entities.Models.Chats.ClientChatAI;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ConversationClientAIConfiguration : IEntityTypeConfiguration<ConversationClientAI>
{
    public void Configure(EntityTypeBuilder<ConversationClientAI> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.ConversationMode)
            .IsRequired()
            .HasConversion<int>();

        // 1. Change DeleteBehavior from Cascade to Restrict/NoAction to prevent multiple cascade paths
        builder.HasOne(c => c.Client)
            .WithMany()
            .HasForeignKey(c => c.ClientId)
            .OnDelete(DeleteBehavior.Restrict); // <--- التعديل هنا

        // 2. Current Document Relationship
        builder.HasOne(c => c.CurrentDocument)
            .WithMany()
            .HasForeignKey(c => c.CurrentDocumentId)
            .OnDelete(DeleteBehavior.SetNull);

        // 3. Navigation Relationships for Messages
        builder.HasMany(c => c.Messages)
            .WithOne(m => m.ConversationClientAI)
            .HasForeignKey(m => m.ConversationClientAIId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(c => c.Messages)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public class ConversationClientAIMessageConfiguration : IEntityTypeConfiguration<ConversationClientAIMessage>
{
    public void Configure(EntityTypeBuilder<ConversationClientAIMessage> builder)
    {
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Content)
            .IsRequired();

        builder.Property(m => m.Role)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(m => m.Type)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(m => m.FilePath)
            .HasMaxLength(500)
            .IsRequired(false);

        // Backing Field Configuration for ReadOnly Collection _findings
        builder.HasMany(m => m.Findings)
            .WithOne(f => f.Message)
            .HasForeignKey(f => f.ConversationClientAIMessageId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(m => m.Findings)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}


public class ClientAnalysisFindingConfiguration : IEntityTypeConfiguration<ClientAnalysisFinding>
{
    public void Configure(EntityTypeBuilder<ClientAnalysisFinding> builder)
    {
        builder.HasKey(f => f.Id);

        builder.Property(f => f.ClauseTitle)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(f => f.IssueDescription)
            .IsRequired();

        builder.Property(f => f.Recommendation)
            .IsRequired();

        builder.Property(f => f.RiskLevel)
            .IsRequired()
            .HasConversion<int>();
    }
}

public class ClientDocumentConfiguration : IEntityTypeConfiguration<ClientDocument>
{
    public void Configure(EntityTypeBuilder<ClientDocument> builder)
    {
        builder.HasKey(d => d.Id);

        builder.Property(d => d.FileName)
            .IsRequired()
            .HasMaxLength(260);

        builder.Property(d => d.FilePath)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(d => d.VectorCollectionId)
            .HasMaxLength(150)
            .IsRequired(false);

        builder.HasOne(d => d.Client)
            .WithMany()
            .HasForeignKey(d => d.ClientId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}


