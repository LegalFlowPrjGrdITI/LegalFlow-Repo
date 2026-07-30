
namespace LegalFlow.Infrastructure.Data.Configuration.Users;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.UserName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.Email)
            //.IsRequired()
            .HasMaxLength(150);

        builder.HasIndex(u => u.Email)
            .IsUnique()
            .HasFilter("[Email] IS NOT NULL");

        builder.HasMany(u => u.Documents)
            .WithOne(d => d.UploadedByUser)
            .HasForeignKey(d => d.CreatedByUserId)
            .OnDelete(DeleteBehavior.NoAction);

    }
}
