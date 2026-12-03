namespace ArturRios.Util.Test.Sut;

/// <summary>
/// A startup filter of the app's own, as an API registers one to branch its pipeline ahead of everything else (a
/// metrics endpoint answered only on its own port, say): <c>GET /edge-port</c> answers, from this filter's middleware,
/// the local port the request arrived on.
/// </summary>
public sealed class EdgePortFilter : IStartupFilter
{
    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
    {
        app.Use((context, nextMiddleware) => context.Request.Path == "/edge-port"
            ? Results.Ok(context.Connection.LocalPort).ExecuteAsync(context)
            : nextMiddleware(context));

        next(app);
    };
}
