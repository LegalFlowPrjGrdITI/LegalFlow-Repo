
using LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Abstractions.Implementations;
using LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Abstractions.Interfaces;
using LegalFlow.Core.Pipelines.FilePipeLine;
using System.Net.Http.Headers;

namespace LegalFlow.Core;

public static class ModuleCoreDependencies
{
    public static IServiceCollection CoreDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        // AddMediatR
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly()));

        //Configuration Of Automapper
        //services.AddAutoMapper(Assembly.GetExecutingAssembly());
        services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
        // Get Validators
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        // 
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        // map json data to class
        services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));

        var supportedCultures = new[]
        {
            new CultureInfo("en-US"),
            new CultureInfo("ar-EG")
        };

        services.Configure<RequestLocalizationOptions>(options =>
        {
            options.DefaultRequestCulture = new RequestCulture("en-US");

            options.SupportedCultures = supportedCultures;
            options.SupportedUICultures = supportedCultures;

            options.RequestCultureProviders = new[]
            {
                new AcceptLanguageHeaderRequestCultureProvider()
            };
        });




        services.AddScoped<ITextExtractor, PdfTextExtractor>();
        //services.AddScoped<ITextExtractor, DocxTextExtractor>();
        services.AddScoped<LawChunker>();
        services.AddScoped<QdrantIndexer>();

        services.AddHttpClient<IEmbeddingService, OpenAiEmbeddingService>(client =>
        {
            client.BaseAddress = new Uri("https://api.openai.com/");
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", configuration["OpenAI:ApiKey"]);
        });

        services.AddSingleton(new QdrantClient("localhost", 6334)); // gRPC port



        #region File PipeLine
        services.AddScoped<IPipelineStep<TextCleaningContext>, NormalizeLineBreaksStep>();

        services.AddScoped<IPipelineStep<TextCleaningContext>, RemoveEmptyLinesStep>();

        services.AddScoped<IPipelineStep<TextCleaningContext>, RemoveExtraSpacesStep>();

        services.AddScoped<IPipelineStep<TextCleaningContext>, NormalizeUnicodeStep>();

        services.AddScoped<IPipelineStep<TextCleaningContext>, TrimTextStep>();

        //services.AddScoped<IDocumentProcessingStep, ExtractTextStep>();

        //services.AddScoped<IDocumentProcessingStep, CleanTextStep>();
        services.AddScoped<TextCleaningPipeline>();

        //services.AddScoped<IDocumentProcessingStep, CleanTextStep>();

        //services.AddScoped<DocumentProcessingPipeline>();

        #endregion

        #region Open AI + Qdrant Cloud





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
