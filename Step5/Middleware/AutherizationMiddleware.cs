namespace Step5.Middleware
{
    public class AutherizationMiddleware
    {
        private readonly RequestDelegate _next;

        public AutherizationMiddleware(RequestDelegate next)
        {
            _next = next;
            //next = _next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            string? userName = context.Request.Headers["UserName"];
            string? APIKEY = context.Request.Headers["APIKEY"];

            if (userName == "Madan" && APIKEY == "!@#$6789")
            {
                //return next(context);   //https://localhost:7108/api/users/getusers
                await _next(context);
            }
            else
            {
                context.Response.StatusCode = 401;   //un
                await context.Response.WriteAsync("Unauthorized User");
                return;
            }
        }

    }
}
