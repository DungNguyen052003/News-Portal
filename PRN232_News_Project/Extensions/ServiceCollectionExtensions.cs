using PRN232_News_Project.Services;

namespace PRN232_News_Project.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddDbInitializer(this IServiceCollection services)
        {
            return services.AddTransient<DbInitializerService>();
        }

        public static async Task<IApplicationBuilder> UseDbInitializerAsync(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var initializer = scope.ServiceProvider.GetRequiredService<DbInitializerService>();
            await initializer.InitializeAsync();
            return app;
        }
    }
} 