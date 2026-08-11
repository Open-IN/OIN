# Product & Design Resources

References and tools for contributors working on UX, brand, content, and community.

---

## Design System

Everything visual on OIN must follow the brand system. These two documents are the source of truth:

- [OIN Brand Guide](../../docs/OIN_Brand_Guide.md) — colour tokens, typography, spacing, component patterns, imagery rules
- [OIN SEO Guide](../../docs/OIN_SEO_Guide.md) — metadata, Open Graph, Core Web Vitals, E-E-A-T signals

**Quick reference — colours**:

| Token | Hex | Use |
|---|---|---|
| Background | `#0B1A10` | Page background (never deviate) |
| Surface | `#0F2318` / `#142B1C` | Cards, panels |
| Brand green | `#22C55E` | Primary actions, CTAs, highlights |
| Yellow | `#FACC15` | Secondary accent |
| Teal | `#2DD4BF` | Tertiary accent |
| Purple | `#A78BFA` | Quaternary accent |

**Typography**: Plus Jakarta Sans (Google Fonts). Import: `@import url('https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@400;500;600;700&display=swap')`.

---

## Figma

The community design file is linked in the GitHub project board (Discussions → Design). Request access in the issue thread for any design task.

**File structure**:
- `🎨 Brand` — colour styles, text styles, component library
- `📱 Screens` — current and proposed page designs
- `🗂️ Archive` — previous iterations

**Before starting any design work**:
1. Duplicate the relevant page in Figma (don't edit in place)
2. Share the Figma link in the issue before starting implementation
3. Wait for at least one comment from a maintainer or senior design contributor

---

## Content & Copy

### Tone of voice

- **Warm** — speak to a peer, not a student
- **Direct** — no corporate filler ("leverage", "synergy", "ecosystem")
- **Inclusive** — the community spans multiple countries and experience levels
- **Africa-aware, globally literate** — acknowledge local context without othering

### Copy checklist

- [ ] Active voice: "We build" not "Is built by us"
- [ ] Short sentences: aim for < 20 words per sentence
- [ ] No jargon without definition on first use
- [ ] No stock phrases: "world-class", "cutting-edge", "innovative"
- [ ] Spellcheck: en-GB for Nigerian context (colour, organisation); en-US for global-facing pages

### Useful tools

- [Hemingway Editor](https://hemingwayapp.com/) — readability and grade level checker
- [LanguageTool](https://languagetool.org/) — grammar and style for non-native English writers

---

## SEO Quick Reference

Every page in `src/web/` needs:

```tsx
export const metadata: Metadata = {
  title: "Page Title | OIN",
  description: "150–160 character description. One clear, searchable purpose.",
  openGraph: {
    title: "Page Title | OIN",
    description: "Same description or a social-optimised variant.",
    images: [{ url: "/og/page-name.png", width: 1200, height: 630 }],
  },
};
```

Full SEO requirements: [docs/OIN_SEO_Guide.md](../../docs/OIN_SEO_Guide.md)

---

## Community & Social

### Channels

- GitHub Discussions — technical questions, proposals, announcements
- (Additional channels TBD — link here once set up)

### Content calendar

A shared content calendar lives in the Design Figma file under `📅 Content`. Contributors to the social/content stream should check it before creating new posts.

### Brand assets

Logos, icons, and approved imagery are in `src/web/public/`. Do not use assets outside this folder for external publishing without maintainer approval.

---

## Accessibility

All UI contributions must meet WCAG 2.1 AA:

- Colour contrast ratio ≥ 4.5:1 for body text, ≥ 3:1 for large text
- All interactive elements are keyboard-navigable
- Images have descriptive `alt` attributes
- Forms have associated `<label>` elements

Use [axe DevTools](https://www.deque.com/axe/devtools/) (browser extension) to check before opening a PR.

---

## Useful Tools

- [Figma](https://figma.com/) — primary design tool
- [Contrast](https://usecontrast.com/) — colour contrast checker (macOS menu bar)
- [PageSpeed Insights](https://pagespeed.web.dev/) — Core Web Vitals check
- [axe DevTools](https://www.deque.com/axe/devtools/) — accessibility audit
- [Hemingway Editor](https://hemingwayapp.com/) — readability
- [Carbon](https://carbon.now.sh/) — code screenshots for social posts
