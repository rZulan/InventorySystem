using Application.Interfaces;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(connectionString, sqlServerOptions =>
                    sqlServerOptions.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));

            services.AddScoped(provider => provider.GetRequiredService<AppDbContext>() as DbContext);

            services.AddScoped<IProductRepository, ProductRepository>();

            return services;
        }
    }
}
