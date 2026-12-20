using GoekeSchwarz.Website;
using GoekeSchwarz.Website.Localization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;

namespace GoekeSchwarz.SiteBuilder;

/// <summary>Renders a page (the App component) to an HTML string, as it looks when the app has started.</summary>
internal sealed class StaticRendering : IAsyncDisposable
{
    private readonly ServiceProvider services = new ServiceCollection()
        .AddLogging()
        .AddSingleton<IJSRuntime, NoJavaScript>()
        .AddSingleton<NavigationManager, NoNavigation>()
        .BuildServiceProvider();

    public async Task<string> RenderAsync(SitePage page, Language language)
    {
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());
        return await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var parameters = ParameterView.FromDictionary(new Dictionary<string, object?> { [nameof(App.InitialLanguage)] = language, [nameof(App.Page)] = page });
            var output = await renderer.RenderComponentAsync<App>(parameters);
            return output.ToHtmlString();
        });
    }

    public ValueTask DisposeAsync() => services.DisposeAsync();

    // The components only use JavaScript and the address after they have been rendered, which a build does not do.
    private sealed class NoJavaScript : IJSRuntime
    {
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) =>
            throw new InvalidOperationException($"JavaScript ({identifier}) is not available while the page is rendered at build time.");

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args) =>
            InvokeAsync<TValue>(identifier, args);
    }

    private sealed class NoNavigation : NavigationManager
    {
        public NoNavigation() => Initialize("http://localhost/", "http://localhost/");
    }
}
