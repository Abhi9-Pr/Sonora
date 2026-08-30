namespace Sonora.Api.Endpoints;

public static class EndpointRouteBuilderExtensions
{
    public static WebApplication MapEndpointGroups(this WebApplication app)
    {
        var v1 = app.MapGroup("/v1").RequireAuthorization();
        foreach (var type in typeof(IEndpointGroup).Assembly.GetTypes()
                     .Where(type => type is { IsClass: true, IsAbstract: false }
                                    && typeof(IEndpointGroup).IsAssignableFrom(type)))
        {
            var group = (IEndpointGroup)Activator.CreateInstance(type)!;
            group.Map(v1);
        }

        return app;
    }
}
