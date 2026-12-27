namespace MVFC.Mediator.Tests.Fixture;

public sealed class AppHostFixture : IAsyncLifetime
{
    private ProjectAppHost _appHost = default!;
    private HttpClient _appHttpClient = default!;

    internal IPlaygroundApiClient PlaygroundApi { get; private set; } = default!;

    public async ValueTask InitializeAsync()
    {
        _appHost = new ProjectAppHost();

        await _appHost.StartAsync().ConfigureAwait(false);

        _appHttpClient = _appHost.CreateHttpClient("api");

        PlaygroundApi = RestService.ForGenerated<IPlaygroundApiClient>(_appHttpClient, new RefitSettings
        {
            ContentSerializer = new SystemTextJsonContentSerializer(new JsonSerializerOptions(JsonSerializerDefaults.Web)
            {
                TypeInfoResolver = new DefaultJsonTypeInfoResolver(),
                Converters =
                {
                    new JsonStringEnumConverter(JsonNamingPolicy.CamelCase),
                },
            }),
        });
    }

    public async ValueTask DisposeAsync()
    {
        _appHttpClient?.Dispose();
        await _appHost.DisposeAsync().ConfigureAwait(false);
    }
}
