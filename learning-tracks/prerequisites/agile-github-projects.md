# Module 1 — Agile & GitHub Projects

**Time**: ~2 hours reading + 30 minutes hands-on

---

## Why this matters

OIN is an async, distributed community. There are no daily standups. No sprint planning calls. Work gets done across different time zones by people with different availability. Agile — adapted for open source — is the system that keeps this from becoming chaos.

Every task, bug, and feature lives on the **GitHub project board**. If it is not on the board, it does not exist. This module teaches you to read the board, write useful issues, and update your own status without being chased.

---

## What is Agile?

Agile is an approach to delivering work in small, iterative cycles rather than one big release at the end. Instead of planning everything upfront, you plan a little, build a little, learn, and adjust.

The original Agile Manifesto (2001) has four values:

| Over | We value |
|---|---|
| Processes and tools | **Individuals and interactions** |
| Comprehensive documentation | **Working software** |
| Contract negotiation | **Customer collaboration** |
| Following a plan | **Responding to change** |

On OIN, this translates to:

- Ship working features in small PRs, not one giant branch
- Update the issue when you learn something, don't wait until you're done
- Talk to learners when you're unsure what to build — don't guess
- A plan that no longer fits reality should be changed, not followed

---

## Scrum: the flavour of Agile OIN uses

Scrum organises work into **iterations** (we call them sprints). Each sprint is a fixed time window — typically two weeks — during which the team delivers a specific set of completed work.

### Key Scrum concepts

**Product Backlog**: The full list of everything we want to build or fix, in priority order. Lives in the GitHub project board. The highest-priority items are at the top and are fully scoped. Lower-priority items may be rough ideas.

**Sprint Backlog**: The subset of backlog items the team commits to completing in the current sprint. On OIN, these are issues with the `sprint` milestone label.

**Increment**: The working output of a sprint — features merged into `main`, not just code written.

**Definition of Done**: What "completed" means for any issue. On OIN:
- [ ] Code reviewed and approved by a maintainer
- [ ] Tests written and passing in CI
- [ ] PR merged to `main`
- [ ] Issue closed and moved to Done on the board

**Sprint Review**: At the end of a sprint, the team looks at what was completed and demos anything user-facing. On OIN this is async — a comment on the sprint milestone summarising what shipped.

**Retrospective**: A candid look at what went well and what to improve. On OIN this is a Discussion thread opened after each sprint: "What slowed you down? What would you do differently?"

---

## How OIN adapts Scrum for async open source

Traditional Scrum assumes a co-located or synchronous team. We adapt it:

| Traditional Scrum | OIN adaptation |
|---|---|
| Daily standup | Async status update — comment on your issue when you're blocked, when you finish, or when your plan changes |
| Sprint planning meeting | Maintainers open the new sprint milestone; contributors claim issues by commenting |
| Story points / velocity | Issue labels (`complexity:small`, `complexity:medium`, `complexity:large`) instead of numeric points |
| Scrum Master | Rotating maintainer responsibility — not a permanent role |
| Backlog grooming session | PM contributors clean up issues asynchronously and tag them `ready` |

**The most important async norm**: If you pick up an issue and then get stuck or can't finish it, say so in the issue. Don't go silent. Silence is the biggest blocker in an async team.

---

## GitHub Projects: the OIN board

The project board is at `github.com/Open-IN/OIN/projects`. It has five columns:

```
Backlog → Ready → In Progress → In Review → Done
```

| Column | What it means | Who moves cards here |
|---|---|---|
| **Backlog** | Idea or request — not yet scoped or prioritised | Anyone can add |
| **Ready** | Scoped, has acceptance criteria, available to claim | PM / maintainer |
| **In Progress** | Assigned and being actively worked on | Contributor (when they start) |
| **In Review** | PR is open and awaiting review | Contributor (when PR is opened) |
| **Done** | Merged and closed | Automated (when PR merges) |

**Your responsibility**: Move your own cards. When you start working, move to In Progress. When your PR is open, move to In Review. Maintainers should not have to track you down.

---

## GitHub Issues: the building blocks

Every item on the board is a GitHub Issue. Issues are the atomic unit of work on OIN.

### Anatomy of a good issue

```
Title: [Component] Imperative verb + object
       e.g. "Add loading state to task generation button"

Body:
## Problem
What is broken or missing? Be specific.

## Why this matters
Who is affected and how often?

## Acceptance criteria
- [ ] Criterion 1 — testable, binary (pass/fail)
- [ ] Criterion 2
- [ ] Criterion 3

## Out of scope
What this issue does NOT cover.
```

### Labels used on OIN

**Department labels** (what track owns this):
`fe` · `be` · `ai-engineering` · `devops` · `design` · `product` · `qa` · `marketing` · `docs`

**Difficulty labels**:
`good first issue` · `complexity:small` · `complexity:medium` · `complexity:large`

**Status labels**:
`blocked` · `needs-spec` · `ready` · `wont-fix`

**Type labels**:
`bug` · `feature` · `refactor` · `test` · `chore`

### How to claim an issue

1. Find an issue labelled `good first issue` or `ready` in your track
2. Comment: "I'd like to work on this" or "Claiming this"
3. A maintainer will assign it to you within 24 hours
4. Do not start work until you are assigned

---

## Milestones

Milestones group issues into a sprint or a release. On the OIN board:

- `Sprint N` milestones track iteration-level commitments
- `v1.0`, `v1.1` etc. milestones track release-level commitments

When you pick up an issue, check if it has a milestone. If it does, that's the deadline. If you can't meet it, say so in the issue immediately.

---

## Writing user stories

A user story is a description of a feature from the perspective of the person who benefits from it.

**Format**: `As a [user type], I want [action] so that [outcome].`

**Good examples**:
- As a learner, I want to see my PR review score so that I know where to improve.
- As a mentor, I want to filter assigned learners by track so that I can manage my review queue.
- As a contributor, I want issues to have clear acceptance criteria so that I know when I'm done.

**Bad examples** (these describe implementation, not user need):
- As a developer, I want to add a `score` column to the database.
- As a user, I want better UX.

User stories belong in the issue body. Acceptance criteria are how you prove the story is done.

---

## Hands-on practice

Before moving to Module 2, do all three:

1. Open the [OIN project board](https://github.com/Open-IN/OIN/projects) and find the current sprint milestone. Identify one issue in each board column.

2. Find a `good first issue` in a track that interests you. Read it fully. Write down (for yourself) what the acceptance criteria mean and how you would know the issue is done.

3. Open a new draft issue (don't submit it yet). Practice writing a problem statement, three testable acceptance criteria, and one "out of scope" item for something small you've noticed on the OIN website.

---

**Next**: [Module 2 — Git & GitHub](git-github.md)
