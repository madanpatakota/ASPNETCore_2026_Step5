using Step5.Extensions;
using Step5.Interfaces;
using Step5.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<IUserService, UserService>();

var app = builder.Build();
app.UseHttpsRedirection();

//app.UseMiddleware<LoggingMiddleware>();
//app.UseMiddleware<AuthenticationMiddleware>();
//app.UseMiddleware<AutherizationMiddleware>();

app.UseCustomMiddeware();

//app.usemi

app.MapControllers();

app.Run();
