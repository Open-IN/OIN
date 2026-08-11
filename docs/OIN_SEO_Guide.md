# Open Intelligence Network — SEO Guide
> Version 1.0 · Next.js App Router + Tailwind CSS  
> Aligned with Google's 2024–2026 Helpful Content System, E-E-A-T, and Core Web Vitals

---

## 1. SEO Philosophy for OIN

OIN has a natural SEO advantage: the content is **genuinely useful, mission-driven, and human-authored by real professionals**. Google's Helpful Content System rewards exactly this. The strategy is not to chase keywords — it is to build a site that is authoritative, fast, semantically correct, and structured for both humans and search crawlers.

**Three principles to follow on every page:**
1. Write for the human first. The search engine second.
2. Every page must answer one clear question or serve one clear purpose.
3. Real people, real credentials, real projects — always visible.

---

## 2. Next.js Metadata Setup

### 2.1 Root Layout — `app/layout.tsx`

```tsx
import type { Metadata } from 'next'
import { Plus_Jakarta_Sans } from 'next/font/google'

const font = Plus_Jakarta_Sans({
  subsets: ['latin'],
  weight: ['400', '500', '700', '800'],
  display: 'swap',
})

export const metadata: Metadata = {
  metadataBase: new URL('https://open-intelligence.network'),
  title: {
    default: 'Open Intelligence Network — Build Your Tech Career in Africa',
    template: '%s | Open Intelligence Network',
  },
  description:
    'OIN is an open-source AI community founded by 25 tech professionals. Mentorship, real projects, and AI-powered learning for aspiring tech builders across Africa.',
  keywords: [
    'tech career Africa',
    'learn to code Nigeria',
    'open source community Nigeria',
    'AI community Africa',
    'tech mentorship Nigeria',
    'software development Nigeria',
    'product management Africa',
    'Open Intelligence Network',
    'OIN community',
    'tech jobs Nigeria',
  ],
  authors: [{ name: 'Ikem Chinonso', url: 'https://open-intelligence.network/team' }],
  creator: 'Open Intelligence Network',
  publisher: 'Open Intelligence Network',
  robots: {
    index: true,
    follow: true,
    googleBot: {
      index: true,
      follow: true,
      'max-video-preview': -1,
      'max-image-preview': 'large',
      'max-snippet': -1,
    },
  },
  openGraph: {
    type: 'website',
    locale: 'en_GB',
    url: 'https://open-intelligence.network',
    siteName: 'Open Intelligence Network',
    title: 'Open Intelligence Network — Build Your Tech Career in Africa',
    description:
      'Mentorship, open source projects, and AI-powered learning for aspiring tech professionals across Africa. Founded by 25 industry professionals.',
    images: [
      {
        url: '/og-default.png',
        width: 1200,
        height: 630,
        alt: 'Open Intelligence Network',
      },
    ],
  },
  twitter: {
    card: 'summary_large_image',
    title: 'Open Intelligence Network — Build Your Tech Career in Africa',
    description:
      'Mentorship, open source projects, and AI-powered learning for aspiring tech professionals across Africa.',
    images: ['/og-default.png'],
    creator: '@oin_community',
  },
  alternates: {
    canonical: 'https://open-intelligence.network',
  },
}
```

---

### 2.2 Page-Level Metadata Template

Use this pattern for every page. Override only what changes.

```tsx
// app/about/page.tsx
import type { Metadata } from 'next'

export const metadata: Metadata = {
  title: 'About Us',
  description:
    'Meet the 25 co-founders behind Open Intelligence Network — engineers, PMs, designers, and AI specialists from Nigeria, the UK, and the USA.',
  alternates: {
    canonical: 'https://open-intelligence.network/about',
  },
  openGraph: {
    title: 'About Us | Open Intelligence Network',
    description:
      'Meet the 25 co-founders behind OIN — building the most accessible pathway into tech in Africa.',
    url: 'https://open-intelligence.network/about',
    images: [{ url: '/og-about.png', width: 1200, height: 630 }],
  },
}
```

