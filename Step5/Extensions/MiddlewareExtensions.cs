using Step5.Middleware;
using System.Xml.Serialization;

namespace Step5.Extensions
{
    public static class MiddlewareExtensions
    {
        //extenisonmethod to maintian the my middlewares
        public static IApplicationBuilder UseCustomMiddeware(this IApplicationBuilder app)
        {
            app.UseMiddleware<LoggingMiddleware>();
            app.UseMiddleware<AuthenticationMiddleware>();
            app.UseMiddleware<AutherizationMiddleware>();

            return app;
        }

    }
}




//john  -->  "J"
// what is the type and what is the return type
//String retun char

//    public static class StringExtension
//    {
//        public static char GetFirstLetter(this string str)
//        {
//            char c = str[0].touppercase();
//            return c;
//        }
//    }

//    public class myclass
//    {
//        static void bac()
//        {
//            char first = "Madan".GetFirstLetter();   //"M"
//        }
//    }
//}


//one extension method for string or somthin class or antying
// if you are having notes proper - revision is just 2-5 mins - code example


// How we will see the Logs in Cloud