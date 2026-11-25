using Microsoft.AspNetCore.Identity;
using Step5.Interfaces;
using Step5.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();


builder.Services.AddScoped<IUserService, UserService>();

var app = builder.Build();

// people try to conenect with you by using http prototocol you should redirect to the https protocol
app.UseHttpsRedirection();   // MIddleware  First cabin
//https://localhost:7108
//1. we can navigate
// why ??


//httpcontext

//Logging mecanisam
app.Use((HttpContext context, RequestDelegate next) =>
{
    string? userName = context.Request.Headers["UserName"];
    Console.WriteLine(userName);

    return next(context);   //https://localhost:7108/api/users/getuser or middleware
});


//authetnication
app.Use((HttpContext context , RequestDelegate next) =>
{
    string? userName =   context.Request.Headers["UserName"];
    if(userName != "Madan")
    {
        context.Response.StatusCode = 401;   //un
        return context.Response.WriteAsync("Unauthorized User");
    }
    else
    {
         //context.Response.StatusCode = 200;   //un
         //context.Response.WriteAsync("Authorized User");
        return  next(context);   //https://localhost:7108/api/users/getusers
    }
});



//autherization
app.Use((HttpContext context, RequestDelegate next) =>
{
    string? userName = context.Request.Headers["UserName"];
    string? APIKEY = context.Request.Headers["APIKEY"];

    if (userName == "Madan" && APIKEY  == "!@#$6789")
    {
        return next(context);   //https://localhost:7108/api/users/getusers
    }
    else
    {
        context.Response.StatusCode = 401;   //un
        return context.Response.WriteAsync("Unauthorized User");
    }
});






app.MapControllers();

app.Run();
