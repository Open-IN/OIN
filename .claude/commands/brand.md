# /brand — OIN Brand Guidelines

When working on any UI, landing page, component, or marketing copy in this repo, apply the following rules from `docs/OIN_Brand_Guide.md`. Do not deviate from them.

## Font
- **Plus Jakarta Sans** only — weights 400, 500, 700, 800
- Load via `next/font/google` with `display: swap`

## Colours (exact hex values — no substitutions)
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

- Borders: `rgba(34, 197, 94, 0.16)` — **no box shadows**
- All backgrounds use the grid texture pattern

## Tailwind custom tokens (defined in tailwind.config)
Use `bg-oin-bg`, `text-oin-green`, `border-oin-border`, `text-oin-muted`, etc.

## Typography scale
- Hero `<h1>`: 52–64px, weight 800, line-height 1.15
- Section `<h2>`: 36–42px, weight 800
- Subheading: 24–28px, weight 700
- Body: 16–18px, weight 400, line-height 1.7, **max-width 560px**
- Badge: 10–11px, weight 700, uppercase, letter-spacing 0.1em

## Spacing
- Section padding desktop: 120px top/bottom
- Section padding mobile: 64px top/bottom
- Container max-width: 1100px, centred
- Card padding: 32px
- Gap between cards: 24px

## Design rules (non-negotiable)
1. One strong `<h1>` or `<h2>` per section — nothing competes with it
2. Generous whitespace — never crowd elements
3. **No box shadows** — low-opacity borders only
4. Body text max-width 560px always
5. Animations: fade-up only (`translateY(20px)` → 0, opacity 0 → 1)
6. Decorative background circles at opacity 0.03–0.05 only
7. Grid texture on all dark section backgrounds
8. Left accent bar on quote blocks and callout boxes
9. Icons: **Lucide only** — consistent stroke width
10. No stock photo energy in imagery

## Components to use
- `.badge` — 10px uppercase pill, 4px radius, coloured variant per context
- `.btn-primary` — green background, dark text, weight 800, 8px radius
- `.btn-ghost` — transparent, green border, green text
- `.card` — `#1A2E1E` fill, green border at 18% opacity, 12px radius, 32px padding
- Career track pills — fully rounded (20–30px radius)

## Career track colours
Software Dev → Yellow `#FACC15` · PM → Green `#22C55E` · AI/ML → Teal `#2DD4BF` · UI/UX → Green · QA → Yellow · Ops → Purple `#A78BFA`
