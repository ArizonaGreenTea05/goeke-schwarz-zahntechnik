# goeke-schwarz-zahntechnik

The website of Goeke & Schwarz Zahntechnik GmbH, a dental laboratory in Grevenbroich, together with its design system and logo files.

| Folder | Content |
| --- | --- |
| [`src/Website`](src/Website) | The website: Blazor components, texts, content files and static files (see *Website* below) |
| [`src/Website.Tests`](src/Website.Tests) | Checks of the content files, run before every publish |
| [`tools/SiteBuilder`](tools/SiteBuilder) | Builds the published site: static HTML for every page and language |
| [`tools/lighthouse`](tools/lighthouse) | Performance budget check (Lighthouse) |
| [`tools/generate-images`](tools/generate-images) | Draws the favicons and the link preview picture from the logos |
| [`docs/design-system`](docs/design-system/README.md) | Colours, type, components, patterns, accessibility and logo rules; the website uses its CSS and JavaScript |
| [`docs/mockup`](docs/mockup/index.html) | The original design of the home page |
| [`logos`](logos) | The logo as SVG: horizontal, vertical and the mark alone, each also in white |
| [`.github/workflows`](.github/workflows) | Publishing to GitHub Pages (releases and pull request previews) and the Lighthouse check |

Work is planned in the GitHub issues; the go-live checklist is #27.

## Website

A prototype in Blazor WebAssembly, in [`src/Website`](src/Website). It follows the [design system](docs/design-system/README.md) and the [mockup](docs/mockup/index.html), and needs no server or API. Requires the .NET 10 SDK.

The website is in German and English, each at its own address: German at the root (`/`) and English in `en/`. Visitors switch with the **DE / EN** links in the menu. A visitor who arrives at the German home page without having chosen is sent to the English page unless their browser is set to German; the English address always shows English (see *Languages* below).

### Texts

The texts are resource files in [`src/Website/Localization`](src/Website/Localization):

| File | Content |
| --- | --- |
| `Texts.resx` | German, the original |
| `Texts.en.resx` | English |
| `Texts.Designer.cs` | Generated from `Texts.resx`: one property per text. Do not edit |

- Add or remove a text in both `.resx` files; the build fails if their names differ.
- Visual Studio and Rider generate `Texts.Designer.cs` again when `Texts.resx` is saved. `dotnet build` does not, so after adding, renaming or removing a text elsewhere, run the generator in the IDE and commit the result.
- The loading and error messages of the development app appear without the app, so both languages of them are in [`index.html`](src/Website/wwwroot/index.html).

### Fonts

Montserrat and Playfair Display are served by the website itself ([`wwwroot/fonts`](src/Website/wwwroot/fonts), declared in [`css/fonts.css`](src/Website/wwwroot/css/fonts.css)), so a visitor's browser makes no request to Google (DSGVO). Both are variable fonts: one file per subset (Latin, Latin Extended) covers all weights. The licence (SIL Open Font License) is in [`fonts/LICENSE.txt`](src/Website/wwwroot/fonts/LICENSE.txt). To add a character set or weight, download it from Google Fonts and extend `css/fonts.css`.

### Content that changes

The team, the contact data and the photos are in JSON files in [`src/Website/Data`](src/Website/Data). To change them, edit the file and deploy again: no HTML, CSS, code or script has to change.

| File | Content |
| --- | --- |
| [`team.json`](src/Website/Data/team.json) | The people: `leadership` (with role, qualification and biography) and `staff`. A person with a `portrait` shows that photo, everyone else their initials. Add, remove or reorder entries freely |
| [`contact.json`](src/Website/Data/contact.json) | Company name, address, phone, fax, office hours and e-mail addresses. `faxNeedsCheck` shows the "please check" note |
| [`images.json`](src/Website/Data/images.json) | Every photo except the portraits |
| [`legal.json`](src/Website/Data/legal.json) | The facts of the Impressum and the privacy policy the company has to supply or confirm (see *Impressum and privacy policy*) |
| [`seo.json`](src/Website/Data/seo.json) | Title and description of each page in search results (see *Search results and link previews*) |

