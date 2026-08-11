# QA Learning Track

**Codebase areas**: `tests/` · `.github/workflows/` · all service test suites · Playwright E2E

**Stack**: xUnit · Jest · pytest · Playwright · Testcontainers · Postman / Bruno

---

## Prerequisites

- Ability to follow a user flow methodically and notice what breaks
- Basic understanding of what an HTTP request/response is
- No prior programming experience required at beginner level — you'll learn through the codebase

Resources to fill gaps: [resources/qa/README.md](../../resources/qa/README.md)

---

## What QA Does on OIN

QA contributors own confidence that the platform works — for learners, for mentors, and for contributors. This means:

- Writing test cases before bugs are found, not after
- Raising well-formed bug reports that engineers can act on immediately
- Reviewing PRs for missing test coverage
- Building and maintaining the E2E test suite
- Owning the definition of "done" on any shipped feature

QA is not a gatekeeper. It's a quality amplifier.

---

## Beginner

**Goal**: Understand the testing landscape. Write a well-formed bug report. Add a unit test.

**Typical contributions**:
- Manually test a recently merged feature and write a structured bug report for any issues found
- Add a missing unit test to a service that has low coverage (backend: xUnit; sidecar: pytest; frontend: Jest)
- Write test cases (plain English, not code) for an upcoming feature from its acceptance criteria
- Verify that a `good first issue` fix actually resolves the reported problem before the PR is merged

**What makes a good bug report**:
```
Title:        [Component] Short description — e.g. "[Dashboard] Progress bar shows 0% after task completion"
Environment:  Browser, OS, local/staging/production
Steps to reproduce:
  1. Log in as a student
  2. Complete a task and merge the PR
  3. Navigate to the dashboard
Expected:     Progress bar reflects the completed task
Actual:       Progress bar shows 0%
Frequency:    Always / Sometimes / Once
Attachments:  Screenshot, screen recording, browser console errors
```

**Checklist before your first PR**:
- [ ] Test is isolated — it does not depend on another test running first
- [ ] Test name describes the scenario: `ShouldReturn404_WhenStudentNotFound`
- [ ] Test covers both the happy path and at least one error path
- [ ] New test does not lower overall coverage below the target

---

## Intermediate

**Goal**: Write integration tests and E2E tests. Own test coverage for a feature.

**Typical contributions**:
- Write integration tests for a backend endpoint using Testcontainers (real Postgres, no mocks)
- Write a Playwright E2E test for a critical learner flow (e.g. login → receive task → open task)
- Add API contract tests for the MCP server's tool endpoints using Postman / Bruno
- Audit a service's test suite and open issues for every gap you find
- Write a test plan for an upcoming feature and get it reviewed before implementation starts

**Integration test pattern (backend)**:
```csharp
public class TaskGenerationTests : IClassFixture<IntegrationTestFixture>
{
    // Fixture starts Postgres via Testcontainers and runs migrations
    // Hit the API layer directly — real DB, no mocks for persistence
    // Mock only external services (IAiClient, IMcpClient) via DI override
}
```

**E2E test pattern (Playwright)**:
```typescript
test('student receives and opens their first task', async ({ page }) => {
  await page.goto('/login');
  await page.fill('[data-testid="email"]', 'student@test.oin.ng');
  // ... complete the Keycloak login flow
  await expect(page.locator('[data-testid="task-card"]')).toBeVisible();
  await page.click('[data-testid="open-task-button"]');
  await expect(page).toHaveURL(/\/tasks\//);
});
```

**Checklist**:
- [ ] Integration test uses Testcontainers — no in-memory database
- [ ] E2E test uses `data-testid` attributes — never CSS selectors or text content
- [ ] Test is deterministic: if it fails, it fails the same way every time
- [ ] Test added to the relevant CI workflow so it runs on every PR

---

## Advanced

**Goal**: Own the test strategy. Build the E2E suite. Define quality gates.

**Typical contributions**:
- Design and implement the full Playwright E2E suite covering all critical learner flows
- Define quality gates: minimum coverage thresholds, required E2E tests before a release
- Set up visual regression testing for UI components (e.g. Chromatic or Playwright screenshots)
- Implement load testing for the app generation endpoint (how many concurrent builds before degradation?)
- Write the QA runbook: what to test manually on every release, who is responsible, how to roll back
- Own the flaky test dashboard — identify, quarantine, and fix non-deterministic tests

**Test pyramid for OIN**:
```
                  /\
                 /E2E\          ← Playwright: critical user journeys only (slow, fragile)
                /------\
               / Integ  \       ← Testcontainers + Playwright API: service boundaries
              /----------\
             /    Unit    \     ← xUnit / Jest / pytest: business logic (fast, cheap)
            /--------------\
```

More unit tests than integration; more integration than E2E. If a behaviour can be tested at a lower level, test it there.

**Expectations at this level**:
- You review PRs and block merge if coverage drops or a critical path has no E2E coverage
- You write post-mortems when a bug reaches production and propose test improvements
- You own the CI test pipeline — you know why each step exists and what it catches

---

## Label

All QA issues are labelled `qa`. Filter: [`is:open label:qa`](https://github.com/Open-IN/OIN/issues?q=is%3Aopen+label%3Aqa)
