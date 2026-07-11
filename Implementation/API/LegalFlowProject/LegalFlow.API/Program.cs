using LegalFlow.Core.Features.AI.QdrantClientFeature.Commands.Models;
using LegalFlow.Infrastructure.AI.Qdrant.Constants;
using MediatR;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Register Swagger
builder.Services.AddEndpointsApiExplorer();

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
    .AddServiceAuthentication(builder.Configuration)
    .AddServiceAuthorization(builder.Configuration)
    .AddServiceRegisteration(builder.Configuration);

#endregion


#region GlobalExceptionHandler
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
#endregion




var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    var medatior = scope.ServiceProvider.GetRequiredService<IMediator>();
    await medatior.Send(new CreateCollectionIfNotExistsCommand(QdrantCollections.LegalDocuments));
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

app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<TokenMiddleware>();

app.MapControllers();

app.Run();
