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
| [Services](#services) | `.einstieg`, `.fokus`, `.karten`, `.liste` | dialog |
| [Team](#team) | `.leitung`, `.alle`, `.person` | |
| [Contact block](#contact-block) | `.anschrift`, `.telefon`, `.zeiten` | |
| [Email directory](#email-directory) | `.post` | |
| [Footer](#footer) | `.fuss` | |
| [Legal text](#legal-text) | `.rechtstext`, `.rechtstext-hinweis`, `.rechtstext-kasten` | |
| [Dialog](#dialog) | `.dialog`, `.dialog--galerie` | dialog |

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

*Added by the design system; the mockup does not have it.* Changes the language of the page. It is the last item of the main menu, so on narrow screens it sits in the panel. Items are links when each language has its own address, buttons when the page changes its texts in place.

```html
<li>
  <div class="sprachwahl" role="group" aria-label="Sprache">
    <a href="./" lang="de" hreflang="de" aria-label="Deutsch" aria-current="true">DE</a>
    <a href="en/" lang="en" hreflang="en" aria-label="English">EN</a>
  </div>
</li>
```

With buttons instead: `<button type="button" lang="de" aria-label="Deutsch" aria-pressed="true">DE</button>`.

| State | Appearance |
|---|---|
| Default | `--leise` |
| Hover | White |
| Current (`aria-current="true"`, or `aria-pressed="true"` on a button) | White, underlined |

**Behaviour:** the design system only styles it. Links go to the page in that language; buttons need the page to change its texts and `lang`, and keep the narrow menu open.

**Accessibility:** name each link or button in its own language, with matching `lang`. Translate the group's `aria-label`. The underline marks the current language, so colour is not the only sign.

- Do label with language codes, not flags.

## Logo lockup

The mark plus live text, linking to the top of the page. Sizes and rules: [logo.md](logo.md#website-lockup).

| Variant | Where | Layout |
|---|---|---|
| Header | inside `.kopf` | Mark left, two lines right; larger than the footer lockup, in three steps (wide, 54 to 68 rem, phone) |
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

A photo is an `<img class="abbild">`: 4 : 5, 4 : 3 on phones, `object-fit: cover`, rounded like the placeholder. In the gallery dialog it is 4 : 3.

The service photo areas (`.fokus-foto`, `.karte-foto`) hold an `<img>` that fills the area (`object-fit: cover`); the area fades towards the text and shows a gradient while the image is missing. Give a real photo a meaningful `alt`, and remove `aria-hidden` from the area.

The website uses watermarked dummy pictures in every one of these places until the photos exist (see the README).

## Fact list

Icon in a ring, short title, one sentence. Use two items beside a photo. Only state facts the company has confirmed. Titles are `h3`; icons are `aria-hidden`.

A fact can lead on, to photos or to another section. Add a link or button with the class `.mehr` after the sentence: its `::after` stretches over the whole fact, so the icon and text are clickable too, and the ring fills on hover. Use a link (`<a href="#team">`) to scroll, a button (`<button data-dialog="…">`) to open a [dialog](#dialog). Say where it leads: "Fotos der Fräsanlagen ansehen".

## Draft tag

"bitte prüfen" marks unconfirmed content in drafts. **Remove all of them, and confirm the content, before launch.**

## Timeline

An ordered list of dated steps, horizontal on wide screens and vertical from 68 rem down. Each step has the year, a short title (`h4`) and a sentence or two. The last step is the present: label it **Heute** with `<strong>`; its dot is filled.

- Use `<time datetime="YYYY">` for years.
- The wide layout has four steps a row; further steps wrap into the next row, each with its own line. Change `repeat(4, 1fr)` to change the width of the steps.
- Use only for true sequences.

## Services

Three parts on the `graphit` surface:

| Part | Class | Content |
|---|---|---|
| Introduction | `.einstieg` | Keyword (`.stichwort`), `h2`, and a lead sentence beside it, set off by a hairline |
| Focus | `.fokus` | One highlighted topic: keyword, `h3`, a sentence, up to three icon points (`.fokus-punkte`), and a photo area (`.fokus-foto`) that is hidden below 68 rem |
| Cards | `.karten` > `.karte` | Number, title, arrow, photo area (`.karte-foto`) |

`.stichwort` is a small label with a line after it. It is not set in capitals (see [foundations](foundations.md#typography)).

A card is a summary: its title is a `<button data-dialog="…">` inside the `h3`, and the button's `::after` stretches over the card, so all of it is clickable. The details open in a [dialog](#dialog) with a dash list (`.liste`), one `dialog` per card. Numbers (01–06) follow the company's own catalogue and identify categories; they do not rank them.

An icon point that opens something is a `<button class="punkt">` with a hint line below the title; a plain one is a `<div class="punkt">`.

Cards have three columns, two from 68 rem down, one on phones. Keep titles to three lines.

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

Stacked logo and legal links. In the mockup **Impressum** and **Datenschutz** are buttons opening placeholder dialogs. Legal pages must be reachable from every page; for the live site, prefer real pages with their own addresses and use links. The website does that: the links are `<a>` elements, and the link to the page being shown has `aria-current="page"`. Buttons and links look the same.

## Legal text

Long text such as the Impressum or the privacy policy, on a page of its own: `<section class="abschnitt rechtstext">` with a `.breite` (narrowed to a readable line length), one `h1` and an `h2` per part. Lists use `.liste`. `.rechtstext-hinweis` is a quiet note under the title (such as "the German version is authoritative"); `.rechtstext-kasten` frames a passage that must stand out, such as the right to object (Art. 21 (4) GDPR). Facts still to be confirmed carry the [draft tag](#draft-tag). `.dialog.rechtstext` widens a dialog for the same text.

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

Use for short notices and lists. `.dialog--galerie` widens the dialog for a row of photos (`.galerie`, three columns, one on phones); fill it with [photo placeholders](#photo-placeholder) until the photos exist.

The same dialog can be opened from several places: every `data-dialog` with its `id` works. Keep the dialog in one place only.
