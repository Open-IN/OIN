# QA Resources

Setup guides and references for QA contributors.

---

## Local Setup

You need the full local stack running to test end-to-end. See the [Getting Started](../../README.md#getting-started-local-dev) section in the README.

For unit and integration tests only, each service can run independently:

```bash
# Backend unit tests (no Docker needed)
cd src/backend && dotnet test --filter "Category=Unit"

# Backend integration tests (Docker required for Testcontainers)
cd src/backend && dotnet test --filter "Category=Integration"

# Frontend tests
cd src/frontend && npm test

# Sidecar tests
cd sidecar && pytest
```

---

## Test Suite Overview

| Service | Framework | Test location | Coverage target |
|---|---|---|---|
| Backend API | xUnit + Testcontainers | `tests/backend/` + `src/backend/**/*.Tests/` | 80% |
| MCP Server | xUnit | `tests/mcp/` | 80% |
| AI Sidecar | pytest | `sidecar/tests/` | 70% |
| Frontend (app) | Jest + React Testing Library | `src/frontend/**/*.test.tsx` | Key flows |
| Marketing site | Jest | `src/web/**/*.test.tsx` | Key flows |
| E2E | Playwright | `tests/e2e/` (to be built) | Critical paths |

---

## Writing Tests

### Backend (xUnit)

```csharp
public class TaskGenerationServiceTests
{
    [Fact]
    public async Task GenerateTask_ShouldCreateIssue_WhenStudentIsEligible()
    {
        // Arrange
        var aiClient = Substitute.For<IAiClient>();
        var mcpClient = Substitute.For<IMcpClient>();
        var service = new TaskGenerationService(aiClient, mcpClient, ...);

        // Act
        var result = await service.GenerateTaskAsync(studentId: "student-1");

        // Assert
        await mcpClient.Received(1).CreateIssueAsync(Arg.Any<CreateIssueRequest>());
        result.Should().NotBeNull();
    }
}
```

Use NSubstitute for mocking. Use FluentAssertions for readable assertions.

### Sidecar (pytest)

```python
import pytest
from unittest.mock import AsyncMock, patch

@pytest.mark.asyncio
async def test_docker_build_retries_on_failure():
    with patch("tools.docker_tools.docker_client") as mock_client:
        mock_client.containers.run = AsyncMock(side_effect=[Exception("timeout"), "container-id"])
        result = await docker_build_tool(app_name="test-app", workspace="/tmp/test")
    assert result["status"] == "success"
```

### Frontend (Jest + React Testing Library)

```typescript
import { render, screen } from '@testing-library/react';
import { TaskCard } from './TaskCard';

test('shows loading skeleton while task is fetching', () => {
  render(<TaskCard isLoading={true} task={null} />);
  expect(screen.getByTestId('task-skeleton')).toBeInTheDocument();
});
```

### E2E (Playwright)

```typescript
import { test, expect } from '@playwright/test';

test('learner can view their assigned task', async ({ page }) => {
  await page.goto('/login');
  // ... Keycloak login flow
  await expect(page.getByTestId('task-card')).toBeVisible();
  await page.getByTestId('open-task-button').click();
  await expect(page).toHaveURL(/\/tasks\//);
});
```

Always use `data-testid` attributes. Never select by CSS class or visible text — they change; test IDs are stable.

---

## Bug Reporting Standards

A bug report that an engineer can act on immediately has:

1. **One clear title** — `[Service] What breaks, under what condition`
2. **Steps to reproduce** — numbered, specific, reproducible by a stranger
3. **Expected vs. actual** — two separate, concrete statements
4. **Frequency** — always / sometimes (and what triggers it) / once
5. **Environment** — browser, OS, local / staging / production
6. **Evidence** — screenshot, screen recording, browser console output, server logs

Label with `bug` + the relevant service label (`fe`, `be`, `ai-engineering`, etc.).

---

## Test Planning

Before a feature ships, a test plan must exist. Minimal format:

```
Feature: [name]
Linked spec: [issue #]

Happy paths:
  - [ ] [user does X] → [expected outcome]

Error paths:
  - [ ] [user provides invalid input] → [expected error message / behaviour]

Edge cases:
  - [ ] [boundary condition] → [expected outcome]

Out of scope (won't test at this level):
  - [things tested at a lower level, or deferred]
```

---

## Useful Tools

- [Playwright](https://playwright.dev/docs/intro) — E2E test framework
- [Postman](https://www.postman.com/) / [Bruno](https://www.usebruno.com/) — API testing
- [axe DevTools](https://www.deque.com/axe/devtools/) — accessibility testing
- [FluentAssertions](https://fluentassertions.com/) — .NET assertion library
- [NSubstitute](https://nsubstitute.github.io/) — .NET mocking library
- [React Testing Library](https://testing-library.com/docs/react-testing-library/intro/) — component testing
- [Chromatic](https://www.chromatic.com/) — visual regression testing (for UI components)
- [Grafana k6](https://k6.io/) — load testing for the API and sidecar endpoints
