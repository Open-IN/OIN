# /seo — OIN SEO Guidelines

When creating or editing any page on the OIN website (`src/web/`), follow these rules from `docs/OIN_SEO_Guide.md`. Run through the relevant checklist before marking the work complete.

## Domain
All canonical URLs use `https://oin.ng` (not `open-intelligence.network`).

## Metadata rules (every page)
- Every page exports a `metadata` object
- `title` uses the template `'%s | Open Intelligence Network'` (set in root layout)
- `description`: 150–160 characters, includes the focus keyword naturally
- `alternates.canonical` must be set to the full page URL
- `openGraph.images`: use the matching `/og-{page}.png` (1200×630px)

## Page metadata map
| Page | Focus keyword | Notes |
|---|---|---|
| `/` | tech career Africa | H1 must include "Africa" |
| `/about` | open source community Nigeria | Show real co-founder names + roles |
| `/tracks` | learn to code Nigeria | One section per career track |
| `/platform` | AI learning platform Africa | Describe the edtech + builder modes |
| `/community` | tech mentorship Nigeria | Discord CTA prominent |
| `/events` | free tech webinar Nigeria | Include Event Schema |
| `/blog` | tech skills Africa | Author bylines required |

## Semantic HTML (non-negotiable)
- One `<h1>` per page — the page's primary topic
- Heading hierarchy: `h1` → `h2` → `h3`, never skip
- Use `<section>`, `<article>`, `<main>`, `<header>`, `<footer>`, `<nav>` correctly
- Every `<img>` / `next/image` must have a descriptive `alt` attribute
- Links must describe their destination — never "click here"

## Images
- Always use `next/image` — never `<img>`
- Hero image: add `priority` prop
- All images: set `width`/`height` or use `fill` with a sized container

## Structured data (Schema.org)
Add as JSON-LD `<script>` in the page component:
- Root layout: `Organization` schema
- `/events`: `Event` schema (webinar May 23rd 2026, free, Zoom)
- `/platform`: `Course` schema
- `/about`: `Person` schema per co-founder
- `/` and `/tracks`: `FAQPage` schema (4 questions)

## Sitemap (`src/web/app/sitemap.ts`)
Update `lastModified` when a page changes. Priority order: `/` → `/platform` / `/community` → `/about` / `/tracks` → `/events` / `/blog`.

## Core Web Vitals checklist (run before each deploy)
- [ ] Hero image uses `priority` prop
- [ ] Fonts loaded via `next/font/google` with `display: swap`
- [ ] No render-blocking scripts in `<head>`
- [ ] All images have explicit dimensions
- [ ] Heavy components use `dynamic()` with loading skeleton
- [ ] No `useEffect` chains that run on every render

## E-E-A-T signals
- About page: real names, photos, roles, LinkedIn + GitHub links of all 25 co-founders
- Blog posts: author byline with short bio on every post
- Footer: `hello@oin.ng`, "Founded 2026", privacy policy link
- `Founded 2026` visible in footer and About page

## Content rules
- One focus keyword per page — do not stuff
- No thin pages (under 300 words)
- No duplicate content across pages
- Blog posts: 800–1500 words minimum, FAQ section at end, 2+ internal links
