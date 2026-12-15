# goeke-schwarz-zahntechnik

## Website

A prototype in Blazor WebAssembly, in [`src/Website`](src/Website). It follows the [design system](docs/design-system/README.md) and the [mockup](docs/mockup/index.html), and needs no server or API. Requires the .NET 10 SDK.

The website is in German and English. Visitors switch with **DE / EN** in the menu; until then, German browsers see German and all others English.

### Texts

The texts are resource files in [`src/Website/Localization`](src/Website/Localization):

| File | Content |
| --- | --- |
| `Texts.resx` | German, the original |
| `Texts.en.resx` | English |
| `Texts.Designer.cs` | Generated from `Texts.resx`: one property per text. Do not edit |

- Add or remove a text in both `.resx` files; the build fails if their names differ.
- Visual Studio and Rider generate `Texts.Designer.cs` again when `Texts.resx` is saved. `dotnet build` does not, so after adding, renaming or removing a text elsewhere, run the generator in the IDE and commit the result.
- The loading, error and no-JavaScript messages appear without the app, so both languages of them are in [`index.html`](src/Website/wwwroot/index.html).

### Fonts

Montserrat and Playfair Display are served by the website itself ([`wwwroot/fonts`](src/Website/wwwroot/fonts), declared in [`css/fonts.css`](src/Website/wwwroot/css/fonts.css)), so a visitor's browser makes no request to Google (DSGVO). Both are variable fonts: one file per subset (Latin, Latin Extended) covers all weights. The licence (SIL Open Font License) is in [`fonts/LICENSE.txt`](src/Website/wwwroot/fonts/LICENSE.txt). To add a character set or weight, download it from Google Fonts and extend `css/fonts.css`.

### Photos

No real photos exist yet. Every place that will show one has a dummy picture with a "DUMMY" watermark ([`wwwroot/images/dummy`](src/Website/wwwroot/images/dummy)): the photo beside the history text, the three milling machines in the dialog, the digital-manufacturing banner, the six service cards and the portraits of the three managers. Team portraits are listed by name in `Images.Portraits`; everyone not listed shows their initials, so adding a name there is how a team member gets a photo.

[`src/Website/Images.cs`](src/Website/Images.cs) lists all of them. To use a real photo, put the file in `src/Website/wwwroot` (for example in `images/`) and replace its path there. Use relative paths without a leading slash, so the site keeps working in any folder. Then also give the `<img>` in the component a meaningful `alt` (the portraits need none; the name follows). The classes are described in the [components guide](docs/design-system/guides/components.md#photo-placeholder).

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
