# Logo

The brand mark is a tooth drawn as a triangulated mesh, the way a digital scan sees it, with the name in widely spaced Montserrat Light.

Name: **Goeke & Schwarz**, subline **Zahntechnik GmbH**. Files in the old "Rütten Goeke Schwarz" naming are superseded.

## Files

All files are in [`/logos`](../../../logos) and consist of filled shapes only, so they need no fonts.

| Variant | On light (`#262626`) | On dark (white) | Canvas | Use |
|---|---|---|---|---|
| Horizontal | [`gs-logo-horizontal.svg`](../../../logos/gs-logo-horizontal.svg) | [`…-white.svg`](../../../logos/gs-logo-horizontal-white.svg) | 1202 × 210 | Letterhead, email signature, wide spaces |
| Vertical | [`gs-logo-vertical.svg`](../../../logos/gs-logo-vertical.svg) | [`…-white.svg`](../../../logos/gs-logo-vertical-white.svg) | 1288 × 461 | Signs, cards, centred layouts |
| Mark | [`gs-mark.svg`](../../../logos/gs-mark.svg) | [`…-white.svg`](../../../logos/gs-mark-white.svg) | 484 × 604 | Large decorative use where the name is already present |
| Small mark | [`gs-mark-small.svg`](../../../logos/gs-mark-small.svg) | [`…-white.svg`](../../../logos/gs-mark-small-white.svg) | 510 × 630 | Small sizes: stamps, labels, avatars |

## Colour

- `#262626` on white or `--papier`.
- White on `--nacht`, `--graphit` or other dark, calm backgrounds.
- No other colours, no gradients on the logo, no placement on busy photographs.

## Clear space (proposed)

Keep a free margin of at least **half the height of the tooth mark** on all sides.

## Minimum sizes

Calculated from the thinnest parts of each file: about 0.1 mm of printed line, or a subline capital height of 6 px on screen. These are recommendations, not tested limits; confirm with the printer or sign maker.

| Variant | Print, minimum | Screen, minimum | Thinnest part per 1 m width |
|---|---|---|---|
| Horizontal | 75 mm wide | 270 px wide | 1.4 mm |
| Vertical | 85 mm wide | 260 px wide | 1.2 mm (divider) |
| Mark | 20 mm tall | 96 px tall | 0.5 mm per 10 cm height |
| Small mark | 5 mm tall | 16 px tall | 5.4 mm per 10 cm height |

Below these sizes, use the small mark, or on the website the lockup described next.

## Website lockup

In the website header and footer the logo is built from the line symbol and live text. This allows heavier lines and larger lettering at small sizes than the files above would give. Component: [Logo lockup](components.md#logo-lockup).

| Placement | Mark size | Line width | Name | Subline |
|---|---|---|---|---|
| Header | 44 × 55 px | 11.5 | 1.3 rem, spacing .24 em | .78 rem, spacing .42 em |
| Header, 54 to 68 rem wide | 38 × 48 px | 11.5 | 1.12 rem, spacing .24 em | .68 rem, spacing .42 em |
| Header, phone | 34 × 42 px | 11.5 | .86 rem, spacing .18 em | .6 rem, spacing .32 em |
| Footer (stacked) | 56 × 70 px | 9 | 1.02 rem (.95 rem phone) | .62 rem (.52 rem phone), divider 4.5 rem above |

## Line width by size

The tooth mark must look equally fine at every size, so the line width in SVG units falls as the mark grows. Aim for roughly 0.7 to 1.2 px on screen: `px = units × rendered height ÷ 604`.

| Rendered height | Units | Result |
|---|---|---|
| 42 px | 11.5 | 0.80 px |
| 55 px | 11.5 | 1.05 px |
| 70 px | 9 | 1.05 px |
| ~300 px (hero) | 2.4 | 1.2 px |

Use the line symbol ([`signet-symbol.svg`](../assets/signet-symbol.svg)) for these. The files in `/logos` have fixed line widths.

## Favicon

[`favicon.svg`](../assets/favicon.svg): the tooth outline in white on a rounded `#262626` square. It omits the inner mesh, which disappears at 16 px.

## Cutting and engraving

The logo files are prepared as single filled outlines. Give the sign maker the thinnest-part figures above and ask whether the machine can produce them at the chosen size. The files have not been tested in cutting software.

## Do not

- Redraw, stretch, rotate or outline the logo.
- Change the letter spacing or set the name in another typeface.
- Add shadows, glows or effects.
- Combine the dark and white versions, or recolour parts of the mesh.
- Use the old "Rütten Goeke Schwarz" files.
