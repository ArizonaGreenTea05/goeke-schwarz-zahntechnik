# Foundations

Values live in [`tokens/tokens.css`](../tokens/tokens.css). [`tokens/tokens.json`](../tokens/tokens.json) holds the same values for tools. If you change one, change both.

## Colour

The palette is monochrome. There is no accent colour and no status colour: emphasis comes from white, size and space.

### Surfaces

| Token | Value | Use |
|---|---|---|
| `--nacht` | `#0e0e0f` | Page background, history, contact, footer |
| `--graphit` | `#19191b` | Raised dark surface: services section, panel, email card, dialog |
| `--papier` | `#e8e8e6` | Light surface: team section |
| `--weiss` | `#ffffff` | Headlines and primary actions on dark |
| `--marke` | `#262626` | Logo ink, text and headlines on light |

Section order alternates surfaces so neighbouring sections stay distinct: `nacht`, `graphit`, `papier`, `nacht`. Use `papier` at most once per page.

### Text and lines

| Token | Value | Use |
|---|---|---|
| `--text` | `#e9e9e7` | Body text on dark |
| `--text-liste` | `#cfcfcd` | Service lists |
| `--leise` | `#a9a9a7` | Secondary text on dark |
| `--leise-hell` | `#55565a` | Secondary text on light |
| `--text-vita` | `#4d4e52` | Biography text on light |
| `--text-initialen` | `#3d3e41` | Portrait initials |
| `--linie` | white, 13 % | Hairlines on dark |
| `--linie-hell` | `#c4c4c2` | Hairlines on light |
| `--rand-knopf` | white, 55 % | Outline button |
| `--rand-menue` | white, 45 % | Mobile menu button |
| `--rand-platzhalter` | white, 28 % | Dashed placeholder |
| `--kopf-flaeche` | `#0e0e0f`, 92 % | Header |
| `--abdunkelung` | black, 70 % | Dialog backdrop |

