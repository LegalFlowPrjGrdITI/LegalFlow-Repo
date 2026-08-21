namespace LegalFlow.Infrastructure.Data.Configuration.Seeder;

using Role = Entities.Models.Auth.Role;
internal class RoleSeederDataConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.HasData(
           new Role
           {
               Id = Guid.Parse("11111111-1111-1111-3333-111111111111"),
               Name = "Admin",
               NormalizedName = "ADMIN",
               ConcurrencyStamp = "11111111-3333-1111-1111-111111111111"
           },
           new Role
           {
               Id = Guid.Parse("22222222-2222-1111-2222-222222222222"),
               Name = "Lawyer",
               NormalizedName = "LAWYER",
               ConcurrencyStamp = "22222222-2222-2222-1111-222222222222"
           },
           new Role
           {
               Id = Guid.Parse("33333333-3333-7777-4444-333333333333"),
               Name = "SubLawyer",
               NormalizedName = "SUBLAWYER",
               ConcurrencyStamp = "33333333-4444-6666-3333-333333333333"
           },
            new Role
            {
                Id = Guid.Parse("33333333-3333-3333-4444-333333333333"),
                Name = "Client",
                NormalizedName = "CLIENT",
                ConcurrencyStamp = "33333333-4444-3333-3333-333333333333"
            },
            new Role
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                Name = "TempClient",
                NormalizedName = "TEMPCLIENT",
                ConcurrencyStamp = "44444444-5555-4444-4444-444444444444"
            }
       );
    }
}
