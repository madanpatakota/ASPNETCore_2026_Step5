using Step5.Interfaces;
using Step5.Services;
using System.Runtime.CompilerServices;

namespace Step5.Extensions
{
    public static  class DependencyInjectionExtension
    {
        //
        public static IServiceCollection  DIExtensions(this IServiceCollection Services)
        {
            //Services.addscop
            Services.AddScoped<IUserService, UserService>();

            //Assume that in furture you have to inject many many many services 
            return Services;

        }

    }
}
