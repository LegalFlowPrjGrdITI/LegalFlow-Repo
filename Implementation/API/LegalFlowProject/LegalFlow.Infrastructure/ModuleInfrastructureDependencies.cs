using LegalFlow.Entities.Helpers;
using LegalFlow.Infrastructure.AI.Chunks;
using LegalFlow.Infrastructure.AI.Embedding;
using LegalFlow.Infrastructure.AI.ExtractFile;
using LegalFlow.Infrastructure.AI.Qdrant;
using Microsoft.Extensions.Options;
using OpenAI.Embeddings;
using Qdrant.Client;
using StackExchange.Redis;
using System.Net.Http.Headers;

namespace LegalFlow.Infrastructure;

public static class ModuleInfrastructureDependencies
{
    public static IServiceCollection InfrastructureDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        // Configure SQL Server
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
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





        //services.AddScoped<ITextExtractor, PdfTextExtractor>();
        services.AddScoped<ITextExtractor, DocxTextExtractor>();
        services.AddScoped<LawChunker>();
        services.AddScoped<QdrantIndexer>();

        services.AddHttpClient<IEmbedding, OpenAiEmbedding>(client =>
        {
            client.BaseAddress = new Uri("https://api.openai.com/");
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", configuration["OpenAI:ApiKey"]);
        });

        services.AddSingleton(new QdrantClient("localhost", 6334)); // gRPC port




        #region Open AI + Qdrant Cloud

        services.AddSingleton(provider =>
        {
            var apiKey = configuration["OpenAI:ApiKey"]!;

            return new EmbeddingClient(
                model: "text-embedding-3-small",
                apiKey: apiKey);
        });



        // configre json to OpenAISettings
        services.Configure<OpenAISettings>(configuration.GetSection("OpenAI"));
        //services.AddSingleton<IEmbeddingService, OpenAIEmbeddingService>();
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

        return services;
    }
}
