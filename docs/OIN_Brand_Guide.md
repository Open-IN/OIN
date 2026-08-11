# Open Intelligence Network — Brand & Design Guide
> Version 1.0 · For use across all OIN digital products, marketing, and community assets

---

## 1. Identity

| Property | Value |
|---|---|
| Full name | Open Intelligence Network |
| Short name | OIN |
| Mission | Most accessible pathway into a tech career in Africa — through mentorship, real projects, and AI-powered personalised learning |
| Tone | Warm, bold, inclusive, Africa-forward |
| Design language | Apple-style — generous whitespace, clean hierarchy, text does the heavy lifting |
| Website | open-intelligence.network |
| GitHub | github.com/open-intelligence-network |

---

## 2. Typography

### Font Family
```
Plus Jakarta Sans — https://fonts.google.com/specimen/Plus+Jakarta+Sans
```

Import in HTML/CSS:
```css
@import url('https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@400;500;700;800&display=swap');

font-family: 'Plus Jakarta Sans', sans-serif;
```

### Type Scale

| Role | Size | Weight | Notes |
|---|---|---|---|
| Hero headline | 52–64px | 800 | One per page, nothing competes |
| Section headline | 36–42px | 800 | Use `Syne` or `Plus Jakarta Sans` |
| Subheading | 24–28px | 700 | Section intros |
| Body | 16–18px | 400 | Line-height 1.7, max-width 560px |
| Body emphasis | 16–18px | 700 | Inline bold, use sparingly |
| Label / badge | 11px | 700 | Uppercase, letter-spacing 0.1em |
| Caption / footer | 10–12px | 400–500 | Muted colour |

### Line Height
```css
--lh-tight:   1.15;   /* headlines */
--lh-normal:  1.6;    /* subheadings */
--lh-relaxed: 1.7;    /* body copy */
```

### Body Copy Rule
> Max-width on paragraphs: **560px**. Never let body text stretch full width — it destroys readability.

---

## 3. Colour Palette

### Base

| Token | Hex | Usage |
|---|---|---|
| `--bg-dark` | `#0B1A10` | Primary background |
| `--bg-mid` | `#0F2318` | Section backgrounds, cards |
| `--bg-light` | `#142B1C` | Alternate sections |
| `--card-bg` | `#1A2E1E` | Card fill |
| `--card-border` | `#1E3D25` | Default card border |

### Brand Colours

| Token | Hex | Usage |
|---|---|---|
| `--green` | `#22C55E` | Primary accent, CTAs, icons |
| `--yellow` | `#FACC15` | Highlight, hero text accent |
| `--teal` | `#2DD4BF` | AI/ML track, secondary accent |
| `--purple` | `#A78BFA` | Operations track, tertiary accent |

### Text

| Token | Hex | Usage |
|---|---|---|
| `--text` | `#F0FDF4` | Primary text on dark backgrounds |
| `--muted` | `#86EFAC` | Secondary text, body on dark |
| `--dim` | `#4ADE80` | Tertiary text, subtle labels |
| `--text-dark` | `#0B1A10` | Text on green buttons |

### Borders & Overlays

```css
--border-default:  rgba(34, 197, 94, 0.16);
--border-subtle:   rgba(34, 197, 94, 0.10);
--border-strong:   rgba(34, 197, 94, 0.30);
--overlay-green:   rgba(34, 197, 94, 0.08);
--overlay-yellow:  rgba(250, 204, 21, 0.08);
--overlay-teal:    rgba(45, 212, 191, 0.08);
--overlay-purple:  rgba(167, 139, 250, 0.08);
```

### Career Track Colour Map

| Track | Colour | Hex |
|---|---|---|
| Software Development | Yellow | `#FACC15` |
| Product Management | Green | `#22C55E` |
| AI / Machine Learning | Teal | `#2DD4BF` |
| UI / UX Design | Green | `#22C55E` |
| QA / Testing | Yellow | `#FACC15` |
| Operations | Purple | `#A78BFA` |
| Other Roles | Dim green | `#4ADE80` |

---

## 4. Border Radius

| Element | Radius |
|---|---|
| Badges / label tags (sharp) | `4px` |
| Cards | `10–12px` |
| Input fields | `8px` |
| Buttons — large CTA | `8px` |
| Buttons — small | `6px` |
| Career track pills (fully rounded) | `20–30px` |
| Modal / drawer | `16px` |
| Avatar circles | `50%` |

---

## 5. Spacing Scale

```css
--space-xs:  8px;
--space-sm:  12px;
--space-md:  24px;
--space-lg:  48px;
--space-xl:  80px;
--space-2xl: 120px;
```

| Context | Value |
|---|---|
| Section padding (desktop) | `120px` top and bottom |
| Section padding (mobile) | `64px` top and bottom |
| Container max-width | `1100px`, centered |
| Card padding | `32px` |
| Gap between cards | `24px` |
| Gap between inline elements | `12px` |
| Body copy max-width | `560px` |

---

## 6. Components

### Badge / Label Tag
The small uppercase label used on slides and cards.

```css
.badge {
  display: inline-block;
  font-size: 10px;
  font-weight: 700;
  letter-spacing: 0.1em;
  text-transform: uppercase;
  padding: 4px 10px;
  border-radius: 4px;
}

/* Yellow variant */
.badge-yellow {
  color: #FACC15;
  background: rgba(250, 204, 21, 0.10);
  border: 0.5px solid rgba(250, 204, 21, 0.30);
}

/* Green variant */
.badge-green {
  color: #22C55E;
  background: rgba(34, 197, 94, 0.10);
  border: 0.5px solid rgba(34, 197, 94, 0.30);
}

/* Teal variant */
.badge-teal {
  color: #2DD4BF;
  background: rgba(45, 212, 191, 0.10);
  border: 0.5px solid rgba(45, 212, 191, 0.30);
}

/* Purple variant */
.badge-purple {
  color: #A78BFA;
  background: rgba(167, 139, 250, 0.10);
  border: 0.5px solid rgba(167, 139, 250, 0.30);
}
```