---

### 2.3 Page Metadata Map

| Page | Title | Focus keyword |
|---|---|---|
| `/` | Build Your Tech Career in Africa | tech career Africa |
| `/about` | About Us — 25 Co-Founders | open source community Nigeria |
| `/tracks` | Career Tracks — Find Your Path | learn to code Nigeria |
| `/platform` | The AI EdTech Platform | AI learning platform Africa |
| `/community` | Join the Community | tech mentorship Nigeria |
| `/blog` | Resources & Insights | tech skills Africa |
| `/events` | Events & Webinars | tech webinar Nigeria |

---

## 3. Open Graph Images

Create one OG image per major page. Dimensions: **1200 × 630px**.

Store in `/public/`:
```
/public/
├── og-default.png       ← homepage / fallback
├── og-about.png
├── og-tracks.png
├── og-platform.png
├── og-community.png
└── og-blog.png
```

**Design spec for OG images:**
- Background: `#0B1A10` with grid texture
- OIN logo top-left
- Page headline centred, `Plus Jakarta Sans` 800
- Tagline below in `#86EFAC`
- Green CTA bar at bottom: `open-intelligence.network`
- Dimensions: 1200 × 630px, exported as PNG

---

## 4. Structured Data (Schema.org)

Add JSON-LD scripts to the relevant pages. In Next.js App Router, inject via a `<script>` tag in the page component.

### 4.1 Organisation Schema — add to root `layout.tsx`

```tsx
const organizationSchema = {
  '@context': 'https://schema.org',
  '@type': 'Organization',
  name: 'Open Intelligence Network',
  alternateName: 'OIN',
  url: 'https://open-intelligence.network',
  logo: 'https://open-intelligence.network/logo.png',
  foundingDate: '2026',
  description:
    'An open-source AI community providing mentorship, real project experience, and AI-powered learning for aspiring tech professionals across Africa.',
  sameAs: [
    'https://github.com/open-intelligence-network',
    'https://discord.gg/your-invite',
    'https://twitter.com/oin_community',
    'https://linkedin.com/company/open-intelligence-network',
  ],
  contactPoint: {
    '@type': 'ContactPoint',
    email: 'hello@open-intelligence.network',
    contactType: 'community support',
  },
}

// In layout.tsx JSX:
// <script type="application/ld+json" dangerouslySetInnerHTML={{ __html: JSON.stringify(organizationSchema) }} />
```

---

### 4.2 Event Schema — add to `/events` or webinar page

```tsx
const eventSchema = {
  '@context': 'https://schema.org',
  '@type': 'Event',
  name: 'Building Relevant Tech Skills for Tomorrow — OIN Webinar',
  description:
    'A free webinar on breaking into tech, building with AI, and finding your career path — whether you code or not. Hosted by 25+ tech professionals.',
  startDate: '2026-05-23T10:00:00+01:00',
  endDate: '2026-05-23T13:00:00+01:00',
  eventStatus: 'https://schema.org/EventScheduled',
  eventAttendanceMode: 'https://schema.org/OnlineEventAttendanceMode',
  location: {
    '@type': 'VirtualLocation',
    url: 'https://live.zoho.eu/djww-wfp-mvr',
  },
  organizer: {
    '@type': 'Organization',
    name: 'Open Intelligence Network',
    url: 'https://open-intelligence.network',
  },
  offers: {
    '@type': 'Offer',
    price: '0',
    priceCurrency: 'USD',
    availability: 'https://schema.org/InStock',
    url: 'https://live.zoho.eu/djww-wfp-mvr',
    validFrom: '2026-05-01',
  },
  image: 'https://open-intelligence.network/og-default.png',
}
```

---

### 4.3 Course Schema — add when platform launches

