using Microsoft.AspNetCore.Identity;
using Serilog;
using Marketplace.Api;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog((context, services, config) => config
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/application-.log", rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 7));
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<IRegistrationRepository, RegistrationRepository>();
builder.Services.AddScoped<IPasswordHasher<Registration>, PasswordHasher<Registration>>();
builder.Services.AddScoped<RegistrationService>();
var app = builder.Build();
app.UseSerilogRequestLogging();
app.UseExceptionHandler();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();
app.Run();
public partial class Program { }