- A text that differs by language is written `{ "de": "…", "en": "…" }`. Both languages are required.
- Days of the week are English names (`"Monday"`), times are `"H:mm"`. The website writes the day names and the hours in the visitor's language.
- The files are compiled into the app. A mistake, such as a missing text, an unknown property, a misspelled name, a phone number that is not written like `02181 659320` or a photo that is not in `wwwroot`, fails `dotnet test src/Website.Tests` with a message that names the file. The build workflow runs these tests before it publishes, so a mistake cannot go live and shows as a failed check on the pull request. If a mistake is nevertheless deployed, the app stops at startup with the same message.
- Texts that belong to the page design rather than to the data (headlines, services, history) stay in the resource files (see Texts above).

### Photos

The team portraits are real ([`wwwroot/images/team`](src/Website/wwwroot/images/team)); all other photos do not exist yet. Every place that will show one has a dummy picture with a "DUMMY" watermark ([`wwwroot/images/dummy`](src/Website/wwwroot/images/dummy)): the photo beside the history text, the three milling machines in the dialog, the digital-manufacturing banner, the six service cards.

To use a real photo:

1. Export it as WebP, about 1200 px on the long side (the photo beside the history text is shown at 4 : 5, 4 : 3 on phones; the gallery at 4 : 3), and give it a descriptive file name, such as `zahntechnik-labor-grevenbroich.webp` or `fraesanlage-1.webp`: search engines read it.
2. Put it in `src/Website/wwwroot/images`.
3. Replace its entry in [`images.json`](src/Website/Data/images.json) (or the `portrait` in [`team.json`](src/Website/Data/team.json)):

   ```json
   "laboratory": {
     "path": "images/zahntechnik-labor-grevenbroich.webp",
     "alt": { "de": "Zahntechnikerin bei der Arbeit an einer Keramikkrone", "en": "Dental technician working on a ceramic crown" },
     "width": 1200,
     "height": 1500
   }
   ```

   - `path` is relative, without a leading slash, so the site keeps working in any folder.
   - `width` and `height` are the size of the file in pixels: the browser reserves the space before the photo has loaded, so nothing jumps (CLS). The tests check that they match the file (PNG, JPEG, WebP).
   - `alt` says what the photo shows, in both languages. It is required for the history photo and the milling machines. The digital-manufacturing banner and the service cards are decoration behind text and need none; one that has an `alt` is announced to screen readers.

