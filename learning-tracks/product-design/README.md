# Product & Design Learning Track

**Codebase areas**: `src/web/` (marketing site), `docs/` (brand, SEO), `src/frontend/` (learner app UX)

**Stack**: Figma · Next.js 14 · TailwindCSS · OIN Brand System

---

## Prerequisites

- Genuine interest in UX, communication, or community building
- No code experience required — many contributions in this track involve no code at all
- Familiarity with Figma or another design tool is helpful but not essential

Resources to fill gaps: [resources/product-design/README.md](../../resources/product-design/README.md)

---

## What this track covers

Product & Design contributors shape how OIN is perceived and experienced — from the first landing page a new visitor sees, to the UX of a learner completing their first PR review. This track is the right fit for:

- Designers who want to contribute to an open-source product
- Writers and content strategists who want to build in public
- Community builders and social media managers
- Frontend engineers who care about craft and brand

---

## The OIN Design System

All UI contributions must follow the brand system. Read these before touching any pixel:

- [docs/OIN_Brand_Guide.md](../../docs/OIN_Brand_Guide.md) — colour tokens, typography, spacing, component rules
- [docs/OIN_SEO_Guide.md](../../docs/OIN_SEO_Guide.md) — page metadata, semantic HTML, Core Web Vitals

**Non-negotiables**:
- Background: `#0B1A10` (dark green base) — never white or grey
- Font: Plus Jakarta Sans (Google Fonts) — no substitutes
- Brand green: `#22C55E` — primary action and highlight colour
- No inline `style` props — all styling via Tailwind classes mapped to the palette

---

## Beginner

**Goal**: Make a self-contained contribution to the marketing site or documentation. No design system changes.

**Typical issues**:
- Write or improve copy on a marketing page (`src/web/app/`)
- Fix a typo or broken link in `docs/`, `COMMUNITY.md`, or `README.md`
- Add metadata (`<title>`, Open Graph tags) to a page missing them (see SEO guide)
- Document the setup process for a department in `resources/`
- Create an FAQ section for the website from existing community questions

**Checklist**:
- [ ] All new copy matches the OIN tone: warm, direct, inclusive — not corporate or academic
- [ ] Any new page has `<title>`, `<meta name="description">`, and Open Graph tags
- [ ] No stock photography — brand imagery guidelines apply
- [ ] Spelling checked (en-GB for Nigerian/African context, en-US for global-facing pages)

---

## Intermediate

**Goal**: Design and implement a new page or UI pattern. Coordinate with Frontend track contributors.

**Typical issues**:
- Design the community leaderboard page (most merged PRs, most reviews given)
- Create the "How it works" explainer section for the homepage
- Build the mentor profiles page layout
- Improve the mobile experience for the learner dashboard
- Write the onboarding email sequence for new community members
- Create the content calendar and first month of posts for OIN's social presence

**Design process for new pages**:
1. Sketch the layout in Figma (share a link in the issue)
2. Get a maintainer or senior contributor to review the design
3. Implement in Next.js / Tailwind, or hand off to a Frontend contributor
4. Self-review against the brand guide before requesting PR review

**Checklist**:
- [ ] Figma design shared and approved before implementation starts
- [ ] Page passes Core Web Vitals targets: LCP < 2.5s, CLS < 0.1
- [ ] Responsive at 375px, 768px, and 1280px
- [ ] Colour contrast ratio ≥ 4.5:1 for all text

---

## Advanced

**Goal**: Own a product area. Set design direction. Mentor other contributors.

**Typical issues**:
- Conduct usability testing with 3–5 learners and present findings to maintainers
- Define the information architecture for the mentorship matching flow
- Build and maintain the OIN component library in Figma (synced with Tailwind tokens)
- Write the product spec for the BYOK key management UI
- Define OIN's content strategy: what we publish, where, how often, and why
- Create the brand identity expansion: icons, illustrations, motion guidelines

**Expectations at this level**:
- You drive decisions, not just execute them — open issues when you see UX problems
- You review design PRs and flag deviations from the brand system
- You produce written specs for complex UX flows before implementation begins
- You measure outcomes: page views, conversion rate, engagement — not just output

---

## Label

All product and design issues are labelled `design` or `docs`. Filter: [`is:open label:design`](https://github.com/Open-IN/OIN/issues?q=is%3Aopen+label%3Adesign)
