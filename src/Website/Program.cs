using System.Globalization;
using GoekeSchwarz.Website;
using GoekeSchwarz.Website.Data;
using GoekeSchwarz.Website.Localization;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");

// Blazor downloads translations only for the culture it starts with. German is built in, so start
// with English: then both are there and switching needs no reload. App chooses the texts shown.
// A third language would have to be loaded as well.
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.DefaultThreadCurrentUICulture = Language.English.Culture;

// Read and check the content files now: a mistake stops the app here, not when a section is first shown.
SiteData.Validate();

await builder.Build().RunAsync();
