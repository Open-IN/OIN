---
applyTo: "src/web/**,src/frontend/**"
---

# OIN Frontend Instructions

## Framework
Next.js 14 App Router · TypeScript 5 · Tailwind CSS

## Design system (applies to src/web/ and src/frontend/)

**Font:** Plus Jakarta Sans only (400/500/700/800). Use `next/font/google` with `display: swap`.

**Colours — use Tailwind tokens defined in tailwind.config.ts:**
- Background: `bg-oin-bg` (`#0B1A10`)
- Cards: `bg-oin-card` (`#1A2E1E`)
- Primary CTA: `text-oin-green` / `bg-oin-green` (`#22C55E`)
- Accent yellow: `text-oin-yellow` (`#FACC15`)
- Body text: `text-oin-text` (`#F0FDF4`)
- Secondary text: `text-oin-muted` (`#86EFAC`)
- Borders: `rgba(34, 197, 94, 0.18)` — **no box shadows**

**Spacing:** section padding 120px desktop / 64px mobile · container max-width 1100px · body copy max-width 560px always.

**Icons:** Lucide only.

## src/web/ — public marketing site (oin.ng)
- Every page must export a `metadata` object with `title`, `description`, `alternates.canonical` (using `https://oin.ng/...`), and `openGraph`
- One `<h1>` per page; heading hierarchy never skips levels
- All images use `next/image` with descriptive `alt`; hero images get `priority` prop
- Semantic HTML: `<section>`, `<article>`, `<main>`, `<header>`, `<nav>`, `<footer>` — never plain divs for structural elements
- Heavy components use `dynamic()` with a loading skeleton

## src/frontend/ — authenticated edtech app (app.oin.ng)
- Auth is handled by `next-auth` with Keycloak OIDC — never custom auth logic
- Access token forwarded as `Authorization: Bearer` to .NET backend
- Tokens stored in encrypted server-side session cookie — never `localStorage`