Contrast figures are in [accessibility.md](accessibility.md#contrast).

### Gradients

Four gradients exist, each tied to one place: `--verlauf-start` (hero), `--verlauf-scheibe` (signet disc), `--verlauf-foto` (photo placeholder), `--verlauf-portrait` (portrait placeholder). Do not use gradients as decoration elsewhere.

### Print

No CMYK or spot colour values have been defined. Agree them with the printer before the first print job.

## Typography

| Family | Token | Weights | Use |
|---|---|---|---|
| Playfair Display | `--serif` | 400, 500 | Headlines, timeline years, claim, phone number, initials, service numbers |
| Montserrat | `--sans` | 300, 400, 500 | Body, interface, logo lettering |

### Scale

| Token | Size | Weight / line height | Use |
|---|---|---|---|
| `--schrift-anzeige` | 2.2–3.9 rem, fluid | 500 / 1.15 | Hero headline (one per page) |
| `--schrift-h2` | 2–3 rem, fluid | 500 / 1.18 | Section headline |
| `--schrift-h2-tafel` | 1.8–2.4 rem, fluid | 500 / 1.18 | Panel headline |
| `--schrift-telefon` | 1.8–2.4 rem, fluid | 500 / 1.2 | Phone number |
| `--schrift-jahr` | 1.6 rem | 500 | Timeline year, dialog title |
| `--schrift-titel-gross` | 1.5 rem | 500 | Sub-section title, leadership name |
| `--schrift-titel` | 1.25 rem | 500 | Default `h3` |
| `--schrift-gross` | 1.125 rem | 300 / 1.7 | Hero lead |
| `--schrift-titel-klein` | 1.1 rem | 500 | Fact title |
| `--schrift-betont` | 1.05 rem | 400 | Email addresses, open mobile menu |
| `--schrift-text` | 1 rem | 400 / 1.7 | Body |
| `--schrift-text-klein` | .95 rem | 400 | Panel text, service number |
| `--schrift-liste` | .9 rem | 400 / 1.6 | Navigation, lists, hours, team names |
| `--schrift-bedien` | .875 rem | 400–500 | Buttons, roles, biography |
| `--schrift-hinweis` | .85 rem | 400 | Email labels, footer links |
| `--schrift-zeitleiste` | .84 rem | 400 / 1.65 | Timeline text |
| `--schrift-beschriftung` | .8 rem | 400 | Placeholder caption |
| `--schrift-mini` | .78 rem | 400 | Team member role |
| `--schrift-markierung` | .68 rem | 400 | Draft tag |

Initials use `--schrift-initialen` (1.75 rem) and `--schrift-initialen-gross` (3 rem).

The scale records the mockup exactly, so several steps are very close (.84, .85, .875 rem). Merging them is a reasonable next revision; it changes the appearance slightly, so it has not been done here.

### Rules

- Headlines are sentence case and use balanced wrapping. Do not highlight single words in colour or italics.
- Capitals are reserved for the logo. Labels and buttons are not set in capitals.
- Keep body text under about 75 characters per line. Components limit this with `max-width` (hero lead 33 rem, biography 19 rem).
- Opening hours use tabular figures.
- German compounds are long: lists use `hyphens: auto`, which needs the matching `lang` on the page.

### Font loading

The mockup and style guide load both fonts from Google Fonts, which sends each visitor's IP address to Google. The website does not: it serves the files itself (`src/Website/wwwroot/fonts`, declared in `css/fonts.css`). Any page that goes live must do the same (data protection, DSGVO). Both families are available under the SIL Open Font License.

```html
<link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Montserrat:wght@300;400;500&family=Playfair+Display:wght@400;500&display=swap">
```

## Spacing

A scale in quarter-rem steps: `--abstand-1` (.25 rem) to `--abstand-10` (2.5 rem), then `--abstand-12` (3 rem), `--abstand-14` (3.5 rem) and `--abstand-16` (4 rem). The number is the multiple of .25 rem.

Use the scale for layout. A few component-internal values stay literal because they tune one shape (button padding `.65rem 1.6rem`, list gaps `.45rem`, logo gaps).

Fluid spacing:

| Token | Value | Use |
|---|---|---|
| `--rand` | `clamp(1.25rem, 5vw, 3rem)` | Side gutter |
| `--abschnitt` | `clamp(4.5rem, 9vw, 8rem)` | Top and bottom of each section |

## Layout

- Content width: `.breite`, at most `--breite-max` (74 rem), with `--rand` on both sides.
- Header height: `--kopf-hoehe` (5.25 rem). `scroll-padding-top: 6rem` keeps anchored headlines clear of it.

| Area | Columns, wide screens |
|---|---|
| Hero | 1.2 : 0.8 |
| Panel | 1.25 : 1 : 1 |
| Timeline | 4 equal, wrapping |
| Services | 3 equal cards; focus 1.1 : 1.3 : 0.8 |
| Leadership / team | 3 / 6 equal |
| Contact | 1 : 1.25 |

### Breakpoints

CSS custom properties cannot be used in media queries, so these are fixed constants.

| Query | Name | What changes |
|---|---|---|
| `max-width: 68rem` (1088 px) | Medium | Panel 2 columns, timeline vertical, service cards 2, focus photo hidden, team 4, tighter menu and smaller header logo |
| `max-width: 54rem` (864 px) | Narrow | Menu button, hero and contact 1 column, smaller centred disc |
| `max-width: 40rem` (640 px) | Phone | Panel, facts, service cards and focus, leadership 1 column; team 2; compact logo; wider photo ratio |

## Shape and depth

| Token | Value | Use |
|---|---|---|
| `--radius-klein` | .25 rem | Photo placeholder, draft tag |
| `--radius` | .5 rem | Panel, email card, dialog |
| `--radius-pille` | 99 px | Buttons |
| `--radius-kreis` | 50 % | Disc, portraits, icon rings, timeline dots |
| `--strich` | 1 px | All hairlines and borders |
| `--schatten-scheibe` | ring and soft drop | Signet disc only |

Depth comes from surface colour and hairlines. Do not add card shadows.

## Motion

| Token | Value | Use |
|---|---|---|
| `--dauer-kurz` | .15 s | Hover colour changes |
| `--dauer-linie` | .7 s, ease-out | Drawing one edge of the signet |
| `--dauer-punkt` | .5 s, ease-out | Fading in one vertex |

The **scan** is the only animation that runs on its own: the hero tooth mark draws from top to bottom over 1.6 s of staggered starts, vertices following .45 s behind their position. Everything else moves only in response to the visitor. Do not add scroll-in effects.

With `prefers-reduced-motion: reduce`, the mark appears complete and scrolling jumps without animation.

## Iconography

- Line icons on a 24 × 24 grid, stroke `--icon-strich` (1.4), round caps and joins, no fills.
- Shown inside a 3 rem circle with a hairline, 24 px drawing area.
- Existing: [`icon-fraeseinheit.svg`](../assets/icon-fraeseinheit.svg) (milling), [`icon-3d-druck.svg`](../assets/icon-3d-druck.svg) (3D printing), [`icon-cad-cam.svg`](../assets/icon-cad-cam.svg) (design on a screen), [`icon-team.svg`](../assets/icon-team.svg) (people).
- Icons accompany a text title and are hidden from screen readers.

## Imagery

No photographs exist yet; the mockup uses labelled placeholders. The following direction is **proposed**, taken from the dark, monochrome design reference:

- Black and white, calm light, dark or neutral background.
- Real work and real people from the laboratory.
- Portraits: square crop, face centred, shown as a circle.
- Work photos: 4:5 on wide screens, 4:3 on phones. Keep the subject centred so both crops work.
- Obtain written consent from anyone pictured and check the licence of every image.
