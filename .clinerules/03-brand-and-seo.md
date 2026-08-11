---
paths: ["src/web/**", "src/frontend/**"]
---

# OIN — Brand & SEO (applies to src/web/ and src/frontend/)

Full guides: `docs/OIN_Brand_Guide.md` · `docs/OIN_SEO_Guide.md`

## Brand

**Font:** Plus Jakarta Sans only — weights 400/500/700/800 via `next/font/google`.

**Colours:**
- `#0B1A10` background · `#1A2E1E` cards · `#22C55E` green CTA · `#FACC15` yellow accent
- `#2DD4BF` teal (AI/ML) · `#A78BFA` purple (Ops) · `#F0FDF4` text · `#86EFAC` muted
- Borders: `rgba(34,197,94,0.18)` — **no box shadows ever**

**Non-negotiable design rules:**
- One strong headline per section — nothing competes with it
- Body copy max-width 560px always
- Grid texture on dark section backgrounds
- Left accent bar on quotes and callout boxes
- Fade-up animations only (`translateY(20px)` → 0, opacity 0 → 1)
- Lucide icons only — no mixing

**Career track colours:**
Software Dev `#FACC15` · PM `#22C55E` · AI/ML `#2DD4BF` · UI/UX `#22C55E` · QA `#FACC15` · Ops `#A78BFA` · Other `#4ADE80`

## SEO (src/web/ only — oin.ng)

**Every page must have:**
- `metadata` export with `title`, `description` (150–160 chars), `alternates.canonical` (`https://oin.ng/...`), `openGraph`
- One `<h1>` per page; semantic HTML (`<section>`, `<main>`, `<header>`, `<nav>`, `<footer>`)
- `next/image` for all images with descriptive `alt`; hero images get `priority` prop

**Focus keywords:** `/` → tech career Africa · `/about` → open source community Nigeria · `/tracks` → learn to code Nigeria · `/platform` → AI learning platform Africa · `/community` → tech mentorship Nigeria · `/events` → free tech webinar Nigeria

**Structured data per page:**
- `/` + `/tracks` → `FAQPage` schema
- `/events` → `Event` schema (webinar 23 May 2026, free, Zoom)
- `/platform` → `Course` schema
- `/about` → `Person` schema per co-founder
