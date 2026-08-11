---
name: seo
description: Apply OIN SEO guidelines when creating or editing pages in src/web/. Covers metadata, semantic HTML, structured data, Core Web Vitals, and E-E-A-T signals. Run the checklist before marking any page work complete.
---

Full guide: `docs/OIN_SEO_Guide.md`. Apply all rules below when working on `src/web/`.

## Domain
All canonical URLs use **`https://oin.ng`**.

## Metadata (every page must have all of these)
- Exported `metadata` object with `title`, `description`, `alternates.canonical`, `openGraph`, `twitter`
- `title` uses template `'%s | Open Intelligence Network'` (set in root layout)
- `description`: 150–160 chars, includes focus keyword naturally
- `alternates.canonical`: full `https://oin.ng/page-path` URL
- `openGraph.images`: matching `/og-{page}.png` at 1200×630px

## Page metadata map
| Page | Focus keyword |
|---|---|
| `/` | tech career Africa |
| `/about` | open source community Nigeria |
| `/tracks` | learn to code Nigeria |
| `/platform` | AI learning platform Africa |
| `/community` | tech mentorship Nigeria |
| `/events` | free tech webinar Nigeria |
| `/blog` | tech skills Africa |

## Semantic HTML (non-negotiable)
- One `<h1>` per page — the page's primary topic
- Heading hierarchy: `h1` → `h2` → `h3`, never skip levels
- Use `<section>`, `<article>`, `<main>`, `<header>`, `<footer>`, `<nav>` correctly — never `<div class="header">`
- Every `next/image` must have a descriptive `alt`
- Links must describe their destination — never "click here"

## Images
- Always `next/image`, never `<img>`
- Hero image: add `priority` prop
- Always set `width`/`height` or use `fill` with a sized container

## Structured data (JSON-LD)
Add as `<script type="application/ld+json">` in the page component:
- Root `layout.tsx`: `Organization` schema (already set)
- `/events` page: `Event` schema (webinar 23 May 2026, free, Zoom)
- `/platform` page: `Course` schema
- `/about` page: `Person` schema per co-founder
- `/` and `/tracks`: `FAQPage` schema (4 questions minimum)

## Core Web Vitals checklist (run before each deploy)
- [ ] Hero image has `priority` prop
- [ ] Fonts loaded via `next/font/google` with `display: swap`
- [ ] No render-blocking scripts in `<head>`
- [ ] All images have explicit dimensions or `fill` with sized container
- [ ] Heavy components wrapped in `dynamic()` with loading skeleton
- [ ] No `useEffect` chains that fire on every render

## E-E-A-T signals
- `/about` page: real names, photos, roles, LinkedIn + GitHub for all 25 co-founders
- Every blog post: author byline with short bio
- Footer visible on every page: `hello@oin.ng`, "Founded 2026", privacy policy link

## Content rules
- One focus keyword per page — never stuff
- No pages under 300 words
- No duplicate content across pages
- Blog posts: 800–1500 words min, FAQ section at end, 2+ internal links, author byline