```tsx
const courseSchema = {
  '@context': 'https://schema.org',
  '@type': 'Course',
  name: 'AI-Powered Personalised Learning — OIN Platform',
  description:
    'Upload your course materials and let AI assess your level, create a personalised schedule, and guide you through exercises linked to real GitHub contributions.',
  provider: {
    '@type': 'Organization',
    name: 'Open Intelligence Network',
    sameAs: 'https://open-intelligence.network',
  },
  hasCourseInstance: {
    '@type': 'CourseInstance',
    courseMode: 'online',
    instructor: {
      '@type': 'Organization',
      name: 'Open Intelligence Network',
    },
  },
}
```

---

### 4.4 Person Schema — for each co-founder profile page

```tsx
const personSchema = {
  '@context': 'https://schema.org',
  '@type': 'Person',
  name: 'Ikem Chinonso',
  jobTitle: 'Software Developer',
  worksFor: {
    '@type': 'Organization',
    name: 'Altexsoft',
  },
  url: 'https://open-intelligence.network/team/ikem-chinonso',
  sameAs: [
    'https://linkedin.com/in/your-profile',
    'https://github.com/your-handle',
  ],
  memberOf: {
    '@type': 'Organization',
    name: 'Open Intelligence Network',
  },
}
```

---

### 4.5 FAQ Schema — add to homepage and /tracks page

```tsx
const faqSchema = {
  '@context': 'https://schema.org',
  '@type': 'FAQPage',
  mainEntity: [
    {
      '@type': 'Question',
      name: 'Do I need to know how to code to join OIN?',
      acceptedAnswer: {
        '@type': 'Answer',
        text: 'No. OIN supports multiple career tracks including product management, UI/UX design, QA testing, and operations. You do not need to write code to contribute and grow.',
      },
    },
    {
      '@type': 'Question',
      name: 'Is OIN free to join?',
      acceptedAnswer: {
        '@type': 'Answer',
        text: 'Yes. OIN is completely free to join. Members get access to mentorship, open source projects, community sessions, and deployment infrastructure at no cost.',
      },
    },
    {
      '@type': 'Question',
      name: 'What is the AI EdTech platform?',
      acceptedAnswer: {
        '@type': 'Answer',
        text: 'It is an open-source educational platform being built by the OIN community. Users upload learning materials, and AI assesses their level, creates a personalised schedule, and links exercises to real GitHub contributions.',
      },
    },
    {
      '@type': 'Question',
      name: 'Where are OIN members based?',
      acceptedAnswer: {
        '@type': 'Answer',
        text: 'OIN is open to everyone. Our 25 co-founders are based across Nigeria, the UK, and the USA. Members join from across Africa and the diaspora.',
      },
    },
  ],
}
```

---

## 5. Semantic HTML Rules

Follow these on every page. They directly affect crawlability and ranking.

```tsx
// ✅ Correct page structure
<body>
  <header>
    <nav aria-label="Main navigation">...</nav>
  </header>
  <main>
    <section aria-labelledby="hero-heading">
      <h1 id="hero-heading">Your Tech Journey Starts Today</h1>
    </section>
    <section aria-labelledby="tracks-heading">
      <h2 id="tracks-heading">Career Tracks</h2>
    </section>
  </main>
  <footer>...</footer>
</body>

// ❌ Never do this
<div class="header">
  <div class="nav">...</div>
</div>
<div class="main">
  <div class="h1">Your Tech Journey</div>
</div>
```

**Rules:**
- One `<h1>` per page — always the page's primary topic
- Heading hierarchy must be logical: `h1` → `h2` → `h3`, never skip levels
- Use `<section>`, `<article>`, `<aside>`, `<nav>`, `<main>`, `<footer>` correctly
- Every image must have a descriptive `alt` attribute
- Every interactive element must have an `aria-label` if it has no visible text
- Links must describe their destination — never "click here"

---

## 6. Core Web Vitals Checklist

### LCP — Largest Contentful Paint (target: under 2.5s)
- [ ] Hero image uses `next/image` with `priority` prop
- [ ] Hero text is not inside an image — it is real HTML text
- [ ] Fonts loaded via `next/font/google` with `display: swap`
- [ ] No render-blocking scripts in `<head>`
- [ ] Server-side render all above-the-fold content

