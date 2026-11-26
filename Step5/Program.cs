using Step5.Extensions;
using Step5.Interfaces;
using Step5.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.DIExtensions();

var app = builder.Build();

app.UseHttpsRedirection();

app.UseCustomMiddeware();

app.MapControllers();

app.Run();
