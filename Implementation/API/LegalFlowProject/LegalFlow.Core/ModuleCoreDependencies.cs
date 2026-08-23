using LegalFlow.Application.IServices.Subscriptions;
﻿using LegalFlow.Application.BackgroundJobs.Subscriptions;
using LegalFlow.Application.Common.Behaviors;
using LegalFlow.Application.IServices.Usage;
using LegalFlow.Application.Services.Subscriptions;
using LegalFlow.Application.Services.Usage;
using LegalFlow.Core.Common.Behaviors;
using LegalFlow.Core.Pipelines.FilePipeLine;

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


        #region File PipeLine
        services.AddScoped<IPipelineStep<TextCleaningContext>, NormalizeLineBreaksStep>();

        services.AddScoped<IPipelineStep<TextCleaningContext>, RemoveEmptyLinesStep>();

        services.AddScoped<IPipelineStep<TextCleaningContext>, RemoveExtraSpacesStep>();

        services.AddScoped<IPipelineStep<TextCleaningContext>, NormalizeUnicodeStep>();

        services.AddScoped<IPipelineStep<TextCleaningContext>, TrimTextStep>();

        services.AddScoped<TextCleaningPipeline>();

        #endregion


        services.AddScoped<IUsageService, UsageService>();

        services.AddScoped<ISubscriptionService, SubscriptionService>();

        services.AddScoped<ISubscriptionActivationService, SubscriptionActivationService>();

        services.AddScoped<AssignDefaultFreePlanJob>();

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(AiUsageBehavior<,>));


        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(DocumentAnalysisBehavior<,>));



        return services;
    }
}
