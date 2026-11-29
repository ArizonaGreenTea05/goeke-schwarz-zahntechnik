# Goeke & Schwarz design system

Version 0.3, derived from the website mockup in [`docs/mockup/index.html`](../mockup/index.html).

**Start here:** open [`index.html`](index.html) in a browser for the visual style guide.

## Principles

1. **Quiet and monochrome.** Black, graphite, light grey and white. No accent colour.
2. **Tradition and technology.** A serif headline voice beside a mesh-drawn tooth and spaced sans lettering.
3. **Few, precise texts.** Content is short and factual.
4. **One signature moment.** The tooth mark draws itself in the hero. The rest stays still.
5. **Lines before shadows.** Structure comes from surfaces and hairlines.

## Contents

| Path | What |
|---|---|
| [`index.html`](index.html) | Visual style guide with live components and markup |
| [`guides/foundations.md`](guides/foundations.md) | Colour, type, spacing, layout, shape, motion, icons, imagery |
| [`guides/logo.md`](guides/logo.md) | Logo files, sizes, clear space, line widths |
| [`guides/components.md`](guides/components.md) | Each component: use, states, behaviour, accessibility |
| [`guides/patterns.md`](guides/patterns.md) | Page structure, responsive behaviour, redirects |
| [`guides/content.md`](guides/content.md) | German and English voice, names, labels, formats |
| [`guides/accessibility.md`](guides/accessibility.md) | Contrast, focus, keyboard, known limits |
| [`tokens/tokens.css`](tokens/tokens.css) | Design tokens (source of truth) |
| [`tokens/tokens.json`](tokens/tokens.json) | The same values as nested `value` / `comment` JSON |
| [`css/`](css) | `design-system.css` loads tokens, base and components |
| [`js/design-system.js`](js/design-system.js) | Signet scan, narrow-screen menu, dialogs |
| [`assets/`](assets) | Tooth mark symbol, favicon, icons |
| [`/logos`](../../logos) | Logo files (kept at repository level, not duplicated here) |

## Use

```html
<link rel="stylesheet" href="css/design-system.css">
<script src="js/design-system.js" defer></script>
```

Load the fonts, and paste [`assets/signet-symbol.svg`](assets/signet-symbol.svg) at the start of `<body>`. A full page skeleton is in [patterns](guides/patterns.md#page-skeleton).

The website in [`src/Website`](../../src/Website) takes `tokens/`, `css/`, `js/`, the favicon and the signet symbol from this folder on every build, so change them here and rebuild.

## Relationship to the mockup

The mockup is self-contained and does not load these files. The system reproduces its appearance with these differences:

| Change | Reason |
|---|---|
| Components use classes (`.kopf`, `.menueleiste`, `.abschnitt`, `.fuss`, `.anschrift`, `.dialog`) instead of bare elements | Reusable without styling every `header`, `nav` or `dialog` |
| Light surface is `.abschnitt--papier`, raised surface `.abschnitt--graphit` | Surfaces reusable beyond team and services |
| Repeated values became tokens | One place to change them |
| Dialog buttons use Montserrat and a pointer cursor | The mockup shows the browser's default font there |
| Added a skip link | Keyboard access |
| Added a language switch | The website is also in English |
| Escape returns focus to the menu button | Keyboard access |

Clear space, minimum logo sizes and photo direction are **proposals**: the mockup does not define them.

## Changing the system

1. Change a token in `tokens.css`, and the same value in `tokens.json`.
2. Change a component in `components.css`; keep its responsive rules next to it.
3. Update the matching guide and check the style guide at wide, 864 px and phone widths.
4. Note the change below. Renaming or removing a token or class is a breaking change.

## Before the website goes live

- Self-host the fonts.
- Resolve the [open content items](guides/content.md#open-items-from-the-mockup) and remove draft tags and placeholders.
- Complete the [accessibility checklist](guides/accessibility.md#checklist-before-launch).

## Changelog

| Version | Date | Change |
|---|---|---|
| 0.3 | 2026-11-29 | Added the language switch (`.sprachwahl`) and the English content rules; tighter menu spacing up to 68 rem to make room |
| 0.2 | 2026-11-29 | Added `GoekeSchwarz.init()` for markup rendered after the script ran |
| 0.1 | 2026-11-29 | First version, derived from the mockup |
