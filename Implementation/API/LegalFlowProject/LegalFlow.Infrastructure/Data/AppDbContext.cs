


namespace LegalFlow.Infrastructure.Data;

// add-migration init -o "Data/Migrations"

public class AppDbContextFactory
    : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

        optionsBuilder.UseSqlServer(
            "Data Source=.;Initial Catalog=LegalFlowDb;Integrated Security=True;Trust Server Certificate=True");
           //"Server=db59198.public.databaseasp.net ; Database=db59198; User Id=db59198; Password=M=s9kH3_E-t6; Encrypt=False; MultipleActiveResultSets=True;");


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

    
    public DbSet<Admin> Admins { get; set; }
    public DbSet<Case> Cases { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<CaseAssignment> CaseAssignments { get; set; }
    public DbSet<CaseParty> CaseParties { get; set; }
    public DbSet<LegalFlow.Entities.Models.Claim> Claims { get; set; }
    public DbSet<Court> Courts { get; set; }
    public DbSet<Session> Sessions { get; set; }
   
    public DbSet<Document> Documents { get; set; }
    public DbSet<DocumentCategory> DocumentCategories { get; set; }
    public DbSet<Notification> Notifications { get; set; }
  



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