```tsx
// ✅ Correct hero image
import Image from 'next/image'

<Image
  src="/hero-bg.png"
  alt="Open Intelligence Network community"
  fill
  priority
  className="object-cover"
/>
```

---

### CLS — Cumulative Layout Shift (target: under 0.1)
- [ ] All images have explicit `width` and `height` or use `fill` with a sized container
- [ ] No content injected above existing content after load
- [ ] Fonts use `display: swap` — reserve space before font loads
- [ ] No ads or embeds without reserved dimensions

---

### INP — Interaction to Next Paint (target: under 200ms)
- [ ] No heavy JavaScript on the main thread during interaction
- [ ] Use `React.lazy` and dynamic imports for heavy components
- [ ] Debounce input handlers
- [ ] Avoid `useEffect` chains that trigger on every render

```tsx
// ✅ Dynamic import for heavy sections
import dynamic from 'next/dynamic'

const PlatformDemo = dynamic(() => import('@/components/PlatformDemo'), {
  loading: () => <div className="h-96 animate-pulse bg-oin-card rounded-card" />,
})
```

---

## 7. Sitemap & Robots

### 7.1 Sitemap — `app/sitemap.ts`

```ts
import { MetadataRoute } from 'next'

export default function sitemap(): MetadataRoute.Sitemap {
  return [
    {
      url: 'https://open-intelligence.network',
      lastModified: new Date(),
      changeFrequency: 'weekly',
      priority: 1,
    },
    {
      url: 'https://open-intelligence.network/about',
      lastModified: new Date(),
      changeFrequency: 'monthly',
      priority: 0.8,
    },
    {
      url: 'https://open-intelligence.network/tracks',
      lastModified: new Date(),
      changeFrequency: 'monthly',
      priority: 0.8,
    },
    {
      url: 'https://open-intelligence.network/platform',
      lastModified: new Date(),
      changeFrequency: 'monthly',
      priority: 0.9,
    },
    {
      url: 'https://open-intelligence.network/community',
      lastModified: new Date(),
      changeFrequency: 'weekly',
      priority: 0.9,
    },
    {
      url: 'https://open-intelligence.network/events',
      lastModified: new Date(),
      changeFrequency: 'weekly',
      priority: 0.7,
    },
    {
      url: 'https://open-intelligence.network/blog',
      lastModified: new Date(),
      changeFrequency: 'weekly',
      priority: 0.7,
    },
  ]
}
```

---

### 7.2 Robots — `app/robots.ts`

```ts
import { MetadataRoute } from 'next'

export default function robots(): MetadataRoute.Robots {
  return {
    rules: {
      userAgent: '*',
      allow: '/',
      disallow: ['/api/', '/admin/'],
    },
    sitemap: 'https://open-intelligence.network/sitemap.xml',
  }
}
```

---

## 8. Keyword Strategy

### Primary Keywords (high intent, target on main pages)

| Keyword | Search intent | Target page |
|---|---|---|
| tech career Africa | Informational | Homepage |
| learn to code Nigeria | Informational | /tracks |
| open source community Nigeria | Navigational | /community |
| AI community Africa | Informational | /platform |
| tech mentorship Nigeria | Informational | /about |
| software development Nigeria | Informational | /tracks |
| product management Africa | Informational | /tracks |
| free tech webinar Nigeria | Transactional | /events |

### Long-tail Keywords (target in blog posts)

- "how to start a tech career in Nigeria with no experience"
- "difference between software developer and product manager"
- "how to contribute to open source as a beginner in Africa"
- "AI tools for software developers 2026"
- "how to get a remote tech job from Nigeria"
- "best free resources to learn UI UX design in Africa"
- "what is prompt engineering and how to use it"
- "10000 hours rule for tech careers"

