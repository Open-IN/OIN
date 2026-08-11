# Product Management Resources

References and tools for OIN product contributors.

---

## How OIN Does Product

There is no product team — there is a community of contributors who collectively own the product. That means:

- Decisions are documented in GitHub Issues and Discussions, not Slack or verbal agreements
- Specs live in issues before implementation starts
- Priorities are visible to everyone in the GitHub project board

The [TECHNICAL.md](../../TECHNICAL.md) and [COMMUNITY.md](../../COMMUNITY.md) are your foundation documents. Read both before writing a spec.

---

## GitHub for Product Work

### Project board

The OIN project board (GitHub Projects) is the single source of truth for what's being worked on.

Columns:
- **Backlog** — ideas and requests not yet prioritised
- **Ready** — scoped, accepted, ready for a contributor to claim
- **In Progress** — assigned and being worked on
- **In Review** — PR open, awaiting review
- **Done** — merged and shipped

### Issue templates

When opening a new issue, use the appropriate template:
- **Bug report** — for something broken
- **Feature request** — for something new
- **Spec** — for a full product proposal (PM-authored)

### Useful GitHub skills for PMs

```bash
# Search issues by label
is:open label:product

# Find issues without acceptance criteria (need a PM pass)
is:open no:milestone label:be,fe

# Filter by assignee
is:open assignee:@me
```

---

## Writing Specs

**Minimal viable spec** (for small features):
- Problem statement (2–3 sentences)
- Acceptance criteria (bulleted, testable)
- Out of scope

**Full spec** (for anything that touches more than one service):
```
## Problem
## Goal (one sentence)
## Non-goals
## User stories
## Proposed solution + wireframes (Figma link)
## Open questions
## Success metrics
## Out of scope
```

Keep specs short. A spec that takes 30 minutes to read will not be read.

---

## User Research

### Research methods for a distributed open-source community

| Method | When to use | Time cost |
|---|---|---|
| Async survey (Google Forms) | Broad questions, large sample | Low |
| 1:1 interview (30 min, async-first) | Deep understanding, edge cases | Medium |
| Session observation | Usability testing, find friction | Medium |
| GitHub Discussions analysis | What questions keep coming up? | Low |
| PR comment analysis | What frustrates contributors? | Low |

### Interview question bank

- "Walk me through the last time you used [feature]."
- "What did you expect to happen vs. what actually happened?"
- "If you could change one thing about the platform, what would it be?"
- "What would make you recommend OIN to a friend?"

Document findings in a Discussions post, not in a private doc.

---

## Prioritisation

### Impact vs. Effort matrix

Score each candidate feature on impact (1–5) and effort (1–5). Prioritise high impact, low effort first.

| | Low effort | High effort |
|---|---|---|
| **High impact** | Do first | Plan carefully |
| **Low impact** | Do if quick | Don't do |

### OIN-specific prioritisation criteria

1. Does it unblock learners from completing their first PR? (Highest weight)
2. Does it reduce maintainer overhead?
3. Does it grow the contributor community?
4. Does it improve the quality signal (better AI tasks, better reviews)?

---

## Useful Tools

- [GitHub Projects](https://docs.github.com/en/issues/planning-and-tracking-with-projects) — board and roadmap management
- [Notion](https://www.notion.so/) — long-form spec writing and research documentation
- [Figma](https://figma.com/) — design review (you don't need to design, but you need to read designs)
- [Google Forms](https://forms.google.com/) — surveys
- [Loom](https://www.loom.com/) — async user session recordings
- [Dovetail](https://dovetailapp.com/) or [Notion](https://www.notion.so/) — user research synthesis