---

### Career Track Pill
Fully rounded, used in lists and hero sections.

```css
.pill {
  display: inline-block;
  font-size: 11px;
  font-weight: 600;
  padding: 4px 14px;
  border-radius: 20px;
  color: #4ADE80;
  background: rgba(34, 197, 94, 0.12);
  border: 0.5px solid rgba(34, 197, 94, 0.30);
}
```

---

### CTA Button — Primary

```css
.btn-primary {
  display: inline-block;
  background: #22C55E;
  color: #0B1A10;
  font-family: 'Plus Jakarta Sans', sans-serif;
  font-weight: 800;
  font-size: 15px;
  padding: 14px 32px;
  border-radius: 8px;
  border: none;
  cursor: pointer;
  transition: opacity 0.15s ease;
}

.btn-primary:hover {
  opacity: 0.9;
}
```

---

### CTA Button — Ghost

```css
.btn-ghost {
  display: inline-block;
  background: transparent;
  color: #22C55E;
  font-family: 'Plus Jakarta Sans', sans-serif;
  font-weight: 600;
  font-size: 15px;
  padding: 13px 32px;
  border-radius: 8px;
  border: 1.5px solid #22C55E;
  cursor: pointer;
  transition: background 0.15s ease;
}

.btn-ghost:hover {
  background: rgba(34, 197, 94, 0.08);
}
```

---

### Card

```css
.card {
  background: #1A2E1E;
  border: 0.5px solid rgba(34, 197, 94, 0.18);
  border-radius: 12px;
  padding: 32px;
}

/* With left accent bar */
.card-accent {
  border-left: 4px solid #22C55E;
}
```

---

### Info / Callout Box

```css
.callout {
  background: rgba(34, 197, 94, 0.07);
  border: 0.5px solid rgba(34, 197, 94, 0.28);
  border-radius: 12px;
  padding: 24px;
}
```

---

### Divider

```css
.divider {
  width: 100%;
  height: 1px;
  background: rgba(34, 197, 94, 0.15);
  margin: 48px 0;
}

/* Short accent divider */
.divider-short {
  width: 48px;
  height: 3px;
  background: #22C55E;
  border-radius: 2px;
  margin-bottom: 16px;
}
```

---

### Background Grid Texture

```css
.grid-bg {
  background-image:
    linear-gradient(rgba(34, 197, 94, 0.025) 1px, transparent 1px),
    linear-gradient(90deg, rgba(34, 197, 94, 0.025) 1px, transparent 1px);
  background-size: 38px 38px;
}
```

---

### Left Accent Bar (used on key blocks)

```css
.accent-bar {
  position: relative;
}

.accent-bar::before {
  content: '';
  position: absolute;
  left: 0;
  top: 0;
  width: 4px;
  height: 100%;
  background: #22C55E;
  border-radius: 2px;
}
```

---

## 7. Design Rules

These are non-negotiable across all OIN digital assets.

1. **One strong headline per section.** Nothing competes with it — no equal-weight element nearby.
2. **Generous whitespace.** When in doubt, add more space. Never crowd elements.
3. **No box shadows.** Use low-opacity borders instead — `rgba(34,197,94,0.18)`.
4. **Body copy max-width 560px.** Long lines destroy readability on dark backgrounds.
5. **Animations: subtle only.** Fade-up on scroll (`translateY(20px)` → `0`, `opacity 0` → `1`). Nothing bouncy or flashy.
6. **Decorative circles** at very low opacity (`0.03–0.05`) for background depth — never distract from content.
7. **Grid texture** on all dark section backgrounds — subtle, not visible at a glance.
8. **Left accent bar** on quote blocks, callout boxes, and featured content.
9. **Icons:** Lucide icon set only — consistent stroke width, clean geometry.
10. **Images:** high contrast, minimal, no stock photo energy.

---

## 8. Career Tracks

| Track | Description | Colour |
|---|---|---|
| Software Development | Backend, frontend, APIs, infrastructure | `#FACC15` |
| Product Management | Roadmap, specs, user research, prioritisation | `#22C55E` |
| AI / Machine Learning | AI features, model integration, data pipelines | `#2DD4BF` |
| UI / UX Design | Interfaces, user flows, prototypes, Figma | `#22C55E` |
| QA / Testing | Test cases, bug tracking, quality assurance | `#FACC15` |
| Operations | Community workflows, onboarding, documentation | `#A78BFA` |
| Other Tech Roles | DevOps, data engineering, technical writing, cybersecurity | `#4ADE80` |

---

## 9. Community Info

| Property | Value |
|---|---|
| Co-founders | 25 tech professionals |
| Locations | Nigeria, UK, USA |
| Daily hub | Discord (organised by career track) |
| Code & tasks | GitHub org — `open-intelligence-network` |
| Task tracking | GitHub Projects (free) |
| Deployment | VPS + domain provisioned for members |
| Flagship project | AI EdTech platform |

---

## 10. Webinar / Launch

| Property | Value |
|---|---|
| Date | Friday, 23rd May 2026 |
| Platform | Zoom (live) + YouTube (stream) |
| Register | https://live.zoho.eu/djww-wfp-mvr |
| Calendar | https://addcal.io/e/qrengp5mhtls |

---

*Open Intelligence Network · open-intelligence.network · Version 1.0*
