# Digital Marketing Resources

References and tools for OIN marketing contributors.

---

## Brand Foundation

Read these before creating any content:

- [OIN Brand Guide](../../docs/OIN_Brand_Guide.md) — colours, fonts, tone, imagery rules, component patterns
- [OIN SEO Guide](../../docs/OIN_SEO_Guide.md) — page metadata, semantic HTML, Core Web Vitals, E-E-A-T
- [COMMUNITY.md](../../COMMUNITY.md) — the mission, values, and story of OIN in its own words

**Tone in one sentence**: A senior Nigerian engineer talking to a motivated peer — direct, warm, no hype.

---

## Content Channels

| Channel | Primary audience | Content type | Who publishes |
|---|---|---|---|
| Twitter / X | Developers, tech Twitter Nigeria | Threads, build logs, milestones | Marketing contributors (approved) |
| LinkedIn | Senior engineers (mentors), companies | Thought leadership, community updates | Marketing lead + maintainer review |
| GitHub Discussions | Contributors | Announcements, RFCs, AMAs | Maintainers + contributors |
| Newsletter | Learners + mentors (retained) | Monthly update, learner spotlights | Marketing contributor |
| Marketing site | Visitors discovering OIN via SEO | Long-form, product pages | Frontend + marketing |

---

## SEO Quick Reference

Every page in `src/web/` must have:

```tsx
// src/web/app/<page>/page.tsx
export const metadata: Metadata = {
  title: "Descriptive Page Title | OIN",          // < 60 chars
  description: "One purpose. 150–160 chars.",       // no keyword stuffing
  openGraph: {
    title: "Descriptive Page Title | OIN",
    description: "Social-optimised variant.",
    images: [{ url: "/og/<page>.png", width: 1200, height: 630 }],
  },
};
```

Full checklist: [docs/OIN_SEO_Guide.md](../../docs/OIN_SEO_Guide.md)

**Target keywords** (to expand over time):
- `mentorship for Nigerian developers`
- `open source learning Nigeria`
- `learn software engineering Africa`
- `contribute to open source as a beginner`
- `AI mentorship platform`

---

## Analytics Setup

### Google Analytics 4

- Property should be set up on `oin.ng` and `app.oin.ng` (separate streams)
- Events to track from day one:
  - `sign_up` — new user registration
  - `task_started` — learner opens their first GitHub issue
  - `pr_opened` — learner opens their first PR
  - `pr_merged` — learner gets their first PR merged (most important event)
  - `mentor_applied` — mentor submits an application

### Google Search Console

- Verify ownership via DNS record (add to `traefik` config or domain registrar)
- Check weekly: top queries, average position, click-through rate
- Flag any pages with impressions but CTR < 2% — copy or title needs work

### Key metrics to track monthly

| Metric | Why it matters |
|---|---|
| Organic search visitors | SEO health |
| New contributor applications | Top of funnel |
| Learners who open a PR (% of signups) | Activation |
| Learners who get a PR merged (% of active) | Core value delivered |
| Mentor-to-learner ratio | Community health |

---

## Content Templates

### Twitter / X thread (developer announcement)

```
1/ [Hook — what changed or what we shipped]

2/ The problem we were solving:
[1–2 sentences, specific]

3/ What we built:
[What it does, in plain language]

4/ How it works (optional — for technical threads):
[Simple explanation or diagram]

5/ How to try it / get involved:
[Link to relevant page or issue]

[Thread ends with community invite, not a pitch]
```

### LinkedIn post (mentor recruitment)

```
[Observation about the state of mentorship / opportunity in Nigeria or tech broadly]

[What OIN is doing about it — 1–2 sentences]

[What we're looking for in a mentor — specific, not vague]

[Time commitment and what mentors actually do]

[CTA: link to mentor application or GitHub]
```

### Newsletter structure

```
Subject: [Month] — What OIN shipped, who joined, what's next

---
This month in OIN

[2–3 sentences on the biggest thing that happened]

New contributors
[Names + what they shipped, with GitHub links]

What we're working on
[3 bullets: what's in progress]

In case you missed it
[1–2 links to notable PRs, discussions, or content]

---
[Sign-off from a named person, not "the OIN team"]
```

---

## Community Partner Map

Key communities for co-promotion and referral partnerships:

| Community | Platform | Focus | Notes |
|---|---|---|---|
| Nigeria Developer Community | Slack / Twitter | General dev | Large, high-quality |
| OSCA (Open Source Community Africa) | GitHub / Twitter | Open source | Strong alignment |
| PyLadies Nigeria | Meetup / Slack | Python, women in tech | — |
| ALX Africa | Platform | Tech training | Potential learner pipeline |
| Zuri Team | Platform | Training + hiring | Partnership potential |
| Ingressive for Good | Community | Tech education | Aligned mission |

Before approaching any community, get maintainer approval on the message.

---

## Useful Tools

- [Google Analytics 4](https://analytics.google.com/) — traffic and conversion tracking
- [Google Search Console](https://search.google.com/search-console/) — SEO performance
- [Buffer](https://buffer.com/) / [Typefully](https://typefully.com/) — social scheduling
- [Beehiiv](https://www.beehiiv.com/) / [Buttondown](https://buttondown.email/) — newsletter (open-source friendly)
- [Canva](https://canva.com/) — quick graphics (use OIN brand colours — export hex values from the brand guide)
- [Carbon](https://carbon.now.sh/) — code screenshots for technical content
- [Hemingway Editor](https://hemingwayapp.com/) — readability check before publishing
- [PageSpeed Insights](https://pagespeed.web.dev/) — Core Web Vitals check for any page you change
