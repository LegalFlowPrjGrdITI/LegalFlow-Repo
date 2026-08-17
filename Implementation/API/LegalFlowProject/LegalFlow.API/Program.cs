using LegalFlow.Api.Filters;
using LegalFlow.API.Hubs;
using LegalFlow.API.Hubs.Chats;
using LegalFlow.Core.Features.CaseFeatures.Sessions.Commands.Models;
using LegalFlow.Core.Mapping.Lawyers;
using LegalFlow.Infrastructure.azure;
using LegalFlow.Infrastructure.IRepository.azure;


/*
 Server=tcp:inteke46-iti.database.windows.net,1433;Initial Catalog=free-sql-db-2259675;Persist Security Info=False;User ID=CloudSA0bcc3b25;Password=Legalflow123!!!;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
 
 Server=db59651.public.databaseasp.net; Database=db59651; User Id=db59651; Password=3Si#h7-Y+R9j; Encrypt=False;TrustServerCertificate=True; MultipleActiveResultSets=True;
 */

using LegalFlow.Infrastructure.IRepository.SignalR;
using LegalFlow.Infrastructure.Repository.SignalR;
using MediatR;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Register Swagger
builder.Services.AddEndpointsApiExplorer();

//Hub
builder.Services.AddSignalR();

#region DI

builder.Services
    .AddSwaggerGen(builder.Configuration)
    .InfrastructureDependencies(builder.Configuration)
    .CoreDependencies(builder.Configuration)
    .EnableLocalization()
    .EnableIUrlHelper()
    .AddHttpContextAccessor()
    .EnableCORS()
    .AddHangfire(builder.Configuration)
    .AddServiceRegisteration(builder.Configuration)
    .AddServiceAuthentication(builder.Configuration)
    .AddServiceAuthorization(builder.Configuration);

builder.Services.AddAutoMapper(typeof(LawyerProfile));
builder.Services.AddScoped<IChatNotifier, ChatNotifier>();
builder.Services.AddSingleton<IUserConnectionManager, UserConnectionManager>();
builder.Services.AddScoped<IDocumentIntelligenceService, DocumentIntelligenceService>();
builder.Services.AddScoped<IChunkingService, ChunkingService>();

builder.Services.AddHttpClient<IEmbeddingService, EmbeddingService>();
builder.Services.AddHttpClient<IVectorStoreService, QdrantService>(client =>
{
    client.BaseAddress = new Uri("http://localhost:6333");
});
builder.Services.AddScoped<AiUsageFilter>();
#endregion


#region GlobalExceptionHandler
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
#endregion

builder.Services.AddSignalR();

var app = builder.Build();


app.UseHangfireDashboard("/hangfire");

using (var scope = app.Services.CreateScope())
{
    var recurringJobManager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();

    recurringJobManager.AddOrUpdate<IMediator>(
        "session-reminders",
        mediator => mediator.Send(new SendSessionRemindersCommand(), CancellationToken.None),
        Cron.Hourly
    );
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}



#region Localization Middleware
var options = app.Services.GetService<IOptions<RequestLocalizationOptions>>();
app.UseRequestLocalization(options.Value);
#endregion

// 3. Mount the dashboard UI
#region hangfire
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = [new HangfireAuthorizationFilter()]
});
//RecurringJob.AddOrUpdate<IRefreshTokenCleanupService>(
//    "cleanup-refresh-tokens", x => x.CleanupAsync(), Cron.Weekly);

#endregion

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseCors("AllowAngular");

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<TokenMiddleware>();

app.MapHub<ChatHub>("/hubs/chat");
app.MapHub<NotificationHub>("/notificationHub");


app.MapControllers();

app.MapGet("/", () =>
{
    return Results.Redirect("/swagger");
});

app.Run();
