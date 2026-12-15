# Patterns

How the components combine into the website.

## Page anatomy

A single page. The menu links to sections on it.

| Order | Section | `id` | Surface | Components |
|---|---|---|---|---|
| 1 | Header | | `nacht`, translucent | Logo lockup, main menu, language switch |
| 2 | Start | `start` | Hero gradient | Hero, signet disc |
| 3 | Geschichte | `geschichte` | `nacht` | Panel, photo placeholder, fact list, timeline, gallery dialog |
| 4 | Leistungen | `leistungen` | `graphit` | Services (introduction, focus, cards), one dialog per card |
| 5 | Team | `team` | `papier` | Team |
| 6 | Kontakt | `kontakt` | `nacht` | Contact block, email directory |
| 7 | Footer | | `nacht`, hairline | Footer, dialogs |

## Page skeleton

```html
<!doctype html>
<html lang="de">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <title>Goeke &amp; Schwarz Zahntechnik</title>
  <link rel="icon" href="assets/favicon.svg">
  <!-- fonts: self-host for the live site -->
  <link rel="stylesheet" href="css/design-system.css">
  <script src="js/design-system.js" defer></script>
</head>
<body>
  <!-- contents of assets/signet-symbol.svg -->
  <a class="knopf voll sprunglink" href="#inhalt">Zum Inhalt springen</a>
  <header class="kopf"><div class="breite">…</div></header>
  <main id="inhalt">
    <section class="start" id="start"><div class="breite">…</div></section>
    <section class="abschnitt" id="geschichte"><div class="breite">…</div></section>
    <section class="abschnitt abschnitt--graphit leistungen" id="leistungen"><div class="breite">…</div></section>
    <section class="abschnitt abschnitt--papier team" id="team"><div class="breite">…</div></section>
    <section class="abschnitt kontakt" id="kontakt"><div class="breite">…</div></section>
  </main>
  <footer class="fuss"><div class="breite">…</div></footer>
</body>
</html>
```

The symbol must be inline: browsers do not load `<use href="file.svg#id">` from a page opened as a local file.

## Responsive behaviour

| Part | Wide | ≤ 68 rem | ≤ 54 rem | ≤ 40 rem |
|---|---|---|---|---|
| Menu and language switch | Inline | Tighter spacing | Button and panel | |
| Logo | Full | Smaller | | Compact |
| Hero | Text beside disc | | Stacked, disc below | |
| Panel | 3 columns | 2, facts below | | 1 |
| Timeline | Horizontal, 4 a row | Vertical | | |
| Services | 3 columns | 2 | | 1 |
| Leadership | 3 | | | 1 |
| Team | 6 | 4 | | 2 |
| Contact | 2 columns | | 1 | |

## Languages

One page in German and English. Each language has its own address (German at the root, English in `en/`), so search engines can list both; the language switch links to the other one. The section ids are the same in both.

| Visit to the German home page | Language |
|---|---|
| After the visitor has chosen one | That one |
| Otherwise, browser set to German | German |
| Otherwise | English |

Only the home page chooses for the visitor. The English address always shows English, so a link to it is not overruled. The page's `lang` always matches the language shown.

## Navigation

- Menu labels match section headlines or are shorter versions of them.
- Anchored sections stop below the sticky header (`scroll-padding-top`).
- The hero offers contact first, services second.

## Content not yet available

| Gap | Show | Before launch |
|---|---|---|
| Photo of work | Photo placeholder with description | Real image |
| Portrait | Initials | Real image, or keep initials for everyone |
| Unconfirmed fact | Draft tag | Confirm, then remove the tag |
| Legal text | Dialog marked "Platzhalter" | Complete Impressum and Datenschutzerklärung |

## Privacy by default

The design uses no cookies, tracking, embedded maps, videos or contact form. The only thing stored in the browser is the language (`localStorage`), once the visitor has chosen it; mention it in the Datenschutzerklärung. Adding any of these changes the legal requirements and may require a consent step. The one third-party request today is Google Fonts, which should be replaced by self-hosted files.

## Adding a section

1. Choose a surface that differs from both neighbours.
2. Start with `.abschnitt`, then `.breite`, then one `h2`.
3. Reuse existing components; separate items with hairlines before inventing cards.
4. Write every text in German and English.
5. Check the four widths in the table above, keyboard use and reduced motion.

## Moving from the old website

If the new site replaces `ruetten-dentaltechnik.de`, redirect the old addresses:

| Old page | New target |
|---|---|
| `index.html` | `/` |
| `zahnarztinfos.html`, `patienteninfos.html` | `/#leistungen` |
| `dentallabor.html` | `/#geschichte` |
| `team.html` | `/#team` |
| `kontakt.php` | `/#kontakt` |
| `impressum.html`, `datenschutz.html` | The new legal pages |
