using Application.Common.Behaviors;
using MediatR;
using MudBlazor.Services;

namespace InventorySystem.Extensions
{
    public static class PresentationExtensions
    {
        public static IServiceCollection AddPresentationServices(this IServiceCollection services)
        {
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));

            services.AddRazorComponents()
                .AddInteractiveServerComponents();

            services.AddMudServices();

            return services;
        }
    }
}
