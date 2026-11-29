# goeke-schwarz-zahntechnik

## Website

A prototype in Blazor WebAssembly, in [`src/Website`](src/Website). It follows the [design system](docs/design-system/README.md) and the [mockup](docs/mockup/index.html), and needs no server or API. Requires the .NET 10 SDK.

Run locally:

```
dotnet run --project src/Website
```

Publish as a static site:

```
dotnet publish src/Website -c Release -o publish
```

Upload the content of `publish/wwwroot` to any static host. All URLs are relative, so it works at a domain root or in any subfolder without changes.
