using System.Runtime.CompilerServices;

namespace Step5.Middleware
{

    //app.Use((HttpContext context, RequestDelegate next) =>
    //{
    //    string? userName = context.Request.Headers["UserName"];
    //    Console.WriteLine(userName);

    //    return next(context);   //https://localhost:7108/api/users/getuser or middleware
    //});
    public class LoggingMiddleware
    {
        public readonly RequestDelegate _next;

        public LoggingMiddleware(RequestDelegate next)   // new Reqquestdelegate()
        {
            _next = next;  // new Reqquestdelegate()
        }
        //invokeasync() //invoke
        public async Task InvokeAsync(HttpContext context)
        {
            string? userName = context.Request.Headers["UserName"];
            
            Console.WriteLine(userName);

            //if (userName == null)
            //{
            //    context.Response.StatusCode = 401;
            //}

            await  _next(context);   //https://localhost:7108/api/users/getuser or middleware
        }

    }
}



//how to register your project into the cloud 
//how to check the services 
//how to montior logs 
