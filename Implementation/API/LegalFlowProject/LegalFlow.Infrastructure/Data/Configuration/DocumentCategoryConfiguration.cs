

using LegalFlow.Entities.Models.Docs;

namespace LegalFlow.Infrastructure.Data.Configuration
{
    internal class DocumentCategoryConfiguration : IEntityTypeConfiguration<DocumentCategory>
    {
        public void Configure(EntityTypeBuilder<DocumentCategory> builder)
        {
            // Table name
            builder.ToTable("DocumentCategories");

            builder.Property(dc => dc.StorageFolder)
                .HasMaxLength(256);

            builder.Property(dc => dc.Name)
                .HasMaxLength(256);

            builder.HasMany(dc => dc.Documents)
                .WithOne(dc => dc.DocumentCategory)
                .HasForeignKey(dc => dc.DocumentCategoryId)
                .OnDelete(DeleteBehavior.NoAction);
                ;

            //builder.HasData(
            //    new DocumentCategory
            //    {
            //        Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            //        Name = "صحيفة دعوى",
            //        StorageFolder = "Statements"
            //    },
            //    new DocumentCategory
            //    {
            //        Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            //        Name = "عقد",
            //        StorageFolder = "Contracts"
            //    },
            //    new DocumentCategory
            //    {
            //        Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
            //        Name = "حكم",
            //        StorageFolder = "Judgments"
            //    },
            //    new DocumentCategory
            //    {
            //        Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
            //        Name = "إيصال",
            //        StorageFolder = "Receipts"
            //    },
            //    new DocumentCategory
            //    {
            //        Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
            //        Name = "أخرى",
            //        StorageFolder = "Others"
            //    }
            //);

        }
    }
}
