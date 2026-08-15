
using LegalFlow.Infrastructure.AI.ExtractFile.Structuring;
using LegalFlow.Infrastructure.IRepository.Cloudinary;
using LegalFlow.Infrastructure.PowerBI;
using LegalFlow.Infrastructure.Repository.Cloudinarys;
using LegalFlow.Infrastructure.Services.Stripe;
using LegalFlow.Infrastructure.Settings;

namespace LegalFlow.Infrastructure;

public static class ModuleInfrastructureDependencies
{
    public static IServiceCollection InfrastructureDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        // Configure SQL Server
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));

            options.ConfigureWarnings(w =>
                w.Ignore(RelationalEventId.PendingModelChangesWarning));

            //options.ConfigureWarnings(w =>
            //    w.Ignore(RelationalEventId.PendingModelChangesWarning));

        });

        // Apply Redis Connection : 
        services.AddSingleton<IConnectionMultiplexer>(i =>
        {
            var config = ConfigurationOptions.Parse(configuration.GetConnectionString("redis"));

            return ConnectionMultiplexer.Connect(config);

        });


        //AddScoped Generic Repository
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        //AddScoped Repository Manager   
        services.AddScoped<IRepositoryManager, RepositoryManager>();
        //services.AddScoped<ILawyerRepository, LawyerRepository>();


        services.AddHttpContextAccessor();

        services.AddScoped<ICurrentUserService, CurrentUserService>();

        services.AddScoped<IRefreshTokenCleanupService, RefreshTokenCleanupService>();
        //services.AddScoped<ITextExtractionImageService, TextExtractionService>();
        //services.AddScoped<IDocumentStructuringService, ClaudeDocumentStructuringService>();
        //services.AddScoped<IDocumentStructuringService, OpenAiDocumentStructuringService>();

        services.AddHttpClient<IDocumentStructuringService, OpenAiDocumentStructuringService>(client =>
        {
            client.BaseAddress = new Uri("https://api.openai.com/"); // لازم يبقى فيه Trailing Slash
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", configuration["OpenAI:ApiKey"]);
            client.Timeout = TimeSpan.FromSeconds(60);
        });


        #region Extraction :
        services.AddScoped<ITextExtractorFactory, TextExtractorFactory>();
        services.AddScoped<DocumentTextExtractionService>();

        services.AddSingleton<IOcrEngine, TesseractOcrEngine>();

        services.AddScoped<ITextExtractor, DocxTextExtractor>();
        services.AddScoped<ITextExtractor, PdfTextExtractor>();
        services.AddScoped<ITextExtractor, ImageOcrTextExtractor>();


        #endregion

        #region Open AI + Qdrant Cloud

        services.AddScoped<IAIManager, AIManager>();


        //services.AddScoped<ITextExtractor, PdfTextExtractor>();
        //services.AddScoped<ITextExtractor, DocxTextExtractor>();

        services.AddScoped<LawChunker>();

        services.AddScoped<IQdrantIndexer, QdrantIndexer>();

        services.AddHttpClient<IEmbedding, OpenAiEmbedding>(client =>
        {
            client.BaseAddress = new Uri("https://api.openai.com/");
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", configuration["OpenAI:ApiKey"]);
        });

        //services.AddSingleton(new QdrantClient("localhost", 6334)); // gRPC port

        services.AddHttpClient<ILLModel, LLModel>(client =>
        {
            client.BaseAddress = new Uri("https://api.openai.com/v1/chat/completions");
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", configuration["OpenAI:ApiKey"]);
        });



        services.AddSingleton(provider =>
        {
            var apiKey = configuration["OpenAI:ApiKey"]!;

            return new EmbeddingClient(
                model: "text-embedding-3-small",
                apiKey: apiKey);
        });



        // configre json to OpenAISettings
        services.Configure<OpenAISettings>(configuration.GetSection("OpenAI"));
        services.AddSingleton(sp =>
        {
            var settings = sp
                .GetRequiredService<IOptions<OpenAISettings>>()
                .Value;

            return new OpenAI.OpenAIClient(settings.ApiKey);
        });

        //github: 
        services.Configure<GitHubModelsSettings>(configuration.GetSection("GitHubModels"));

        //add Qdrant Client: 
        services.Configure<QdrantSettings>(configuration.GetSection("Qdrant"));
        services.AddSingleton<QdrantClient>(sp =>
        {
            var settings = sp
               .GetRequiredService<IOptions<QdrantSettings>>()
               .Value;

            return new QdrantClient(
                host: settings.Host,
                https: true,
                apiKey: settings.ApiKey);
        });
        #endregion

        #region Cloudinary

        services.Configure<CloudinarySettings>(configuration.GetSection("Cloudinary"));

        services.AddScoped<ICloudinaryService, CloudinaryService>();
        #endregion

        #region Power BI

        services.Configure<PowerBISettings>(configuration.GetSection("PowerBI"));

        services.AddHttpClient<IPowerBiService, PowerBiService>();
        #endregion


        #region Stripe
        services.Configure<StripeSettings>(configuration.GetSection("Stripe"));

        services.AddScoped<IStripeService, StripeService>();

        //services.AddScoped<IStripeWebhookService, StripeWebhookService>();
        #endregion
        return services;
    }
}
