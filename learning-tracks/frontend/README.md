# Frontend Learning Track

**Codebase areas**: `src/frontend/` (learner app), `src/web/` (marketing site)

**Stack**: Next.js 14 · React 18 · TypeScript · TailwindCSS · Monaco Editor · next-auth

---

## Prerequisites

- Comfortable with HTML, CSS, and JavaScript fundamentals
- Basic familiarity with React (components, props, state)
- TypeScript is not required at beginner level — you'll learn it through the codebase

Resources to fill gaps: [resources/frontend/README.md](../../resources/frontend/README.md)

---

## Beginner

**Goal**: Understand the Next.js app structure and ship a small, self-contained UI change.

**Typical issues**:
- Fix a broken or inconsistent UI component
- Add a missing loading/error state to an existing page
- Implement a static marketing page from a Figma design
- Add a Tailwind utility to align the design system with the brand guide

**Files to explore first**:
- `src/frontend/app/layout.tsx` — root layout, auth provider, global metadata
- `src/frontend/app/dashboard/` — the first page a learner sees after login
- `src/web/app/` — marketing site pages
- `docs/OIN_Brand_Guide.md` — design tokens, colour palette, typography rules

**Checklist before your first PR**:
- [ ] `npm run type-check` passes with no new errors
- [ ] Component renders correctly on mobile (375px) and desktop (1280px)
- [ ] No hardcoded colours — use Tailwind classes mapped to the brand palette
- [ ] `npm test` passes

---

## Intermediate

**Goal**: Work across the data boundary — fetch from the API, handle loading/error states, and write tests.

**Typical issues**:
- Wire a new API endpoint to a dashboard widget
- Build the student progress chart using real data from `GET /api/students/{id}/progress`
- Implement the app list page (`src/frontend/app/apps/page.tsx`) with pagination
- Add Keycloak session refresh handling in `src/frontend/app/api/auth/[...nextauth]/`

**Concepts to understand**:
- Next.js App Router: server components vs. client components and when to use each
- `next-auth` session: how the Keycloak JWT flows from Keycloak → NextAuth → component
- `fetch` in server components vs. `useEffect` — prefer server components where data allows

**Checklist**:
- [ ] Server component used where the route doesn't need interactivity
- [ ] Loading state (`<Suspense>` or skeleton) shown while data fetches
- [ ] Error state handles both network failure and API error responses
- [ ] Jest test covers the happy path and the error path

---

## Advanced

**Goal**: Design and implement cross-cutting frontend features. Review other contributors' PRs.

**Typical issues**:
- Build the in-browser code editor integration (`src/frontend/app/editor/`) using Monaco
- Implement the real-time AI assistant chat (`src/frontend/app/chat/`) with streaming responses
- Add internationalisation (i18n) support for the marketing site
- Performance audit: identify and fix Core Web Vitals regressions (LCP, CLS, FID)
- Build the app generation prompt UI (`src/frontend/app/apps/new/page.tsx`)

**Expectations at this level**:
- You understand the Keycloak OIDC flow end-to-end (PKCE, token refresh, role-based rendering)
- You write tests that cover edge cases, not just happy paths
- You review and give actionable feedback on at least 2 other FE PRs before opening your own
- You flag design decisions that diverge from the brand guide before implementing

---

## Label

All frontend issues are labelled `fe`. Filter: [`is:open label:fe`](https://github.com/Open-IN/OIN/issues?q=is%3Aopen+label%3Afe)
