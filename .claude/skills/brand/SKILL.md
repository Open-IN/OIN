---
name: brand
description: Apply OIN brand and design system guidelines when building UI components, pages, or marketing copy. Covers colours, typography, spacing, components, and non-negotiable design rules.
---

When working on any UI in this repo, apply the following rules from `docs/OIN_Brand_Guide.md`. Do not deviate from them.

## Font
- **Plus Jakarta Sans** only — weights 400, 500, 700, 800
- Load via `next/font/google` with `display: swap`

## Colours (exact hex — no substitutions)
| Token | Hex | Use |
|---|---|---|
| Background | `#0B1A10` | Page background |
| Card | `#1A2E1E` | Card fills |
| Green | `#22C55E` | Primary CTAs, icons, accents |
| Yellow | `#FACC15` | Hero text accent, highlight |
| Teal | `#2DD4BF` | AI/ML track, secondary accent |
| Purple | `#A78BFA` | Operations track |
| Text | `#F0FDF4` | Primary text |
| Muted | `#86EFAC` | Secondary text, body copy |
| Dim | `#4ADE80` | Tertiary text, subtle labels |

Borders: `rgba(34, 197, 94, 0.16)` — **no box shadows ever**

## Tailwind tokens (defined in `src/web/tailwind.config.ts`)
`bg-oin-bg` · `text-oin-green` · `text-oin-muted` · `text-oin-yellow` · `text-oin-teal` · `text-oin-purple` · `rounded-card` · `rounded-pill` · `rounded-badge`

## Typography scale
| Role | Size | Weight | Notes |
|---|---|---|---|
| Hero `<h1>` | 52–64px | 800 | line-height 1.15, one per page |
| Section `<h2>` | 36–42px | 800 | |
| Subheading | 24–28px | 700 | |
| Body | 16–18px | 400 | line-height 1.7, max-width 560px |
| Badge | 10–11px | 700 | uppercase, letter-spacing 0.1em |

## Spacing
- Section padding desktop: `120px` top/bottom
- Section padding mobile: `64px` top/bottom
- Container max-width: `1100px`, centred
- Card padding: `32px`
- Gap between cards: `24px`
- Body copy max-width: **560px always**

## Design rules (non-negotiable)
1. One strong headline per section — nothing competes with it
2. Generous whitespace — when in doubt, add more space
3. **No box shadows** — use `rgba(34,197,94,0.18)` borders instead
4. Body text max-width 560px always
5. Animations: fade-up only — `translateY(20px)` → `0`, opacity `0` → `1`
6. Decorative background circles at opacity `0.03–0.05` only
7. Grid texture on all dark section backgrounds
8. Left accent bar on quote blocks and callout boxes
9. **Lucide icons only** — consistent stroke width
10. No stock photo energy

## Components
- **Badge** — 10px, uppercase, 4px radius, coloured variant matching context
- **btn-primary** — `#22C55E` background, `#0B1A10` text, weight 800, 8px radius
- **btn-ghost** — transparent, `#22C55E` border and text, 8px radius
- **Card** — `#1A2E1E` fill, green border at 18% opacity, 12px radius, 32px padding
- **Career track pill** — fully rounded (20–30px radius)
- **Divider short** — 48px wide, 3px tall, `#22C55E`, `mb-4`

## Career track → colour map
| Track | Colour | Hex |
|---|---|---|
| Software Development | Yellow | `#FACC15` |
| Product Management | Green | `#22C55E` |
| AI / Machine Learning | Teal | `#2DD4BF` |
| UI / UX Design | Green | `#22C55E` |
| QA / Testing | Yellow | `#FACC15` |
| Operations | Purple | `#A78BFA` |
| Other Tech Roles | Dim | `#4ADE80` |
