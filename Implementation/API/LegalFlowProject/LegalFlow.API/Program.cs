using LegalFlow.API.Hubs;
using LegalFlow.Core.Mapping.Lawyers;

/*
 Server=db59651.public.databaseasp.net; Database=db59651; User Id=db59651; Password=3Si#h7-Y+R9j; Encrypt=False;TrustServerCertificate=True; MultipleActiveResultSets=True;
 */

using LegalFlow.Core.Mapping.Products;
using LegalFlow.Core.Mapping.Lawyers;
using LegalFlow.Infrastructure.IRepository.SignalR;
using LegalFlow.API.Hubs.Chats;
using LegalFlow.Infrastructure.Repository.SignalR;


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
#endregion


#region GlobalExceptionHandler
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
#endregion

builder.Services.AddSignalR();
var app = builder.Build();
app.MapHub<NotificationHub>("/notificationHub");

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
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = [new HangfireAuthorizationFilter()]
});



//app.UseMiddleware<ErrorHandlerMiddleware>();

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseCors("AllowAngular");

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<TokenMiddleware>();
app.MapHub<ChatHub>("/hubs/chat");
app.MapControllers();

app.Run();
