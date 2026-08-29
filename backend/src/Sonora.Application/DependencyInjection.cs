using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Sonora.Application.Common.Behaviours;
using Sonora.Application.Search;

namespace Sonora.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(assembly);
            configuration.AddOpenBehavior(typeof(ValidationBehaviour<,>));
        });
        services.AddValidatorsFromAssembly(assembly);
        services.AddSingleton<ITrackMatcher, TrackMatcher>();

        return services;
    }
}
