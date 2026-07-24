

using Microsoft.EntityFrameworkCore.Design;
using Role = LegalFlow.Entities.Models.Auth.Role;

namespace LegalFlow.Infrastructure.Data;

// add-migration init -o "Data/Migrations"

public class AppDbContextFactory
    : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

        optionsBuilder.UseSqlServer(
           "Server=db59198.public.databaseasp.net ; Database=db59198; User Id=db59198; Password=M=s9kH3_E-t6; Encrypt=False; MultipleActiveResultSets=True;");

        return new AppDbContext(optionsBuilder.Options);
    }
}
public class AppDbContext : IdentityDbContext<User, Role, Guid>
{

    #region CTOR
    public AppDbContext() { }
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    #endregion

    #region DbSets :

    #region Users
    public DbSet<Admin> Admins { get; set; }
    public DbSet<Lawyer> Lawyers { get; set; }
    public DbSet<Client> Clients { get; set; }
    #endregion



    #endregion

    // OnModelCreating
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //base.OnModelCreating(modelBuilder);

        //modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        try
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
        catch (Exception ex)
        {
            throw;
        }
    }
}
