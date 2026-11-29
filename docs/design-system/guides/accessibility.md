# Accessibility

Target: **WCAG 2.2, level AA**. The system has had targeted checks (contrast, focus style, layout widths), not a full audit and no screen reader test.

## Contrast

Calculated from the token values. Text needs 4.5 : 1 (3 : 1 for large text); borders that identify a control need 3 : 1.

| Foreground | Background | Ratio |
|---|---|---|
| `--weiss` | `--nacht` | 19.3 |
| `--weiss` | `--graphit` | 17.6 |
| `--text` | `--nacht` | 15.9 |
| `--text` | `--graphit` | 14.4 |
| `--text-liste` | `--graphit` | 11.3 |
| `--leise` | `--nacht` | 8.2 |
| `--leise` | `--graphit` | 7.5 |
| `--leise` | Lightest point of the hero gradient | 6.2 |
| `--leise` | Lightest point of the photo placeholder | 5.9 |
| `--leise` | Header over the light team section | 7.0 |
| `--nacht` | `--weiss` (filled button) | 19.3 |
| `--marke` | `--papier` | 12.3 |
| `--leise-hell` | `--papier` | 6.0 |
| `--text-vita` | `--papier` | 6.8 |
| `--text-initialen` | Portrait gradient | 5.7 – 7.4 |
| `--rand-knopf` (border) | Dark surfaces | 5.5 – 6.3 |
| `--rand-menue` (border) | Dark surfaces | 4.2 – 4.5 |

All pairs pass. Hairlines (about 1.4 : 1) and the dashed placeholder border (about 2.5 : 1) are decorative and must never be the only sign that something can be operated.

## Focus

A 2 px ring with 4 px offset in `--fokus`: white on dark surfaces, `--marke` inside `.abschnitt--papier`. If you add a light surface, set `--fokus` there.

Do not colour the ring with the element's text colour (`currentColor`). Around the filled button that gives a near-black ring on a near-black page (about 1.3 : 1), which is practically invisible. The mockup follows the same rule.

## Keyboard

| Control | Keys |
|---|---|
| Links and buttons | Tab, Enter; Space for buttons |
| Narrow menu | Enter or Space opens; Escape closes and returns focus |
| Dialog | Focus moves inside; Escape closes and returns focus |

Use real `a` and `button` elements. Tab order follows reading order.

## Structure

- `lang` on the page matches the language shown, `de` or `en` (needed for pronunciation and hyphenation).
- One `h1`; each section starts with an `h2`.
- Landmarks: `header`, `nav` with `aria-label`, `main`, `footer`.
- Lists for navigation, services, team and timeline; description lists for hours and email.
- Include the skip link.

## Images and graphics

Signet, icons and initials are decorative and hidden. Real photographs need `alt` text in the language of the page, except portraits directly followed by the person's name.

## Motion

Only the signet scan starts by itself; it runs once and finishes within about 2.5 seconds. `prefers-reduced-motion` removes it and smooth scrolling.

## Known limits

| Limit | Effect | Suggested step |
|---|---|---|
| Phone logo subline is about 8 px | Hard to read for some people | Test on devices; consider a larger compact lockup |
| Footer legal buttons are under 24 px tall | Passes only because they are well spaced | Add vertical padding |
| Light weight text (300) | Thin on some screens | Keep it to the logo and hero lead |
| Narrow menu needs JavaScript | Cannot be opened without it | Show the list by default and hide it from script |
| No screen reader test yet | Unknown issues | Test with NVDA and VoiceOver before launch |

## Checklist before launch

- [ ] Tab through the page: the focus ring is visible everywhere
- [ ] 320 px width: no horizontal scrolling
- [ ] Zoom to 200 %: nothing overlaps or disappears
- [ ] Reduced motion: the mark appears complete
- [ ] All photos have suitable `alt` text in both languages
- [ ] Screen reader pass in German and English
- [ ] No draft tags or placeholders remain
