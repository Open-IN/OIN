# Product Management Learning Track

**Codebase areas**: GitHub Issues & Projects · `docs/` · `COMMUNITY.md` · cross-team coordination

**Tools**: GitHub Projects · Notion (specs) · Figma (review) · platform analytics

---

## Prerequisites

- No technical background required
- Ability to write clearly and think in user outcomes, not features
- Familiarity with how software is shipped is helpful but not essential

Resources to fill gaps: [resources/product-management/README.md](../../resources/product-management/README.md)

---

## What PMs Do on OIN

Product contributors own the *why* and *what* — engineers and designers own the *how*. In practice this means:

- Writing well-scoped GitHub issues that engineers can pick up without a meeting
- Prioritising the backlog so volunteer time is never wasted on the wrong thing
- Defining success metrics before a feature ships, not after
- Doing user research with learners and mentors and turning findings into clear decisions
- Writing product specs that give design and engineering enough context to work autonomously

PMs do not manage people. They manage problems.

---

## Beginner

**Goal**: Learn how the platform works as a user. Write one well-formed issue.

**Typical contributions**:
- Shadow 2–3 learners as they use the platform and document friction points
- Audit the existing GitHub Issues backlog — find duplicates, missing acceptance criteria, vague titles — and clean them up
- Write a bug report for a problem you encounter, following the bug report template
- Add acceptance criteria to 5 existing issues that are missing them

**What makes a good issue**:
```
Title:     [verb] [object] — e.g. "Add loading state to task generation button"
Problem:   What breaks or confuses? Be specific. No "improve UX".
User:      Who experiences this? Student / Mentor / Contributor / Visitor
Why now:   Why does this matter at this stage of the product?
Acceptance criteria:
  - [ ] Concrete, testable, binary (pass/fail — no "feels better")
  - [ ] Written from the user's perspective, not the engineer's
Out of scope: What this issue explicitly does NOT cover
```

**Checklist**:
- [ ] Issue is in the GitHub project board with the right status column
- [ ] Labels are applied (`fe`, `be`, `design`, `docs`, difficulty level)
- [ ] Issue is linked to a milestone if one exists
- [ ] Acceptance criteria are testable by someone who didn't write the issue

---

## Intermediate

**Goal**: Own a product area end-to-end. Write a spec. Run light user research.

**Typical contributions**:
- Write a product spec for a medium-complexity feature (e.g. learner onboarding flow, BYOK key management UI)
- Conduct 3–5 user interviews with current learners and synthesise findings into a decision document
- Define success metrics for an upcoming feature before it ships (what would make this a success in 30 days?)
- Prioritise a sprint's worth of issues in the backlog using impact vs. effort scoring
- Write the release notes for a shipped feature that non-technical users will read

**Product spec format**:
```
## Problem
What situation does this address? Who has this problem and how often?

## Goal
One sentence. What does success look like?

## Non-goals
What this spec explicitly does not attempt to solve.

## User stories
As a [user], I want [action] so that [outcome].

## Solution
Proposed approach. Include wireframe links (Figma). Keep it minimal.

## Open questions
What decisions haven't been made yet? Who makes them?

## Success metrics
How will you measure whether this worked? Be specific (e.g. "task completion rate > 70% within 7 days").

## Out of scope
```

**Checklist**:
- [ ] Spec reviewed by at least one engineer before design starts
- [ ] Open questions are resolved before implementation begins
- [ ] Success metrics are defined and can be measured with existing tooling

---

## Advanced

**Goal**: Drive the product roadmap. Align teams. Represent the user in every decision.

**Typical contributions**:
- Own and maintain the product roadmap (what we're building, why, and in what order)
- Run quarterly planning: review metrics, decide what to cut, what to build next
- Define OIN's north star metric and the leading indicators that predict it
- Write the product principles document (what tradeoffs OIN always makes in the same direction)
- Manage the community feedback loop: synthesise GitHub Discussions, user interviews, and usage data into product decisions
- Onboard and mentor new PM contributors

**Expectations at this level**:
- You say no to features as often as you say yes — and can explain why
- You write decisions down; verbal agreements don't exist
- You review every spec opened by junior PMs before it reaches engineering
- You present product decisions in team calls with clear reasoning, not just conclusions

---

## Label

All product management issues are labelled `product`. Filter: [`is:open label:product`](https://github.com/Open-IN/OIN/issues?q=is%3Aopen+label%3Aproduct)
