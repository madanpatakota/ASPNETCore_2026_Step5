namespace Step5.Middleware
{
    public class AuthenticationMiddleware
    {
        private readonly RequestDelegate _next;

        public AuthenticationMiddleware(RequestDelegate next)
        {
            _next = next;
            //next = _next;
        }


        public async Task InvokeAsync(HttpContext context)
        {
            string? userName = context.Request.Headers["UserName"];
            if (userName != "Madan")
            {
                context.Response.StatusCode = 401;   //un
                await context.Response.WriteAsync("Unauthorized User"); // you have to stop here 
                return;
            }
            else
            {
                //context.Response.StatusCode = 200;   //un
                //context.Response.WriteAsync("Authorized User");
                await _next(context);   //https://localhost:7108/api/users/getusers
            }
        }

    }
}
