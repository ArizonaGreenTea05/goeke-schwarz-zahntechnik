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

### GitHub Pages

The [Pages workflow](.github/workflows/pages.yml) publishes the website automatically:

| What | Address | Published when |
| --- | --- | --- |
| Latest release | <https://arizonagreentea05.github.io/goeke-schwarz-zahntechnik/> | a GitHub release is published (pre-releases are skipped) |
| Pull request preview | `https://arizonagreentea05.github.io/goeke-schwarz-zahntechnik/pr/<number>/` | the pull request is opened or updated; removed when it is closed |

The workflow comments the preview address on the pull request. Pull requests from forks are built, but get no preview. To publish the latest release again, run the workflow manually.

One-time setup:

1. GitHub Pages needs a public repository or a paid GitHub plan. The published website is public in both cases.
2. The first workflow run creates the `gh-pages` branch and then fails, because Pages is still off.
3. Under *Settings > Pages*, choose *Deploy from a branch*, `gh-pages`, `/ (root)`.
4. Run the failed job again.

Until the first release exists, the release address shows a "404" page.
