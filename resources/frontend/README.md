# Frontend Resources

Setup guides and references for contributors to `src/frontend/` and `src/web/`.

---

## Local Setup

### Prerequisites

```bash
# Verify versions
node --version   # must be 20+
npm --version    # ships with Node
```

Install Node 20 via [nvm](https://github.com/nvm-sh/nvm) (macOS/Linux) or [nvm-windows](https://github.com/coreybutler/nvm-windows):

```bash
nvm install 20
nvm use 20
```

### Install and run

```bash
# Learner app
cd src/frontend
npm install
cp .env.local.example .env.local   # fill in NEXT_PUBLIC_API_URL, NextAuth config
npm run dev                         # http://localhost:3000

# Marketing site
cd src/web
npm install
npm run dev                         # http://localhost:3001
```

### Key scripts

| Script | What it does |
|---|---|
| `npm run dev` | Start dev server with hot reload |
| `npm run build` | Production build (run this before opening a PR) |
| `npm run type-check` | TypeScript check without emitting files |
| `npm test` | Jest unit tests |
| `npm run lint` | ESLint |

---

## Core Technology References

### Next.js 14 (App Router)

- [App Router overview](https://nextjs.org/docs/app) — the routing model used throughout the project
- [Server vs. Client Components](https://nextjs.org/docs/app/building-your-application/rendering) — know when to add `"use client"`
- [Data Fetching patterns](https://nextjs.org/docs/app/building-your-application/data-fetching) — `fetch` in server components, `useEffect` in client components

### TypeScript

- [TypeScript Handbook](https://www.typescriptlang.org/docs/handbook/intro.html) — start here if new to TS
- [React + TypeScript cheatsheet](https://react-typescript-cheatsheet.netlify.app/) — practical patterns for React components

### TailwindCSS

- [Tailwind v3 docs](https://tailwindcss.com/docs) — utility classes reference
- OIN colour tokens are mapped in `tailwind.config.js` — always use the token, never a raw hex

### Authentication (next-auth + Keycloak)

- [next-auth docs](https://authjs.dev/) — session management, PKCE flow
- How Keycloak JWT claims map to session properties: see `src/frontend/app/api/auth/[...nextauth]/route.ts`

### Monaco Editor

- [Monaco Editor API](https://microsoft.github.io/monaco-editor/docs.html) — used in `src/frontend/app/editor/`

---

## Design System

All UI contributions must follow the OIN brand guide:

- [OIN Brand Guide](../../docs/OIN_Brand_Guide.md) — colour tokens, typography, spacing, component patterns
- [OIN SEO Guide](../../docs/OIN_SEO_Guide.md) — page metadata, Open Graph, Core Web Vitals

**Quick colour reference**:

| Token | Value | Use |
|---|---|---|
| `bg-[#0B1A10]` | Dark green | Page background |
| `text-[#22C55E]` | Brand green | Primary actions, highlights |
| `text-[#FACC15]` | Yellow | Secondary accent |
| `text-[#2DD4BF]` | Teal | Tertiary accent |

---

## Testing

- [Jest docs](https://jestjs.io/docs/getting-started) — test runner
- [React Testing Library](https://testing-library.com/docs/react-testing-library/intro/) — component tests
- Tests live alongside components: `ComponentName.test.tsx`

---

## Useful Tools

- [React Developer Tools](https://react.dev/learn/react-developer-tools) — browser extension for debugging component trees
- [Tailwind CSS IntelliSense](https://marketplace.visualstudio.com/items?itemName=bradlc.vscode-tailwindcss) — VS Code extension
- [Postman](https://www.postman.com/) / [Insomnia](https://insomnia.rest/) — test the backend API locally