### Content to avoid
- Do not stuff keywords — one focus keyword per page
- Do not create thin pages (under 300 words) for SEO purposes
- Do not duplicate content across pages

---

## 9. Content Strategy for Blog / Resources

Each blog post should follow this structure for maximum SEO value:

```
Title:        Clear, specific, includes the focus keyword
URL slug:     /blog/how-to-start-tech-career-nigeria (lowercase, hyphens only)
Description:  150–160 characters, includes keyword naturally
H1:           Matches or closely mirrors the title
H2s:          Break content into clear sections (Google reads these)
Body:         800–1500 words minimum for competitive keywords
FAQ section:  3–5 questions at the end — triggers FAQ rich results
Author bio:   Real co-founder name, role, photo, LinkedIn link
Internal links: Link to at least 2 other OIN pages
```

### First 10 blog posts to write (prioritised)

1. "Does Nigeria Really Lack Global Tech Talent? Here's the Truth."
2. "How to Start a Tech Career in Nigeria With No Experience"
3. "Software Developer vs Product Manager: Which Path Is Right for You?"
4. "What Is Open Source and Why Should African Developers Care?"
5. "How AI Is Changing What Skills Matter in Tech (2026)"
6. "The 10,000 Hour Rule: Why Guided Practice Beats Solo Learning"
7. "How to Get Your First Remote Tech Job From Nigeria"
8. "What Is Prompt Engineering and How to Use It Without Writing Code"
9. "UI/UX Design as a Tech Career: A Complete Beginner's Guide"
10. "How to Contribute to Open Source for the First Time"

---

## 10. E-E-A-T Signals Checklist

Google evaluates Experience, Expertise, Authoritativeness, and Trustworthiness. These are the signals to build:

### On the website
- [ ] About page with real names, photos, roles, and company affiliations of all 25 co-founders
- [ ] Author bylines on every blog post with a short bio
- [ ] LinkedIn and GitHub links on every team member profile
- [ ] Clear contact email: `hello@open-intelligence.network`
- [ ] Privacy policy and terms of use pages
- [ ] "Founded 2026" visible in footer and About page

### Off the website
- [ ] Consistent organisation name across GitHub, Discord, Twitter/X, LinkedIn
- [ ] Co-founders link to OIN from their personal LinkedIn profiles
- [ ] Guest posts or mentions on Nigerian and African tech blogs
- [ ] Speaking at DevFest Lagos and other conferences (links back to site)
- [ ] Press coverage — even a mention in a community newsletter counts

---

## 11. Technical SEO Checklist

Run through this before launch and after every major update.

### Pre-launch
- [ ] All pages have unique `<title>` and `<meta description>`
- [ ] No duplicate content across pages
- [ ] `sitemap.xml` accessible at `open-intelligence.network/sitemap.xml`
- [ ] `robots.txt` accessible at `open-intelligence.network/robots.txt`
- [ ] All images use `next/image` with `alt` text
- [ ] No broken internal links
- [ ] HTTPS enforced (VPS config)
- [ ] `canonical` tags set on every page
- [ ] Open Graph images exist for all major pages (1200×630px)
- [ ] Structured data validates at `search.google.com/test/rich-results`
- [ ] Google Search Console property created and sitemap submitted
- [ ] Core Web Vitals passing in PageSpeed Insights

### Ongoing
- [ ] Submit sitemap to Google Search Console after new pages are published
- [ ] Monitor Core Web Vitals monthly in Search Console
- [ ] Add new blog posts with proper schema and internal links
- [ ] Update `lastModified` in sitemap when pages change

---

## 12. Google Search Console Setup

1. Go to `search.google.com/search-console`
2. Add property → Domain type → enter `open-intelligence.network`
3. Verify via DNS TXT record (add to your VPS/domain DNS settings)
4. Submit sitemap: `https://open-intelligence.network/sitemap.xml`
5. Monitor: Coverage, Core Web Vitals, Search Performance weekly

---

*Open Intelligence Network · open-intelligence.network · SEO Guide Version 1.0*
