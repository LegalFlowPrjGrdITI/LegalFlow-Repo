
using LegalFlow.Entities.Models.Chat;

using LegalFlow.Entities.Models.Docs;
using Role = LegalFlow.Entities.Models.Auth.Role;


namespace LegalFlow.Infrastructure.Data;

// add-migration init -o "Data/Migrations"

//public class AppDbContextFactory
//    : IDesignTimeDbContextFactory<AppDbContext>
//{
//    public AppDbContext CreateDbContext(string[] args)
//    {
//        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();


// optionsBuilder.UseSqlServer(
//"Data Source=.;Initial Catalog=LegalFlowDb;Integrated Security=True;Trust Server Certificate=True");
// "Server=db59651.public.databaseasp.net; Database=db59651; User Id=db59651; Password=3Si#h7-Y+R9j; Encrypt=False;TrustServerCertificate=True; MultipleActiveResultSets=True;");


//        optionsBuilder.UseSqlServer(
//           "Server=db59622.databaseasp.net; Database=db59622; User Id=db59622; Password=b_3C+Ry9E5#k; Encrypt=False; MultipleActiveResultSets=True;  ");


//        return new AppDbContext(optionsBuilder.Options);
//    }
//}
public class AppDbContext : IdentityDbContext<User, Role, Guid>
{

    #region CTOR
    public AppDbContext() { }
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    #endregion

    #region DbSets :


    public DbSet<UserRefreshToken> UserRefreshTokens { get; set; }

    #region Users
    public DbSet<Admin> Admins { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<Lawyer> Lawyers { get; set; }

    #endregion
    public DbSet<Claim> Claims { get; set; }
    public DbSet<Court> Courts { get; set; }
    public DbSet<Session> Sessions { get; set; }


    #endregion

    public DbSet<Notification> Notifications { get; set; }

    #region Cases

    public DbSet<Case> Cases { get; set; }
    public DbSet<CaseAssignment> CaseAssignments { get; set; }
    public DbSet<CaseParty> CaseParties { get; set; }

    #endregion

    #region Docs
    public DbSet<Document> Documents { get; set; }
    public DbSet<DocumentCategory> DocumentCategories { get; set; }
    public DbSet<DocumentSection> DocumentSections { get; set; }
    public DbSet<DocumentField> DocumentFields { get; set; }
    public DbSet<DocumentFieldValue> DocumentFieldValues { get; set; }

    #endregion

    public DbSet<ClientMessage> ClientMessages => Set<ClientMessage>();

    public DbSet<MessageAttachment> MessageAttachments => Set<MessageAttachment>();

    public DbSet<LawyerWorkingHours> LawyerWorkingHours => Set<LawyerWorkingHours>();

    public DbSet<CaseActivity> CaseActivities => Set<CaseActivity>();

    public DbSet<Qualification> Qualifications => Set<Qualification>();

    public DbSet<LawyerSpecialization> LawyerSpecializations => Set<LawyerSpecialization>();

    public DbSet<Specialization> Specializations { get; set; }

    #region Lawyer 

    #region Chat With AI 
    public DbSet<ConversationLawyerAI> ConversationLawyerAIs { get; set; }
    public DbSet<ConversationLawyerAIMessage> ConversationLawyerAIMessages { get; set; }

    #endregion
    #endregion

    // OnModelCreating
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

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
