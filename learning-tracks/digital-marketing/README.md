# Digital Marketing Learning Track

**Codebase areas**: `src/web/` (marketing site) · `docs/OIN_SEO_Guide.md` · `docs/OIN_Brand_Guide.md`

**Tools**: Google Search Console · Google Analytics · social platforms · email tooling

---

## Prerequisites

- Interest in community building, content, or growth
- No technical background required — but curiosity about how the web works will help
- Familiarity with at least one social platform or content format

Resources to fill gaps: [resources/digital-marketing/README.md](../../resources/digital-marketing/README.md)

---

## What Digital Marketing Does on OIN

Marketing contributors grow the community by reaching the right people with the right message. On a mission-driven open-source project this looks different from traditional marketing:

- We don't run paid ads — we earn attention through content and community
- Every piece of content must reflect the OIN tone: warm, direct, Africa-rooted, globally minded
- Growth is measured in engaged contributors and learners, not vanity metrics
- The best marketing OIN can do is make the product so good that learners tell other learners

---

## Beginner

**Goal**: Understand the brand and community. Produce one piece of content that gets published.

**Typical contributions**:
- Write a Twitter/X thread explaining what OIN is and why it exists (get it reviewed before posting)
- Draft copy improvements for an existing marketing page in `src/web/` that feels weak or vague
- Research 10 developer communities or newsletters in Nigeria and West Africa and document them in an issue
- Write a case study draft for an early learner or contributor (with their permission)
- Audit the OIN website for missing or weak page titles and meta descriptions, open an issue per page

**Content checklist**:
- [ ] Reviewed against the OIN tone guide (warm, direct, inclusive — not corporate)
- [ ] No claims that can't be backed up ("largest", "best", "only")
- [ ] Brand colours and assets used correctly (no off-brand graphics)
- [ ] Spell-checked and read aloud before publishing
- [ ] Approved by a maintainer before anything goes out under the OIN name

---

## Intermediate

**Goal**: Own a content channel or campaign. Measure and iterate.

**Typical contributions**:
- Build and maintain the monthly content calendar (what goes out, on which platform, for which audience)
- Write and schedule a 4-week LinkedIn series targeting senior engineers who could become mentors
- Implement a missing SEO page on the marketing site (structured data, correct metadata, semantic HTML) — see [OIN SEO Guide](../../docs/OIN_SEO_Guide.md)
- Set up Google Search Console for the marketing site and report on search performance monthly
- Write and send the first OIN newsletter (define format, cadence, and success metric before sending)
- Create a referral loop: when a learner gets a job, how do they tell others about OIN?

**SEO ownership**:
Every new page in `src/web/` needs:
- `<title>` unique per page, under 60 characters
- `<meta name="description">` 150–160 characters, one clear purpose
- Open Graph tags (image 1200×630px, title, description)
- One `<h1>` per page, contains the primary keyword
- Core Web Vitals: LCP < 2.5s, CLS < 0.1

Marketing contributors own the copy and metadata. Frontend contributors own the implementation. Work together.

**Measurement baseline to establish**:
- Monthly unique visitors (Google Analytics)
- Top 10 organic search queries (Google Search Console)
- GitHub stars growth rate (month over month)
- New contributor applications per month
- Conversion: visitor → contributor application

**Checklist**:
- [ ] Success metric defined before the campaign launches
- [ ] Results documented in a retro issue after the campaign ends
- [ ] Content assets (images, videos) uploaded to `src/web/public/` not to external CDNs

---

## Advanced

**Goal**: Own OIN's growth strategy. Coordinate across content, SEO, community, and partnerships.

**Typical contributions**:
- Define OIN's growth model: how do we go from 50 contributors to 500? What levers matter?
- Build the partner network: developer bootcamps, universities, and tech companies that can refer learners
- Run an ambassador programme: identify and support community members who evangelise OIN
- Own the SEO strategy: keyword targets, content clusters, link-building for the marketing site
- Set up and own OIN's email infrastructure (provider, welcome sequence, segmentation)
- Present a quarterly growth report to the core team: what worked, what didn't, what's next

**Growth channels for OIN (ranked by fit)**:
1. **Word of mouth** — a learner gets their first job through OIN and tells others. Highest leverage.
2. **Content / SEO** — articles that answer questions developers actually search for.
3. **Community partnerships** — Nigeria Developer Community, PyLadies, OSCA, AfricanHackers.
4. **Social** — Twitter/X for developer reach; LinkedIn for mentor recruitment.
5. **Newsletter** — retained audience, not algorithm-dependent.

**Expectations at this level**:
- You treat growth as a system, not a campaign — you build compounding assets, not one-off posts
- You measure everything but make decisions on a small number of leading indicators
- You review all content before it publishes under the OIN name
- You bring data to decisions, not instinct alone

---

## Label

All digital marketing issues are labelled `marketing`. Filter: [`is:open label:marketing`](https://github.com/Open-IN/OIN/issues?q=is%3Aopen+label%3Amarketing)
