namespace LegalFlow.Infrastructure.Data.Configuration.Seeder;



internal class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.HasData(
            new Role
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Admin",
                NormalizedName = "ADMIN",
                ConcurrencyStamp = "1"
            },
            new Role
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name = "Lawyer",
                NormalizedName = "LAWYER",
                ConcurrencyStamp = "2"
            },
            new Role
            {
                Id = Guid.Parse("22222222-3333-2222-2222-222222222222"),
                Name = "SubLawyer",
                NormalizedName = "SUBLAWYER",
                ConcurrencyStamp = "3"
            },
            new Role
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Name = "Client",
                NormalizedName = "CLIENT",
                ConcurrencyStamp = "4"
            }
        );
    }
}


