# Components

Live examples with markup: [style guide](../index.html#components). Styles: [`css/components.css`](../css/components.css). Behaviour: [`js/design-system.js`](../js/design-system.js).

Class names are German, matching the mockup.

The script sets up the markup present when it runs. If a framework renders the page later, call `GoekeSchwarz.init()` once after that render.

| Component | Class | Script |
|---|---|---|
| [Skip link](#skip-link) | `.sprunglink` | |
| [Section](#section) | `.abschnitt` | |
| [Header and main menu](#header-and-main-menu) | `.kopf`, `.menueleiste` | menu |
| [Language switch](#language-switch) | `.sprachwahl` | |
| [Logo lockup](#logo-lockup) | `.logo` | |
| [Button](#button) | `.knopf` | |
| [Hero](#hero) | `.start` | |
| [Signet disc](#signet-disc) | `.scheibe` | scan |
| [Panel](#panel) | `.tafel` | |
| [Photo placeholder](#photo-placeholder) | `.foto` | |
| [Fact list](#fact-list) | `.fakten` | |
| [Draft tag](#draft-tag) | `.pruefen` | |
| [Timeline](#timeline) | `.werdegang`, `.zeit` | |
| [Service grid](#service-grid) | `.raster` | |
| [Team](#team) | `.leitung`, `.alle`, `.person` | |
| [Contact block](#contact-block) | `.anschrift`, `.telefon`, `.zeiten` | |
| [Email directory](#email-directory) | `.post` | |
| [Footer](#footer) | `.fuss` | |
| [Dialog](#dialog) | `.dialog` | dialog |

There are no form fields, tables, alerts or loading states: the mockup has none. Design them from these foundations when a real need appears.

---

## Skip link

*Added by the design system; the mockup does not have it.* Lets keyboard users jump past the header. Hidden until focused. Place it first in `<body>`.

```html
<a class="knopf voll sprunglink" href="#inhalt">Zum Inhalt springen</a>
…
<main id="inhalt">
```

## Section

Vertical rhythm and surface colour.

| Variant | Class | Surface |
|---|---|---|
| Default | `.abschnitt` | `--nacht` (page) |
| Raised | `.abschnitt .abschnitt--graphit` | `--graphit` |
| Light | `.abschnitt .abschnitt--papier` | `--papier`, dark text, dark focus ring |

Always wrap content in `.breite`.

## Header and main menu

Sticky bar with logo left and menu right. The last item, **Kontakt**, is an outline button.

| State | Appearance |
|---|---|
| Link default | `--leise` |
| Link hover | White |
| Narrow, closed | Menu hidden, **Menü** button shown |
| Narrow, open (`.menueleiste.offen`) | Full-width panel below the header |

**Behaviour:** the button toggles the panel and updates `aria-expanded`. Choosing a link or pressing Escape closes it; Escape also returns focus to the button.

**Accessibility:** give the `nav` an `aria-label`, and point the button's `aria-controls` at the list. Without JavaScript the narrow-screen menu cannot be opened; keep a contact link elsewhere on the page.

- Do keep five links or fewer; the [language switch](#language-switch) follows them.
- Do not add dropdowns; the page is a single level.

## Language switch

*Added by the design system; the mockup does not have it.* Changes the language of the page. It is the last item of the main menu, so on narrow screens it sits in the panel.

```html
<li>
  <div class="sprachwahl" role="group" aria-label="Sprache">
    <button type="button" lang="de" aria-label="Deutsch" aria-pressed="true">DE</button>
    <button type="button" lang="en" aria-label="English" aria-pressed="false">EN</button>
  </div>
</li>
```

| State | Appearance |
|---|---|
| Default | `--leise` |
| Hover | White |
| Current (`aria-pressed="true"`) | White, underlined |

**Behaviour:** the design system only styles it; the page changes its texts and `lang`. Choosing a language keeps the narrow menu open.

**Accessibility:** name each button in its own language, with matching `lang`. Translate the group's `aria-label`. The underline marks the current language, so colour is not the only sign.

- Do label with language codes, not flags.

## Logo lockup

The mark plus live text, linking to the top of the page. Sizes and rules: [logo.md](logo.md#website-lockup).

| Variant | Where | Layout |
|---|---|---|
| Header | inside `.kopf` | Mark left, two lines right |
| Footer | inside `.fuss` | Stacked, divider between name and subline |

Requires the `#signet` symbol once in the page. The mark is `aria-hidden`; the text names the link.

## Button

Pill shaped. Works on `<a>` for navigation and `<button>` for actions.

| Variant | Class | Use |
|---|---|---|
| Outline | `.knopf` | Secondary action |
| Filled | `.knopf .voll` | The one primary action in a view |

| State | Outline | Filled |
|---|---|---|
| Default | Transparent, white 55 % border | White, dark text |
| Hover | White fill, dark text | `--papier` fill |
| Focus | 2 px ring, 4 px offset (`--fokus`) | Same |

Group buttons with `.knoepfe`, filled first.

- Do label with what happens: "Kontakt aufnehmen".
- Do not place two filled buttons side by side.
- The outline variant is designed for dark surfaces. A light-surface variant does not exist yet.
- No disabled or loading state exists; no current action needs one.

## Hero

First screen: headline in two lines, lead, two buttons, claim, and the signet disc.

| Part | Element |
|---|---|
| Headline | `h1` with one `span` per sentence |
| Lead | `.unter` |
| Actions | `.knoepfe` |
| Claim | `.leitsatz` |
| Visual | `.scheibe` |

One hero and one `h1` per page. Below 54 rem the disc moves under the text.

## Signet disc

The signature element: a lit disc containing the tooth mark, which draws itself once like a scan.

```html
<div class="scheibe">
  <svg data-signet-scan viewBox="0 0 484 604" aria-hidden="true"><use href="#signet"/></svg>
</div>
```

- Without JavaScript the complete mark shows through `<use>`.
- Reduced motion shows the complete mark immediately.
- Replay: `GoekeSchwarz.signetScan(element)`.
- Use once per page. It is decoration, so it is hidden from screen readers.

## Panel

A framed three-part block: text and button, photo, facts. Used once, to introduce the company. At medium width the facts move to a full-width row; on phones everything stacks.

## Photo placeholder

Dashed box with a description of the missing photo. **Replace every one before launch** with an `img` that has the same aspect ratio, `object-fit: cover` and a meaningful `alt`.

## Fact list

Icon in a ring, short title, one sentence. Use two items beside a photo. Only state facts the company has confirmed. Titles are `h3`; icons are `aria-hidden`.

## Draft tag

"bitte prüfen" marks unconfirmed content in drafts. **Remove all of them, and confirm the content, before launch.**

## Timeline

An ordered list of dated steps, horizontal on wide screens and vertical from 68 rem down. The last step is the present: label it **Heute** with `<strong>`; its dot is filled.

- Use `<time datetime="YYYY">` for years.
- The wide layout is built for six entries. Change `repeat(6, 1fr)` if the number changes.
- Use only for true sequences.

## Service grid

Numbered service categories, each with a title and a short list. Numbers (01–06) follow the company's own catalogue and identify categories; they do not rank them.

Titles reserve two lines (`min-height: 2.4em`) so lists align; this is released on phones. Keep items to one or two lines.

## Team

Two tiers on the light surface.

| Tier | Class | Content |
|---|---|---|
| Leadership | `.leitung` | Portrait, name, role (`.rolle`), short biography (`.vita`) |
| Everyone | `.alle` | Portrait, name, optional role |

Initials stand in until photos exist (`.bild`, `aria-hidden`). Replace with `<img class="bild" alt="">`: the name already follows, so the portrait needs no description. Add `object-fit: cover` for images.

Do not invent roles or biographies. Leave the line out.

## Contact block

Address (`.anschrift` on `<address>`), map link, large phone link (`.telefon`), fax (`.fax`), opening hours (`.zeiten`, a description list with one `div` per row).

- Phone links use the international form: `href="tel:+492181659320"`.
- The map is a plain link. Do not embed a third-party map without consent handling.

## Email directory

A card that sorts addresses by purpose. Each row: label (`dt`) and one or more `mailto:` links (`dd`). Long addresses wrap.

## Footer

Stacked logo and legal links. In the mockup **Impressum** and **Datenschutz** are buttons opening placeholder dialogs. Legal pages must be reachable from every page; for the live site, prefer real pages with their own addresses and use links.

## Dialog

Native `<dialog>` opened with `showModal()`: focus moves inside, Escape closes it, and focus returns to the trigger.

```html
<button type="button" data-dialog="hinweis">Öffnen</button>
<dialog class="dialog" id="hinweis" aria-labelledby="hinweis-titel">
  <h2 id="hinweis-titel">Titel</h2>
  <p>Text</p>
  <form method="dialog"><button class="knopf voll">Schließen</button></form>
</dialog>
```

Use for short notices only.
