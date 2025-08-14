using Microsoft.EntityFrameworkCore;
using WebApp.Models;
namespace WebApp
{
    public static class Extensions
    {
        public static IServiceCollection AddDatabaseContext(this IServiceCollection services)
        {
            services.AddDbContext<DatabaseContext>
            (
                options => options.UseSqlite("Data Source=database.sqlite")
            );
            return services;
        }

        public static IServiceCollection AddQRCodeOtpAuth(this IServiceCollection services)
        {
            services.AddSingleton<QRCodeOtpAuth>();
            return services;
        }
    }
}
