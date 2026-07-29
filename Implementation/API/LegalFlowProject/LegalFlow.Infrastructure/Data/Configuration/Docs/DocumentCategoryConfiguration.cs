using LegalFlow.Entities.Models.Docs;

namespace LegalFlow.Infrastructure.Data.Configuration.Docs;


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

        builder.HasData(
           new DocumentCategory
           {
               Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
               Name = "مذكرة دفاع",
               StorageFolder = "DefenseMemos",
               IsAdmin = true
           },
           new DocumentCategory
           {
               Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
               Name = "مذكرة جواب",
               StorageFolder = "ReplyMemos",
               IsAdmin = true
           },
           new DocumentCategory
           {
               Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
               Name = "عقد إيجار",
               StorageFolder = "LeaseContracts",
               IsAdmin = true
           },
           new DocumentCategory
           {
               Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
               Name = "عقد عمل",
               StorageFolder = "EmploymentContracts",
               IsAdmin = true

           },
           new DocumentCategory
           {
               Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
               Name = "دعوى قضائية",
               StorageFolder = "Lawsuits",
               IsAdmin = true
           },
           new DocumentCategory
           {
               Id = Guid.Parse("66666666-6666-6666-6666-666666666666"),
               Name = "لائحة اعتراضية",
               StorageFolder = "ObjectionPleadings",
               IsAdmin = true
           }
       );

    }
}