The "photos will follow" note in the milling dialog disappears by itself once all three are real photos. The portraits need no `alt`; the name follows. The classes are described in the [components guide](docs/design-system/guides/components.md#photo-placeholder).

Check the content (also run by the build workflow):

```
dotnet test src/Website.Tests
```

Run locally:

```
dotnet run --project src/Website
```

Publish as a static site:

```
dotnet run --project tools/SiteBuilder -c Release -- publish --site-url https://example.com/
```

Upload the content of `publish` to any static host. All URLs on the pages are relative, so it works at a domain root or in any subfolder without changes. `--site-url` is the address the site will have; it is only used where search engines require absolute addresses (see below). Do not upload the output of a plain `dotnet publish`: it is the development app, with no content in its HTML.

### Impressum and privacy policy

Both are pages of their own, linked from the footer of every page and readable without JavaScript:

| Page | German | English |
| --- | --- | --- |
| Impressum (§ 5 DDG) | `/impressum/` | `/en/legal-notice/` |
| Privacy policy (Art. 13 GDPR) | `/datenschutz/` | `/en/privacy/` |

- The texts are in [`LegalNoticeText.razor`](src/Website/Components/LegalNoticeText.razor) and [`PrivacyText.razor`](src/Website/Components/PrivacyText.razor), German and English in one file each. German is binding; the English page says so. The research behind them is in issues #10 and #11.
- The facts come from `contact.json` (address, phone, e-mail) and [`legal.json`](src/Website/Data/legal.json) (managing directors, register, VAT ID, chamber, data protection officer, providers, retention, date). A value that is `null` shows **fehlt noch** on the page, a name listed in `unconfirmed` shows **bitte prüfen**. When the company has answered, enter the value and remove the name from `unconfirmed` (#44, #46).
- **A production build refuses to run while any point is open** (`--index` with a real `--site-url`; the localhost build of the Lighthouse check is not affected), and names the open points. So the site cannot be listed by search engines with an incomplete Impressum.
- Update the privacy policy whenever the site adds a form, an embed, analytics, another external service or another host, and set `privacyUpdated`.
- While developing (`dotnet run`) there is only the home page, so the footer opens the same texts in dialogs.

### Static pages instead of an app

Decision: the Blazor project stays the place where the page is built from components, but the **published site is static HTML without the .NET runtime**. A Blazor WebAssembly app alone sends only a "loading" placeholder; the texts appear after several megabytes of runtime have downloaded and started. Search engines, link previews and AI crawlers often do not wait for that, and visitors on a slow connection see nothing for seconds. Rendering the same components to HTML at build time gives the finished page at once. Everything the page does in the browser (menu, dialogs, the logo animation) is plain JavaScript in the design system, so the app would only draw what is already there; it is therefore not shipped. The alternatives were a Blazor Web App with static server rendering (needs a server) and a separate static site generator (a second implementation of the page next to the components).

[`tools/SiteBuilder`](tools/SiteBuilder) builds the site in one step:

1. Copies `src/Website/wwwroot` (CSS, fonts, images, scripts and the design system) into the output folder. The output folder is emptied first; the builder refuses to empty the repository.
2. For each page in [`SitePage`](src/Website/SitePage.cs) (home, Impressum, privacy policy) and each language, renders the real `App` component with Blazor's `HtmlRenderer` into the page template [`wwwroot/index.html`](src/Website/wwwroot/index.html) (between its `<!--prerender-->` markers), so the page is the one the components produce and cannot drift from them. The German home page becomes `index.html`, the English one `en/index.html`, the Impressum `impressum/index.html` and `en/legal-notice/index.html`, and so on.
3. Removes the parts of the template marked `<!--wasm-->`: they exist only for the development app.

The raw HTML (no JavaScript) contains all texts: headings, services, history, team and contact. Check it with *View source* or `curl`, and with *URL Inspection > View crawled page* in Search Console.

Components must therefore not need JavaScript or the browser to render: they are rendered once at build time. `App.InitialLanguage` and `App.Page` are how the build chooses the language and the page; a component that needs an address of a file in `wwwroot` (an image) writes it with `Asset(...)`, a link to a section of the home page with `HomeLink(...)` and a link to another page with `PageLink(...)`, because most pages lie in subfolders and need `../`. Keep all addresses relative, without a leading slash and without a `<base>` element, so the site works in any folder, such as the pull request previews.

`dotnet run --project src/Website` is the development app: it runs in the browser with hot reload, shows a loading placeholder until it has started, and switches the language in place instead of opening the other page.

### Languages

| Page | Address | Notes |
| --- | --- | --- |
| German | `/` | `<html lang="de">`, the `x-default` of the `hreflang` links |
| English | `/en/` | `<html lang="en">` |

- Both pages carry `<link rel="alternate" hreflang="de|en|x-default">` for each other and for themselves. Search engines require absolute addresses there, so the builder writes them from `--site-url` (without it the tags are left out).
- The language links in the menu are ordinary links. [`js/language.js`](src/Website/wwwroot/js/language.js) remembers the visitor's choice. Only the German home page ever redirects: to the English page, when the visitor chose English earlier or has not chosen and their browser is not set to German. It does not redirect search engine crawlers (it recognises them by their user agent) or a visitor who comes from another page of the site (such as the menu of the Impressum, which links to the German home page), and the English address is never redirected, so a link or search result to it is not overruled.
- A new language needs: a `Language` entry (with the folder of its page) in `Localization/Language.cs`, a `Texts.<code>.resx` and a text per language in the JSON files in `Data`. The builder renders every language in `Language.All`.

### Performance

Measured with Lighthouse (mobile: slow 4G, 4x slower CPU), the same tool PageSpeed Insights uses:

| Version | Performance | FCP | LCP | TBT | CLS | Transferred |
| --- | --- | --- | --- | --- | --- | --- |
| Before: Blazor WebAssembly app (`main`) | 46 | 2.3 s | 33.9 s | 1550 ms | 0 | 6.0 MB |
| Static pages without the runtime | 100 | 1.2 s | 1.7 s | 0 ms | 0 | 96 KB |
| Same, stylesheets inlined (now) | 99-100 | 0.9 s | 1.5-1.8 s | 0-4 ms | 0 | 91 KB |

What made the difference, in order of size:

- **No .NET runtime in the published site** (see *Static pages instead of an app*). That removes the several megabytes that decided the LCP, so trimming, AOT and Brotli for the runtime no longer matter.
- **Stylesheets in the page**: the design system's `@import` chain and two more files were four requests that blocked the first paint. The builder puts them into a `<style>` element (imports resolved, comments and line breaks removed). Add a stylesheet between the `<!--styles-->` markers in `index.html` and it is included; the CSS files themselves are not published.
- **Fonts**: self-hosted, only the two Latin files are preloaded, `font-display: swap` (see *Fonts*). No third-party request is made.
- **Images** below the fold use `loading="lazy"`. Give real photos `width` and `height` (the layout does not shift while they load, CLS stays 0) and WebP/AVIF in sizes that fit.

GitHub Pages decides the HTTP headers: it compresses text with gzip (not Brotli) and caches for 10 minutes. A custom domain behind a CDN (Cloudflare, for example) could improve both; with the current setup nothing can be set from this repository.

**Budgets** (Core Web Vitals "good"): LCP < 2.5 s, CLS < 0.1, TBT < 200 ms, and Lighthouse scores of at least 90 for performance, accessibility, best practices and SEO, on both pages. The [Lighthouse workflow](.github/workflows/lighthouse.yml) checks them on every pull request and uploads the reports. To run it locally (Chrome, Node.js and jq are needed):

```
dotnet run --project tools/SiteBuilder -c Release -- publish --index --site-url http://localhost:8080/
tools/lighthouse/check.sh publish
```

Re-measure with PageSpeed Insights on the real address after go-live and add real photos; the lab numbers above use dummy pictures.

### Search results and link previews

Every page (in every language) has its own `<title>`, meta description, canonical address and link preview tags (Open Graph and X/Twitter), written by the builder per language:

- The title and description are texts in [`Data/seo.json`](src/Website/Data/seo.json) (German and English, one pair per page). Keep the title around 50-60 and the description around 150 characters; the build refuses more than 70 and 160.
- `canonical`, `og:url`, `og:image` and `twitter:image` must be absolute addresses, so they are built from `--site-url` and left out without it (see *Languages*). Never write the domain into a file by hand.
- The preview picture is [`images/share.png`](src/Website/wwwroot/images/share.png) (1200 x 630), the PNG favicons and the Apple touch icon are in [`images/icons`](src/Website/wwwroot/images/icons), `favicon.ico` is in `wwwroot`. They are drawn from the logos by [`tools/generate-images`](tools/generate-images/generate.mjs); run it again after the logo or the design system favicon changes (the script says what it needs).
- Check a page with the [Rich Results Test](https://search.google.com/test/rich-results), Facebook's Sharing Debugger or by pasting the address into a messenger.

### Structured data

The home page contains a `LocalBusiness` block (JSON-LD, schema.org) with the company name, address, phone, e-mail, logo and the opening hours, so search engines can show them and match the page to the Google Business Profile. The builder writes it from [`Data/contact.json`](src/Website/Data/contact.json), the same file the visible contact section is rendered from, so the hours and the address cannot drift apart. Edit them there and nowhere else.

- The first e-mail address in `contact.json` is the one search engines show.
- Profiles elsewhere (Google Business Profile, Bing Places, Apple Business Connect, LinkedIn ...) go into `sameAs` in `contact.json`, as complete `https://` addresses. It is empty until those profiles exist.
- The fax number and the number of employees are left out until the owners confirm them.
- The name, address and phone number must be the same on the website and in every listing (name, address, phone: "NAP").
- Validate a deployed page with the [Rich Results Test](https://search.google.com/test/rich-results) and the [Schema Markup Validator](https://validator.schema.org/).

### robots.txt and sitemap.xml

The builder writes both into the root of the output, with the final address from `--site-url` (so they cannot name a wrong domain):

- [`robots.txt`](https://www.robotstxt.org/) allows crawling and names the sitemap. Whether a page is listed is decided by its robots meta tag (`noindex` until go-live, see *Indexing*), which a crawler can only read if it may fetch the page, so crawling is not blocked. Only `/pr/` (the previews) is disallowed.
- `sitemap.xml` lists every page in each language, and each entry names all the language versions with `xhtml:link` (`hreflang`). Without `--site-url` no sitemap is written, as its addresses must be absolute.
- Both files are copied to the root of the `gh-pages` branch with the rest of a release, so they are served at the domain root. Submit the sitemap in Search Console and Bing Webmaster Tools after go-live.

### Indexing

Every page says `noindex`, so search engines do not list development builds, pull request previews or the github.io address. A production build removes it: add `--index` to the build command. The Pages workflow does that for the release, but only once the repository variable `ALLOW_INDEXING` is `true` (*Settings > Secrets and variables > Actions > Variables*). Set it at go-live, after the legal pages (the build refuses while `legal.json` has open points), the real photos and the custom domain are done, then check the page with *URL Inspection* in Search Console. Previews keep `noindex` whatever the variable says.

### Custom domain

The site can move from the github.io address to the company's own domain (`goeke-schwarz.de` is used by the e-mail addresses). GitHub Pages serves it at the root of the domain; the pull request previews then live at `https://<domain>/pr/<number>/`. As all addresses on the pages are relative and the absolute ones are written from `SITE_URL`, nothing in the code changes.

1. Decide on one canonical host, with or without `www` (for example `https://goeke-schwarz.de/`). If an old website lives at the domain, list its addresses first: they need redirects (301) or will return 404.
2. At the domain's DNS provider, for an apex domain such as `goeke-schwarz.de`:

   | Name | Type | Value |
   | --- | --- | --- |
   | `@` | `A` | `185.199.108.153`, `185.199.109.153`, `185.199.110.153`, `185.199.111.153` |
   | `@` | `AAAA` | `2606:50c0:8000::153`, `2606:50c0:8001::153`, `2606:50c0:8002::153`, `2606:50c0:8003::153` |
   | `www` | `CNAME` | `arizonagreentea05.github.io` |

   With both set up, GitHub Pages redirects the other host to the one entered in step 4. Check [GitHub's documentation](https://docs.github.com/en/pages/configuring-a-custom-domain-for-your-github-pages-site/managing-a-custom-domain-for-your-github-pages-site) for the current addresses, and [verify the domain](https://docs.github.com/en/pages/configuring-a-custom-domain-for-your-github-pages-site/verifying-your-custom-domain-for-github-pages) in the account settings so nobody else can use it for their Pages site.
3. Set the repository variable `SITE_URL` to the address (*Settings > Secrets and variables > Actions > Variables*) and publish a release. The builder then writes a `CNAME` file with the domain into the published site. GitHub Pages reads the domain from that file in the `gh-pages` branch, and every release replaces the branch's content, so the domain must come from `SITE_URL`: a domain entered only under *Settings > Pages* would be removed by the next release (the workflow warns when that happens).
4. Under *Settings > Pages*, enter the same domain, wait until the certificate is ready and enable *Enforce HTTPS*.
5. Check a pull request preview, the canonical address, `robots.txt` and `sitemap.xml` at the new domain, and add the domain to Search Console (#21).

### GitHub Pages

The [Pages workflow](.github/workflows/pages.yml) publishes the website automatically:

| What | Address | Published when |
| --- | --- | --- |
| Latest release | <https://arizonagreentea05.github.io/goeke-schwarz-zahntechnik/> | a GitHub release is published (pre-releases are skipped) |
| Pull request preview | `https://arizonagreentea05.github.io/goeke-schwarz-zahntechnik/pr/<number>/` | the pull request is opened or updated; removed when it is closed |

The workflow tells the builder where the site will be (`--site-url`): for the release the repository variable `SITE_URL` (*Settings > Secrets and variables > Actions > Variables*, for example `https://goeke-schwarz.de/`, see *Custom domain*) or, if it is not set, the github.io address above; for a preview that address plus `pr/<number>/`.

The workflow comments the preview address on the pull request. Pull requests from forks are built, but get no preview. To publish the latest release again, run the workflow manually.

One-time setup:

1. GitHub Pages needs a public repository or a paid GitHub plan. The published website is public in both cases.
2. The first workflow run creates the `gh-pages` branch and then fails, because Pages is still off.
3. Under *Settings > Pages*, choose *Deploy from a branch*, `gh-pages`, `/ (root)`.
4. Run the failed job again.

Until the first release exists, the release address shows a "404" page.
