# 📚 Technical Documentation - AI-Powered Learning Platform

> **Learn by Building the Platform Itself**
> An open-source educational system where students learn software engineering by contributing to a real production codebase, guided by AI-generated tasks delivered as GitHub issues.

---

## 📖 Table of Contents

- [Project Overview](#-project-overview)
- [Vision & Core Concept](#-vision--core-concept)
- [System Architecture](#-system-architecture)
- [Service Breakdown](#-service-breakdown)
- [User Stories & Use Cases](#-user-stories--use-cases)
- [AI Agent Flow](#-ai-agent-flow)
- [Data Flow](#-data-flow)
- [CI/CD Pipeline](#-cicd-pipeline)
- [GitHub Workflow](#-github-workflow)
- [API Contract Summary](#-api-contract-summary)
- [Tech Stack](#-tech-stack)
- [SOLID Principles Enforcement](#-solid-principles-enforcement)
- [Security Model](#-security-model)
- [Contributing Guide Summary](#-contributing-guide-summary)
- [Environment Variables Reference](#-environment-variables-reference)

---

## 🎯 Project Overview

This platform combines education with real-world software engineering by creating a **recursive learning environment**: students learn to build software by building the very platform that teaches them.

**Key Innovation**: AI-driven autonomous learning loop where:
- The AI (Google Gemini) acts as the teacher
- GitHub acts as the classroom
- GitHub Issues are the assignments
- Pull Requests are the assessments
- The production codebase is the curriculum

Students progress through modules by completing real tasks that improve the platform itself. When a student closes an issue via a merged PR, the AI automatically generates the next appropriately-scoped task, creating a fully autonomous learning experience with human maintainer oversight.

---

## 🚀 Vision & Core Concept

### The Learning Model

> **Students learn by doing on a real codebase.**
> **The AI is the teacher. GitHub is the classroom. PRs are the assessments.**

### How It Works

1. **Student registers** → receives first AI-generated GitHub issue
2. **Student creates branch** → implements solution → opens PR
3. **CI runs automatically** → tests execute → AI reviews code
4. **Maintainer approves** → PR merges → issue closes
5. **GitHub webhook fires** → AI generates next task → new issue assigned
6. **Loop continues** → student progresses through modules autonomously

### Value Propositions

- **Real-world experience**: Students contribute to production code from day one
- **Personalized learning**: AI adapts task difficulty based on student progress, personality assessment, and skill level
- **Immediate feedback**: Automated testing and AI code review on every PR
- **Portfolio building**: All work is open-source and visible on GitHub
- **Scalable education**: One maintainer can oversee hundreds of students
- **Self-paced**: Students work at their own speed with continuous task generation
- **Customized curriculum**: Students can upload their own course materials for personalized learning paths
- **Multi-modal assessment**: AI evaluates students through PRs, UI interactions, and personality profiling

---

## 🏗️ System Architecture

### High-Level Architecture Diagram

```mermaid
graph TB
    subgraph "Frontend Layer"
        UI[Next.js App<br/>TypeScript + App Router]
        Monaco[Monaco Editor<br/>In-Browser IDE]
    end

    subgraph "Authentication Layer"
        Auth[Java Auth Service<br/>Spring Boot + JWT]
        AuthDB[(PostgreSQL<br/>Users & Sessions)]
    end

    subgraph "Core Backend Layer"
        API[.NET Web API<br/>ASP.NET Core 8]
    end

    subgraph "MCP Layer"
        MCP[MCP Server<br/>.NET Service]
        MCPTools[Tool Endpoints<br/>GitHub Operations]
    end

    subgraph "Application Layer"
        StudentSvc[Student Service]
        TaskSvc[Task Service]
        ProgressSvc[Progress Service]
        WebhookSvc[Webhook Service]
    end

    subgraph "Infrastructure Layer"
        DB[(PostgreSQL<br/>Main Database)]
        Vector[(Qdrant<br/>Vector Store<br/>Curriculum + Personality)]
        GitHub[GitHub API<br/>Octokit Client]
        Gemini[Google Gemini<br/>2.5 Flash]
    end

    subgraph "GitHub Platform"
        Repo[Repository<br/>Issues & PRs]
        Actions[GitHub Actions<br/>CI/CD Pipelines]
        Webhooks[GitHub Webhooks]
    end

    UI -->|HTTP + JWT| API
    Monaco -->|HTTP + JWT| API
    UI -->|Login/Register| Auth
    Auth -->|Store| AuthDB
    Auth -->|Issue JWT| UI

    API -->|Validate JWT| Auth
    API -->|Route to| StudentSvc
    API -->|Route to| TaskSvc
    API -->|Route to| ProgressSvc
    API -->|Receive Events| WebhookSvc

    StudentSvc -->|Read/Write| DB
    TaskSvc -->|Call MCP| MCP
    ProgressSvc -->|Read/Write| DB
    WebhookSvc -->|Trigger| TaskSvc

    MCP -->|Expose Tools| MCPTools
    MCPTools -->|Create Issues| GitHub
    MCPTools -->|Post Comments| GitHub
    MCPTools -->|Manage PRs| GitHub
    MCP -->|Query Progress| DB
    MCP -->|RAG Context| Vector

    Gemini -->|Tool Calling Protocol| MCP
    API -->|Orchestrate| Gemini

    Repo -->|Trigger| Actions
    Repo -->|Fire Events| Webhooks
    Webhooks -->|POST| WebhookSvc
    Actions -->|Call API| API

    style Gemini fill:#4285f4,color:#fff
    style Auth fill:#22863a,color:#fff
    style API fill:#512bd4,color:#fff
    style MCP fill:#ff6b6b,color:#fff
    style UI fill:#000,color:#fff
```

### Architecture Principles

- **Separation of Concerns**: Authentication, business logic, AI operations, and GitHub integrations are fully decoupled
- **Clean Architecture**: .NET backend follows strict layering (Api → Application → Domain → Infrastructure)
- **MCP as Separate Service**: GitHub operations isolated in dedicated MCP server for security and scalability
- **Zero Secrets in AI**: Gemini never receives credentials; all tool execution happens in trusted MCP server
- **Stateless Communication**: JWT tokens for auth, no session state in backend
- **Event-Driven Task Generation**: GitHub webhooks trigger autonomous task assignment

---

## 🔧 Service Breakdown

### 1. Java Auth Service

**Technology**: Spring Boot 3.x, Java 21, Spring Security

**Responsibilities**:
- User registration and account management
- Login authentication with password hashing (bcrypt)
- JWT token issuance and refresh
- Session management (optional refresh tokens)
- User profile CRUD operations

**Communication**:
- Exposes REST API for registration/login
- Issues JWT tokens with claims: `sub` (user ID), `email`, `role`, `exp`
- .NET backend validates tokens via JWT middleware (never calls auth service during request)

**Data Store**: PostgreSQL (users, credentials, refresh tokens)

**Endpoints**:
- `POST /api/auth/register` → Create account
- `POST /api/auth/login` → Issue JWT
- `POST /api/auth/refresh` → Renew token
- `GET /api/auth/profile` → Get user info

---

### 2. .NET Web API Backend (Core Service)

**Technology**: ASP.NET Core 8, C# 12, EF Core 8

**Architecture Layers**:

**Api Layer**:
- Controllers (HTTP handling only)
- Middleware (JWT validation, exception handling, logging)
- Dependency injection registration

**Application Layer**:
- Service interfaces: `IStudentProgressService`, `ITaskGenerationService`, `IGitHubWebhookService`
- Command/Query handlers (optional CQRS)
- Business logic orchestration
- Zero infrastructure references

**Domain Layer**:
- Entities: `Student`, `Module`, `Task`, `ProgressRecord`
- Value objects: `GitHubUsername`, `ModuleLevel`, `TaskDifficulty`
- Domain events: `TaskCompleted`, `ModuleAdvanced`
- Business rules and invariants

**Infrastructure Layer**:
- EF Core DbContext and repositories
- Gemini client (`IGeminiClient` implementation)
- Qdrant vector store client (`IVectorStoreService`)
- External service integrations

**Responsibilities**:
- Orchestrate all AI interactions with Gemini
- Manage student progress, module tracking, task history
- Receive and process GitHub webhook events
- Retrieve RAG context from vector store
- Enforce SOLID principles across all layers
- **Delegate GitHub operations to MCP server**

**Communication**:
- Accepts HTTP requests with JWT bearer tokens
- Validates tokens via ASP.NET Core JWT middleware
- Calls MCP server for GitHub operations
- Calls Gemini API with tool calling protocol
- Queries vector store for curriculum context

**Data Store**: PostgreSQL (students, modules, progress, tasks, audit logs)

---

### 3. MCP Server (GitHub Operations Service)

**Technology**: ASP.NET Core 8, C# 12, Octokit.NET

**Purpose**: Separate service implementing Model Context Protocol (MCP) for GitHub operations

**Architecture**:

**Controllers**:
- `McpToolsController`: Exposes MCP-compatible tool endpoints
- Health check and metrics endpoints

**Services**:
- `GitHubService`: Wraps Octokit.NET for GitHub API operations
- `ToolExecutionService`: Validates and executes tool calls from Gemini

**GitHub Operations via Octokit.NET**:
- Create issues with labels, assignees, milestones
- Post comments on issues and PRs
- Retrieve PR diffs and file contents
- Manage labels and milestones
- Search issues and PRs

**Responsibilities**:
- Expose MCP-compatible tool endpoints for Gemini
- Execute all GitHub API operations using GitHub App token
- Validate tool call requests from .NET backend
- Log all GitHub operations for audit trail
- Handle GitHub API rate limiting and retries

**Security**:
- **Internal service only**: Not publicly routable (behind firewall/VPN)
- GitHub App token stored in environment variables
- All requests require service-to-service authentication token
- Validates that tool calls originate from trusted .NET backend

**Available Tools**:

| Tool Name | Endpoint | Description | GitHub API |
|-----------|----------|-------------|-----------|
| `create_github_issue` | `POST /mcp/tools/create-issue` | Create and assign issue | `POST /repos/{owner}/{repo}/issues` |
| `add_github_comment` | `POST /mcp/tools/add-comment` | Comment on issue/PR | `POST /repos/{owner}/{repo}/issues/{number}/comments` |
| `get_pr_diff` | `POST /mcp/tools/get-pr-diff` | Retrieve PR file changes | `GET /repos/{owner}/{repo}/pulls/{number}/files` |
| `update_issue_labels` | `POST /mcp/tools/update-labels` | Add/remove labels | `PATCH /repos/{owner}/{repo}/issues/{number}` |
| `close_issue` | `POST /mcp/tools/close-issue` | Close issue | `PATCH /repos/{owner}/{repo}/issues/{number}` |

**Communication Flow**:
1. Gemini (via .NET backend) requests tool execution
2. .NET backend forwards request to MCP server with service token
3. MCP server validates request authenticity
4. MCP server executes GitHub operation via Octokit.NET
5. MCP server returns result to .NET backend
6. .NET backend forwards result to Gemini

**Data Store**: None (stateless service, uses GitHub as source of truth)

**Environment Variables**:
```bash
GITHUB_APP_ID=123456
GITHUB_APP_PRIVATE_KEY=-----BEGIN RSA PRIVATE KEY-----\n...
GITHUB_APP_INSTALLATION_ID=78901234
GITHUB_REPO_OWNER=your-org
GITHUB_REPO_NAME=ai-learning-platform
SERVICE_AUTH_TOKEN=shared-secret-with-dotnet-backend
MCP_PORT=5001
```

---

### 4. Next.js Frontend

**Technology**: Next.js 14 App Router, TypeScript, React 18, TailwindCSS

**Features**:
- Student dashboard showing current module, progress percentage, completed tasks
- GitHub issue viewer displaying assigned tasks with labels and descriptions
- PR status tracker with CI check results and review status
- Integrated Monaco code editor for in-browser coding exercises
- AI chat interface for free-form questions and hints
- Authentication UI (login, register, profile)
- Personality assessment interface with interactive questionnaires
- Skill profiling dashboard showing strength areas and improvement opportunities
- Learning material upload interface (PDF, Markdown, code snippets, video links)
- UI interaction tracking for behavioral skill assessment
- Personalized learning preferences configuration

**Communication**:
- Calls .NET backend API via `fetch` with JWT in `Authorization` header
- Calls Java auth service for login/register
- Stores JWT in `httpOnly` cookie or `localStorage` (configurable)
- Server-side rendering for dashboard pages (improved performance)
- Client-side rendering for interactive editor and chat

**Routing**:
- `/` → Landing page
- `/login` → Authentication
- `/dashboard` → Student progress overview
- `/tasks` → Assigned GitHub issues
- `/editor` → In-browser code workspace
- `/chat` → AI assistant
- `/profile` → Student profile with personality and skills
- `/materials` → Upload and manage custom learning materials
- `/assessment` → Initial personality and skill assessment

---

### 5. Google Gemini (AI Layer)

**Model**: Gemini 2.5 Flash (free tier for development, paid for production)

**Integration Method**: Tool calling (function calling) via MCP protocol

**Available Tools** (exposed by MCP server):

| Tool Name | Description | Parameters |
|-----------|-------------|------------|
| `get_student_progress` | Retrieve student's current module, level, completed tasks | `student_id: string` |
| `get_student_personality` | Retrieve student's personality profile and learning preferences | `student_id: string` |
| `get_student_skills` | Retrieve student's skill assessment and proficiency levels | `student_id: string` |
| `list_students_by_module` | Get all students in a specific module | `module_name: string` |
| `create_github_issue` | Create and assign a learning task issue | `title: string, body: string, assignee: string, labels: string[], milestone: string` |
| `add_github_comment` | Post a comment on an issue or PR | `issue_number: int, comment: string` |
| `get_curriculum_context` | Query vector store for module content | `module_name: string, student_level: string` |
| `get_student_materials` | Query vector store for student's uploaded learning materials | `student_id: string, topic: string` |
| `get_pr_diff` | Retrieve PR file changes for code review | `pr_number: int` |

**Workflow**:
1. .NET backend sends prompt with tool definitions
2. Gemini analyzes student context and decides which tools to call
3. Gemini returns tool call requests (JSON)
4. .NET backend forwards GitHub tool calls to MCP server
5. MCP server executes tools via Octokit.NET
6. Results flow back: MCP → .NET → Gemini
7. Gemini generates final response (task description, code review feedback)

**Security**:
- Gemini never receives secrets (API keys, tokens, connection strings)
- All tool execution happens in MCP server
- Tool calls logged with trace ID for audit trail
- Rate limiting on AI endpoints to prevent abuse

---

### 6. GitHub (Repository & Task Management)

**Repository Structure**: Single shared public open-source repository

**Branch Strategy**:
- `main` → Production releases (protected)
- `develop` → Integration branch (protected)
- `feature/issue-{number}-{description}` → Student work branches

**Issue Management**:
- Issues represent learning tasks assigned to students
- Labels: module (e.g., `module:dotnet-basics`), difficulty (e.g., `difficulty:intermediate`), language (e.g., `lang:csharp`)
- Assignee: Student's GitHub username
- Milestone: Current module name
- Body: Markdown with acceptance criteria, hints, resources

**Pull Requests**:
- Title format: `feat: implement JWT validation #42`
- Body must include: `Closes #{issue_number}`
- Target branch: `develop` (students), `main` (maintainers)
- Branch protection: CI must pass, 1 approval required

**GitHub App**:
- Token type: GitHub App installation token (not personal access token)
- Permissions: Issues (R/W), Pull Requests (R/W), Contents (R), Webhooks (R)
- Webhooks: PR opened, issue closed, PR merged
- **Token stored only in MCP server** (never in .NET backend)

---

### 7. Vector Store (RAG)

**Technology**: Qdrant (or pgvector for early stage)

**Purpose**: Store and retrieve curriculum content for context-aware task generation

**Data Stored**:
- Curriculum module descriptions (embedded)
- Task templates by difficulty level (embedded)
- Concept explanations and code examples (embedded)
- Learning objectives and acceptance criteria patterns (embedded)
- Student personality profiles (vectorized)
- Student skill assessments (vectorized)
- Custom student-uploaded course materials (embedded)

**Query Flow**:
1. Student's current module, level, personality, and skills retrieved from DB
2. Student's uploaded materials retrieved from vector store (if any)
3. Vector search executed with query: `"Generate task for {module} at {level} for {personality_type} learner"`
4. Top 5 most relevant chunks retrieved (from curriculum + student materials)
5. Chunks injected into Gemini prompt as RAG context with personality profile
6. Gemini generates personalized task aligned with curriculum, student preferences, and learning style

**Embedding Model**: `text-embedding-004` (Google) or `all-MiniLM-L6-v2` (open-source)

---

### 8. Database (PostgreSQL)

**Schema Overview**:

**Students Table**:
- `id` (UUID, PK)
- `github_username` (string, unique)
- `email` (string, unique)
- `current_module_id` (FK)
- `level` (enum: beginner, intermediate, advanced)
- `personality_vector_id` (string, references Qdrant)
- `skill_vector_id` (string, references Qdrant)
- `learning_preferences` (JSONB: pace, style, preferred topics)
- `created_at`, `updated_at`

**Modules Table**:
- `id` (UUID, PK)
- `name` (string, unique)
- `description` (text)
- `order` (int)
- `prerequisites` (JSON array of module IDs)

**Tasks Table**:
- `id` (UUID, PK)
- `student_id` (FK)
- `github_issue_number` (int, unique)
- `title` (string)
- `status` (enum: assigned, in_progress, completed)
- `difficulty` (enum)
- `assigned_at`, `completed_at`

**ProgressRecords Table**:
- `id` (UUID, PK)
- `student_id` (FK)
- `module_id` (FK)
- `tasks_completed` (int)
- `total_tasks` (int)
- `started_at`, `completed_at`

**AuditLogs Table**:
- `id` (UUID, PK)
- `trace_id` (string)
- `action` (string: "task_generated", "pr_reviewed", "github_operation", "personality_assessed", "material_uploaded")
- `actor` (string: "gemini", "maintainer", "student", "mcp_server")
- `payload` (JSONB)
- `created_at`

**StudentMaterials Table**:
- `id` (UUID, PK)
- `student_id` (FK)
- `title` (string)
- `content` (text)
- `content_type` (enum: pdf, markdown, video_link, code_snippet)
- `vector_id` (string, references Qdrant)
- `uploaded_at`, `updated_at`

**PersonalityAssessments Table**:
- `id` (UUID, PK)
- `student_id` (FK)
- `assessment_type` (enum: initial_survey, behavioral_analysis, ui_interaction)
- `raw_data` (JSONB)
- `personality_traits` (JSONB: learning_style, pace_preference, collaboration_preference)
- `assessed_at`

---

## 👥 User Stories & Use Cases

### UML Use Case Diagram

```mermaid
graph TB
    subgraph "Actors"
        Student((Student))
        Maintainer((Maintainer))
        AI((AI Agent<br/>Gemini))
        GHA((GitHub<br/>Actions))
        MCP((MCP<br/>Server))
    end

    subgraph "Use Cases"
        UC1[Receive AI-Generated<br/>Learning Task]
        UC2[Complete Task via PR]
        UC3[Get Automated CI Feedback]
        UC4[Receive AI Code Review]
        UC5[Get Next Task<br/>Auto-Assigned]
        UC6[Trigger Bulk Task<br/>Generation]
        UC7[Review and Approve PR]
        UC8[Use In-Browser<br/>Code Editor]
        UC9[Ask AI Questions<br/>in Chat]
        UC10[View Audit Trail<br/>of AI Actions]
        UC11[Enforce Branch<br/>Protection Rules]
        UC12[Run CI Pipeline]
        UC13[Execute GitHub<br/>Operations]
    end

    Student -->|assigned by AI| UC1
    Student -->|creates| UC2
    Student -->|receives| UC3
    Student -->|receives| UC4
    Student -->|automatically gets| UC5
    Student -->|codes in| UC8
    Student -->|interacts with| UC9

    Maintainer -->|initiates| UC6
    Maintainer -->|performs| UC7
    Maintainer -->|reviews| UC10
    Maintainer -->|configures| UC11

    AI -->|generates| UC1
    AI -->|posts| UC4
    AI -->|triggers| UC5
    AI -->|creates issues for| UC6
    AI -->|delegates to| MCP

    MCP -->|executes| UC13
    MCP -->|creates issues| UC1
    MCP -->|posts comments| UC4

    GHA -->|executes| UC3
    GHA -->|triggers| UC4
    GHA -->|runs| UC12

    UC2 -->|triggers| UC3
    UC3 -->|triggers| UC4
    UC7 -->|closes issue| UC5
    UC12 -->|enforces| UC11
    UC1 -->|via| UC13
    UC4 -->|via| UC13

    style Student fill:#4285f4,color:#fff
    style Maintainer fill:#34a853,color:#fff
    style AI fill:#ea4335,color:#fff
    style GHA fill:#fbbc04,color:#000
    style MCP fill:#ff6b6b,color:#fff
```

### Key User Stories

#### Student Stories

1. **As a student**, I want to receive a GitHub issue with a clearly scoped learning task so I know exactly what to build next.
   - **Acceptance**: Issue contains title, description, acceptance criteria, hints, and resource links

2. **As a student**, I want CI to automatically run my tests when I open a PR so I get immediate feedback on correctness.
   - **Acceptance**: GitHub Actions executes within 5 minutes of PR creation and posts status

3. **As a student**, I want Gemini to review my PR and post comments so I get AI feedback before human review.
   - **Acceptance**: AI review posted within 10 minutes, highlights issues and suggests improvements

4. **As a student**, I want my next task automatically assigned when I close an issue so I never have to wait for a teacher.
   - **Acceptance**: New issue created and assigned within 2 minutes of PR merge

5. **As a student**, I want an in-browser code editor with AI assistance so I can experiment without leaving the platform.
   - **Acceptance**: Monaco editor loads in <3s, AI autocomplete works, code runs in sandbox

6. **As a student**, I want to ask free-form questions to the AI chat so I can get unstuck without opening an issue.
   - **Acceptance**: Chat responds in <5s, provides code examples, links to relevant docs

7. **As a student**, I want to upload my own learning materials so the AI can create tasks based on my preferred resources.
   - **Acceptance**: File upload successful, material vectorized within 5 minutes, AI incorporates in next task

8. **As a student**, I want the AI to understand my learning style and personality so tasks match how I learn best.
   - **Acceptance**: Initial personality assessment completed, traits captured, task difficulty and style adapt accordingly

9. **As a student**, I want my progress tracked through both code contributions and UI interactions so the AI has a complete picture of my skills.
   - **Acceptance**: UI interactions logged, skill assessments updated after each session, reflected in next task

#### Maintainer Stories

10. **As a maintainer**, I want to trigger bulk task generation for all students in a module so I can run cohort-style learning sessions.
    - **Acceptance**: Single API call generates tasks for all students in specified module

11. **As a maintainer**, I want all PRs to require passing CI and one approval so code quality is enforced automatically.
    - **Acceptance**: Branch protection blocks merge if CI fails or no approval exists

12. **As a maintainer**, I want all AI actions logged with audit trails so I can review what the AI did and why.
    - **Acceptance**: Every Gemini tool call logged with trace ID, timestamp, input/output

13. **As a maintainer**, I want to manually assign tasks to students so I can provide custom learning paths.
    - **Acceptance**: Web UI allows creating custom issue with student assignee

14. **As a maintainer**, I want to view student personality profiles and skill assessments to understand how to support them better.
    - **Acceptance**: Dashboard shows personality traits, skill levels, learning preferences for each student

---

## 🤖 AI Agent Flow

### AI Task Generation Sequence

```mermaid
sequenceDiagram
    autonumber
    participant M as Maintainer/System
    participant API as .NET Backend
    participant DB as PostgreSQL
    participant VS as Vector Store
    participant Gemini as Gemini 2.5 Flash
    participant MCP as MCP Server
    participant GH as GitHub API
    participant Student as Student

    M->>API: POST /api/tasks/generate<br/>{student_id}
    activate API

    API->>DB: SELECT student, module, level, personality, skills
    DB-->>API: Student profile with personality & skills

    API->>VS: Vector search:<br/>"Generate task for {module} {level}<br/>personality: {traits}<br/>student materials included"
    VS-->>API: Top 5 curriculum chunks<br/>+ student materials (if any)

    API->>Gemini: POST /v1/generateContent<br/>Prompt: student context + chunks<br/>Tools: [get_student_progress, create_github_issue, ...]
    activate Gemini

    Gemini->>Gemini: Analyze context<br/>Decide: need progress data
    Gemini-->>API: Tool call: get_student_progress(student_id)
    deactivate Gemini

    API->>DB: SELECT tasks WHERE student_id
    DB-->>API: Completed tasks list

    API->>Gemini: Tool result: {completed: 15, current_level: "intermediate"}
    activate Gemini

    Gemini->>Gemini: Generate task:<br/>title, body, difficulty
    Gemini-->>API: Tool call: create_github_issue({<br/>title: "Implement repository pattern",<br/>body: "## Objective\n...",<br/>assignee: "student123",<br/>labels: ["module:dotnet", "difficulty:intermediate"]<br/>})
    deactivate Gemini

    API->>MCP: POST /mcp/tools/create-issue<br/>{title, body, assignee, labels}
    activate MCP
    MCP->>GH: POST /repos/{owner}/{repo}/issues<br/>(via Octokit.NET)
    GH-->>MCP: Issue #42 created
    MCP-->>API: {issue_number: 42, url: "..."}
    deactivate MCP

    API->>DB: INSERT INTO tasks<br/>(student_id, github_issue_number, status: "assigned")
    DB-->>API: Task record saved

    API->>DB: INSERT INTO audit_logs<br/>(action: "task_generated", actor: "gemini")

    API-->>M: 201 Created<br/>{issue_number: 42, url: "..."}
    deactivate API

    GH->>Student: Email notification:<br/>"You've been assigned issue #42"

    Student->>GH: View issue #42
```

### AI Code Review Flow

```mermaid
sequenceDiagram
    autonumber
    participant Student
    participant GH as GitHub
    participant Actions as GitHub Actions
    participant API as .NET Backend
    participant Gemini as Gemini 2.5 Flash
    participant MCP as MCP Server

    Student->>GH: Open PR #45<br/>Closes #42
    GH->>Actions: Trigger: ai-code-review.yml

    activate Actions
    Actions->>API: POST /api/ai/review-pr<br/>{pr_number: 45}
    activate API

    API->>MCP: POST /mcp/tools/get-pr-diff<br/>{pr_number: 45}
    activate MCP
    MCP->>GH: GET /repos/{owner}/{repo}/pulls/45/files<br/>(via Octokit.NET)
    GH-->>MCP: Diff content
    MCP-->>API: {files: [...], changes: "..."}
    deactivate MCP

    API->>Gemini: POST /v1/generateContent<br/>Prompt: "Review this code diff:<br/>{diff}<br/>Provide feedback on:<br/>- Code quality<br/>- Test coverage<br/>- SOLID principles"
    activate Gemini

    Gemini->>Gemini: Analyze diff<br/>Check for issues
    Gemini-->>API: Review feedback:<br/>"1. Missing null checks in line 23<br/>2. Consider extracting method at line 45<br/>3. Add unit test for edge case"
    deactivate Gemini

    API->>MCP: POST /mcp/tools/add-comment<br/>{issue_number: 45, comment: feedback}
    activate MCP
    MCP->>GH: POST /repos/{owner}/{repo}/issues/45/comments<br/>(via Octokit.NET)
    GH-->>MCP: Comment posted
    MCP-->>API: Success
    deactivate MCP

    API-->>Actions: 200 OK
    deactivate API
    Actions-->>GH: Workflow completed
    deactivate Actions

    GH->>Student: Email: "AI reviewed your PR"
    Student->>GH: View AI comments<br/>Address feedback
```

---

## 📊 Data Flow

### End-to-End Data Flow Diagram

```mermaid
graph LR
    subgraph "Student Actions"
        S1[Student Registers]
        S2[Student Assigned Issue]
        S3[Student Opens PR]
        S4[Student Receives Feedback]
        S5[PR Merged]
    end

    subgraph "Data Stores"
        AuthDB[(Auth DB<br/>Users)]
        MainDB[(Main DB<br/>Progress)]
        VectorDB[(Vector DB<br/>Curriculum)]
        GitHub[(GitHub<br/>Issues/PRs)]
    end

    subgraph "Processing"
        Auth[Auth Service<br/>JWT]
        Backend[.NET API<br/>Orchestration]
        AI[Gemini<br/>Intelligence]
        MCP[MCP Server<br/>GitHub Ops]
        CI[GitHub Actions<br/>Validation]
    end

    S1 -->|POST /register| Auth
    Auth -->|Store user| AuthDB
    Auth -->|Return JWT| S1

    S1 -->|JWT + Profile| Backend
    Backend -->|Create student| MainDB
    Backend -->|Request task| AI
    AI -->|Query curriculum| VectorDB
    AI -->|create_github_issue tool| MCP
    MCP -->|Octokit.NET| GitHub
    GitHub -->|Assign| S2

    S2 -->|Clone & Code| S3
    S3 -->|Push branch| GitHub
    GitHub -->|Trigger| CI
    CI -->|Run tests| S4
    CI -->|Call AI review| Backend
    Backend -->|get_pr_diff tool| MCP
    MCP -->|Fetch diff| GitHub
    Backend -->|Analyze diff| AI
    AI -->|add_comment tool| MCP
    MCP -->|Post feedback| GitHub
    GitHub -->|Notify| S4

    S4 -->|Update code| S3
    S3 -->|Maintainer approves| S5
    S5 -->|Merge event| Backend
    Backend -->|Update progress| MainDB
    Backend -->|Generate next task| AI
    AI -->|create_github_issue tool| MCP
    MCP -->|Create issue| GitHub
    GitHub -->|Loop to| S2

    style AI fill:#ea4335,color:#fff
    style Auth fill:#34a853,color:#fff
    style Backend fill:#512bd4,color:#fff
    style MCP fill:#ff6b6b,color:#fff
    style CI fill:#fbbc04,color:#000
```

### Data Consistency Rules

- **Student progress** is updated atomically after PR merge (transaction)
- **Task history** is append-only (never deleted, only marked completed)
- **Audit logs** are immutable (JSONB payload, no updates)
- **Vector store** is eventually consistent (updated nightly via batch job)
- **GitHub** is source of truth for issue/PR state (not duplicated in DB)
- **MCP server** is stateless (no database, queries GitHub API for current state)

---

## 🔄 CI/CD Pipeline

### CI/CD Pipeline Flow

```mermaid
flowchart TD
    Start([Student Pushes Code]) --> DetectChange{Which Service<br/>Changed?}

    DetectChange -->|src/backend/**| DotNetPipeline
    DetectChange -->|src/auth/**| JavaPipeline
    DetectChange -->|src/frontend/**| NextPipeline
    DetectChange -->|src/mcp/**| MCPPipeline

    subgraph DotNetPipeline [.NET Backend Pipeline]
        DN1[Setup .NET 8 SDK]
        DN2[Restore NuGet Packages]
        DN3[Build Solution]
        DN4[Run Unit Tests<br/>with Coverage]
        DN5[Run Integration Tests<br/>Testcontainers]
        DN6{All Tests Pass?}
        DN7[Post Coverage Report<br/>to PR]
        DN8[Fail CI Check ❌]

        DN1 --> DN2 --> DN3 --> DN4 --> DN5 --> DN6
        DN6 -->|Yes| DN7
        DN6 -->|No| DN8
    end

    subgraph JavaPipeline [Java Auth Pipeline]
        J1[Setup Java 21]
        J2[Maven Clean Install]
        J3[Run Tests]
        J4{Tests Pass?}
        J5[Success ✅]
        J6[Fail CI Check ❌]

        J1 --> J2 --> J3 --> J4
        J4 -->|Yes| J5
        J4 -->|No| J6
    end

    subgraph NextPipeline [Next.js Frontend Pipeline]
        N1[Setup Node.js 20]
        N2[npm ci]
        N3[TypeScript Check]
        N4[Run Jest Tests]
        N5[Build Production]
        N6{All Checks Pass?}
        N7[Success ✅]
        N8[Fail CI Check ❌]

        N1 --> N2 --> N3 --> N4 --> N5 --> N6
        N6 -->|Yes| N7
        N6 -->|No| N8
    end

    subgraph MCPPipeline [MCP Server Pipeline]
        M1[Setup .NET 8 SDK]
        M2[Restore NuGet Packages]
        M3[Build MCP Service]
        M4[Run MCP Unit Tests]
        M5{Tests Pass?}
        M6[Success ✅]
        M7[Fail CI Check ❌]

        M1 --> M2 --> M3 --> M4 --> M5
        M5 -->|Yes| M6
        M5 -->|No| M7
    end

    DN7 --> AIReview[AI Code Review]
    J5 --> AIReview
    N7 --> AIReview
    M6 --> AIReview

    AIReview --> AR1[Call .NET /api/ai/review-pr]
    AR1 --> AR2[Gemini Analyzes Diff via MCP]
    AR2 --> AR3[MCP Posts Review Comment]
    AR3 --> WaitApproval{Maintainer<br/>Approval?}

    WaitApproval -->|Yes| Merge[Merge to develop]
    WaitApproval -->|No| RequestChanges[Request Changes]
    RequestChanges --> Start

    DN8 --> BlockMerge[Block Merge ❌]
    J6 --> BlockMerge
    N8 --> BlockMerge
    M7 --> BlockMerge
    BlockMerge --> NotifyStudent[Notify Student]
    NotifyStudent --> Start

    Merge --> Webhook[GitHub Webhook Fires]
    Webhook --> NextTask[Generate Next Task]
    NextTask --> End([New Issue Assigned])

    style AIReview fill:#ea4335,color:#fff
    style Merge fill:#34a853,color:#fff
    style BlockMerge fill:#d93025,color:#fff
    style MCPPipeline fill:#ff6b6b,color:#fff
```

### Pipeline Configuration Files

**`.github/workflows/dotnet-backend.yml`**:
```yaml
name: .NET Backend CI
on:
  pull_request:
    paths:
      - 'src/backend/**'
jobs:
  build-test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '8.0.x'
      - run: dotnet restore
      - run: dotnet build --no-restore
      - run: dotnet test --no-build --collect:"XPlat Code Coverage"
      - uses: codecov/codecov-action@v4
```

**`.github/workflows/mcp-server.yml`**:
```yaml
name: MCP Server CI
on:
  pull_request:
    paths:
      - 'src/mcp/**'
jobs:
  build-test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '8.0.x'
      - run: dotnet restore src/mcp
      - run: dotnet build src/mcp --no-restore
      - run: dotnet test src/mcp --no-build
```

**`.github/workflows/ai-code-review.yml`**:
```yaml
name: AI Code Review
on:
  pull_request:
    types: [opened, synchronize]
jobs:
  review:
    runs-on: ubuntu-latest
    steps:
      - name: Call AI Review Endpoint
        run: |
          curl -X POST "${{ secrets.API_URL }}/api/ai/review-pr" \
            -H "Authorization: Bearer ${{ secrets.GITHUB_TOKEN }}" \
            -d '{"pr_number": ${{ github.event.pull_request.number }}}'
```

**`.github/workflows/next-task-assignment.yml`**:
```yaml
name: Next Task Assignment
on:
  pull_request:
    types: [closed]
    branches: [develop]
jobs:
  assign-next:
    if: github.event.pull_request.merged == true
    runs-on: ubuntu-latest
    steps:
      - name: Trigger Next Task
        run: |
          curl -X POST "${{ secrets.API_URL }}/api/tasks/generate-next" \
            -H "Authorization: Bearer ${{ secrets.GITHUB_TOKEN }}" \
            -d '{"pr_number": ${{ github.event.pull_request.number }}}'
```

---

## 🔀 GitHub Workflow

### GitHub Workflow Diagram

```mermaid
gitGraph
    commit id: "Initial commit"
    branch develop
    checkout develop
    commit id: "Setup project structure"

    branch feature/issue-1-auth
    checkout feature/issue-1-auth
    commit id: "Add JWT validation"
    commit id: "Add unit tests"
    checkout develop
    merge feature/issue-1-auth tag: "PR #1 merged"

    branch feature/issue-2-db
    checkout feature/issue-2-db
    commit id: "Setup EF Core"
    commit id: "Add migrations"
    checkout develop
    merge feature/issue-2-db tag: "PR #2 merged"

    branch feature/issue-3-gemini
    checkout feature/issue-3-gemini
    commit id: "Integrate Gemini API"
    commit id: "Add tool calling"
    commit id: "Fix: Handle API errors" tag: "AI review feedback"
    checkout develop
    merge feature/issue-3-gemini tag: "PR #3 merged"

    checkout main
    merge develop tag: "Release v1.0.0"
```

### Branch & PR Conventions

#### Branch Naming

```
feature/issue-{number}-{short-description}
fix/issue-{number}-{short-description}
docs/issue-{number}-{short-description}
refactor/issue-{number}-{short-description}
```

**Examples**:
- `feature/issue-42-implement-jwt-validation`
- `fix/issue-87-resolve-null-reference`
- `docs/issue-15-add-api-documentation`

#### PR Title Format

```
<type>: <description> #<issue-number>
```

**Types**: `feat`, `fix`, `docs`, `refactor`, `test`, `chore`

**Examples**:
- `feat: implement repository pattern #42`
- `fix: resolve null reference in progress tracker #87`
- `docs: add API documentation for task endpoints #15`

#### PR Body Template

```markdown
## Closes
Closes #{issue_number}

## Summary
Brief description of what this PR does.

## Changes
- Added X feature
- Fixed Y bug
- Refactored Z component

## Testing
- [ ] Unit tests added/updated
- [ ] Integration tests pass
- [ ] Manual testing completed

## Screenshots (if applicable)
```

#### Merge Strategy

- **Student PRs**: Merge to `develop` via "Squash and merge"
- **Release PRs**: Merge `develop` to `main` via "Merge commit"
- **Hotfixes**: Create from `main`, merge back to `main` and `develop`

#### Branch Protection Rules

**`main` branch**:
- Require PR before merging
- Require 2 approvals from maintainers
- Require status checks to pass (all CI pipelines)
- Require branches to be up to date
- No force pushes
- No deletions

**`develop` branch**:
- Require PR before merging
- Require 1 approval from maintainer
- Require status checks to pass
- Allow force pushes from maintainers only

---

## 🌐 API Contract Summary

### Authentication Endpoints (Java Auth Service)

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/auth/register` | Create new user account | No |
| POST | `/api/auth/login` | Login and receive JWT | No |
| POST | `/api/auth/refresh` | Refresh JWT token | Yes (refresh token) |
| GET | `/api/auth/profile` | Get user profile | Yes |
| PUT | `/api/auth/profile` | Update user profile | Yes |

### Student Endpoints (.NET Backend)

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/students/me` | Get current student profile | Yes |
| GET | `/api/students/me/progress` | Get progress summary | Yes |
| GET | `/api/students/me/personality` | Get personality profile and learning preferences | Yes |
| GET | `/api/students/me/skills` | Get skill assessment and proficiency levels | Yes |
| GET | `/api/students/me/tasks` | List assigned tasks | Yes |
| GET | `/api/students/me/tasks/{id}` | Get task details | Yes |
| POST | `/api/students/me/tasks/{id}/start` | Mark task as in progress | Yes |
| POST | `/api/students/me/materials/upload` | Upload custom learning material | Yes |
| GET | `/api/students/me/materials` | List uploaded materials | Yes |
| DELETE | `/api/students/me/materials/{id}` | Delete uploaded material | Yes |
| POST | `/api/students/me/personality/assess` | Submit personality assessment | Yes |
| POST | `/api/students/me/ui-interactions` | Log UI interaction for skill tracking | Yes |

### Task Generation Endpoints (.NET Backend)

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/tasks/generate` | Generate task for student | Maintainer |
| POST | `/api/tasks/generate-bulk` | Generate tasks for module | Maintainer |
| POST | `/api/tasks/generate-next` | Auto-generate next task (webhook) | System |

### AI Endpoints (.NET Backend)

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/ai/review-pr` | Trigger AI code review | System (GitHub Actions) |
| POST | `/api/ai/chat` | Student chat with AI | Yes |
| GET | `/api/ai/hint/{taskId}` | Get hint for task | Yes |

### Webhook Endpoints (.NET Backend)

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/webhooks/github` | Receive GitHub events | GitHub signature |

### MCP Tool Endpoints (Internal Service-to-Service Only)

These endpoints are exposed by the MCP server and called by the .NET backend when Gemini requests tool execution:

| Method | Endpoint | Description | Parameters | Returns |
|--------|----------|-------------|------------|---------|
| POST | `/mcp/tools/create-issue` | Create GitHub issue | `title, body, assignee, labels[], milestone` | `{issue_number, url}` |
| POST | `/mcp/tools/add-comment` | Post comment on issue/PR | `issue_number, comment` | `{comment_id, url}` |
| POST | `/mcp/tools/get-pr-diff` | Get PR file changes | `pr_number` | `{files[], changes}` |
| POST | `/mcp/tools/update-labels` | Add/remove issue labels | `issue_number, labels[]` | `{updated_labels[]}` |
| POST | `/mcp/tools/close-issue` | Close GitHub issue | `issue_number, comment` | `{closed_at}` |
| GET | `/mcp/health` | Health check | None | `{status: "healthy"}` |

**Authentication**: Service-to-service token in `X-Service-Token` header

### Request/Response Examples

**POST `/api/auth/login`**:
```json
Request:
{
  "email": "student@example.com",
  "password": "SecurePass123!"
}

Response (200):
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresIn": 3600,
  "refreshToken": "550e8400-e29b-41d4-a716-446655440000"
}
```

**GET `/api/students/me/progress`**:
```json
Response (200):
{
  "studentId": "123e4567-e89b-12d3-a456-426614174000",
  "currentModule": {
    "id": "789e4567-e89b-12d3-a456-426614174111",
    "name": ".NET Fundamentals",
    "order": 2
  },
  "level": "intermediate",
  "tasksCompleted": 15,
  "totalTasksInModule": 25,
  "progressPercentage": 60.0,
  "nextTask": {
    "issueNumber": 42,
    "title": "Implement repository pattern",
    "url": "https://github.com/org/repo/issues/42"
  }
}
```

**POST `/api/tasks/generate`**:
```json
Request:
{
  "studentId": "123e4567-e89b-12d3-a456-426614174000"
}

Response (201):
{
  "taskId": "456e4567-e89b-12d3-a456-426614174222",
  "githubIssueNumber": 42,
  "githubIssueUrl": "https://github.com/org/repo/issues/42",
  "title": "Implement repository pattern for Student entity",
  "difficulty": "intermediate",
  "module": ".NET Fundamentals"
}
```

**POST `/mcp/tools/create-issue` (MCP Server)**:
```json
Request:
{
  "title": "Implement repository pattern for Student entity",
  "body": "## Objective\nCreate a repository...",
  "assignee": "student123",
  "labels": ["module:dotnet-fundamentals", "difficulty:intermediate"],
  "milestone": ".NET Fundamentals"
}

Response (201):
{
  "issue_number": 42,
  "url": "https://github.com/org/repo/issues/42",
  "created_at": "2026-04-12T10:30:00Z"
}
```

---

## 🛠️ Tech Stack

### Complete Technology Matrix

| Category | Technology | Version | Purpose |
|----------|-----------|---------|---------|
| **Backend Core** | ASP.NET Core | 8.0 | Web API framework |
| | C# | 12 | Primary language |
| | .NET SDK | 8.0.x | Runtime and compilation |
| **Backend Auth** | Spring Boot | 3.x | Auth service framework |
| | Java | 21 | Auth service language |
| | Spring Security | 6.x | JWT validation |
| **MCP Server** | ASP.NET Core | 8.0 | MCP service framework |
| | Octokit.NET | 9.x | GitHub API client |
| | C# | 12 | MCP service language |
| **Frontend** | Next.js | 14 | React framework (App Router) |
| | TypeScript | 5.x | Type-safe JavaScript |
| | React | 18 | UI library |
| | TailwindCSS | 3.x | Utility-first CSS |
| | Monaco Editor | 0.45.x | In-browser code editor |
| **Database** | PostgreSQL | 16 | Relational database |
| | EF Core | 8.0 | ORM for .NET |
| | Spring Data JPA | 3.x | ORM for Java |
| **AI & ML** | Google Gemini | 2.5 Flash | LLM for task generation & review |
| | Gemini SDK | 1.x | .NET client library |
| | text-embedding-004 | - | Embedding model |
| **Vector Store** | Qdrant | 1.7.x | Vector database for RAG |
| | (Alternative) pgvector | 0.5.x | PostgreSQL extension |
| **GitHub Integration** | Octokit.NET | 9.x | GitHub API client (MCP server) |
| | GitHub App | - | Authentication & webhooks |
| | GitHub Actions | - | CI/CD platform |
| **Testing** | xUnit | 2.6.x | .NET unit testing |
| | Testcontainers | 3.7.x | Integration testing (Docker) |
| | JUnit | 5.x | Java unit testing |
| | Jest | 29.x | Frontend testing |
| **DevOps** | Docker | 24.x | Containerization |
| | Docker Compose | 2.x | Multi-container orchestration |
| | GitHub Actions | - | CI/CD workflows |
| **Observability** | Serilog | 3.x | Structured logging (.NET) |
| | Logback | 1.4.x | Logging (Java) |
| | (Future) OpenTelemetry | 1.x | Distributed tracing |
| **Security** | JWT | - | Token-based auth |
| | bcrypt | - | Password hashing |
| | HTTPS/TLS | 1.3 | Transport security |

### Development Tools

| Tool | Purpose |
|------|---------|
| Visual Studio 2022 / Rider | .NET IDE |
| IntelliJ IDEA | Java IDE |
| VS Code | Frontend development |
| Postman / Insomnia | API testing |
| pgAdmin | PostgreSQL management |
| Git | Version control |
| Docker Desktop | Local containerization |

---

## ⚙️ SOLID Principles Enforcement

### Mandatory Rules for All Code

| Principle | Rule | Enforcement |
|-----------|------|-------------|
| **Single Responsibility Principle (SRP)** | Each class has **one reason to change**. Controllers handle HTTP only. Services handle business logic only. Repositories handle data access only. MCP server handles GitHub operations only. | Code review checklist: "Does this class do more than one thing?" If yes, reject PR. |
| **Open/Closed Principle (OCP)** | New features added via **new implementations** of existing interfaces. Never modify existing classes to add behavior. | No changes to existing service classes. Only add new classes or extend via inheritance/composition. |
| **Liskov Substitution Principle (LSP)** | All interface implementations **honor the full contract**. No `NotImplementedException`. No narrowed contracts in derived classes. | Static analysis: ban `NotImplementedException`. Code review: verify all interface methods implemented. |
| **Interface Segregation Principle (ISP)** | No god interfaces. Split into **role-specific interfaces**. `IStudentProgressService` and `IStudentTaskService` are separate. `IGeminiClient` and `IMcpClient` are separate. | Code review: reject interfaces with >5 methods. Require split into cohesive groups. |
| **Dependency Inversion Principle (DIP)** | Application layer has **zero references** to Infrastructure. All dependencies injected via **constructor injection**. No service locator. No static access. MCP server accessed via `IMcpClient` interface. | Build-time check: Application.csproj cannot reference Infrastructure.csproj. All services registered in `DependencyInjection.cs`. |

### Code Examples

#### ✅ GOOD: SRP Compliant (with MCP separation)

```csharp
// Controller: HTTP handling only
public class StudentsController : ControllerBase
{
    private readonly IStudentProgressService _progressService;

    public StudentsController(IStudentProgressService progressService)
    {
        _progressService = progressService;
    }

    [HttpGet("me/progress")]
    public async Task<IActionResult> GetProgress()
    {
        var studentId = User.GetStudentId();
        var progress = await _progressService.GetProgressAsync(studentId);
        return Ok(progress);
    }
}

// Service: Business logic only (delegates GitHub ops to MCP)
public class TaskGenerationService : ITaskGenerationService
{
    private readonly IStudentRepository _studentRepo;
    private readonly IGeminiClient _geminiClient;
    private readonly IMcpClient _mcpClient; // MCP abstraction

    public async Task<TaskDto> GenerateTaskAsync(Guid studentId)
    {
        var student = await _studentRepo.GetByIdAsync(studentId);

        // Gemini generates task content
        var taskContent = await _geminiClient.GenerateAsync(student);

        // MCP creates GitHub issue
        var issue = await _mcpClient.CreateIssueAsync(taskContent);

        return TaskDto.FromIssue(issue);
    }
}

// MCP Client: Abstracts GitHub operations
public interface IMcpClient
{
    Task<IssueResponse> CreateIssueAsync(TaskContent content);
    Task AddCommentAsync(int issueNumber, string comment);
}

// Infrastructure: Implements MCP client (calls MCP server)
public class McpClient : IMcpClient
{
    private readonly HttpClient _httpClient;

    public async Task<IssueResponse> CreateIssueAsync(TaskContent content)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "/mcp/tools/create-issue", content);
        return await response.Content.ReadFromJsonAsync<IssueResponse>();
    }
}
```

#### ❌ BAD: SRP Violation

```csharp
// Service doing both business logic AND GitHub operations
public class TaskGenerationService
{
    private readonly GitHubClient _githubClient; // ❌ Direct GitHub access

    public async Task<TaskDto> GenerateTaskAsync(Guid studentId)
    {
        // ❌ Business logic + GitHub API calls mixed
        var student = await GetStudentAsync(studentId);
        var taskContent = await GenerateContentAsync(student);

        // ❌ GitHub operations in business service
        var issue = await _githubClient.Issue.Create(
            "owner", "repo", new NewIssue(taskContent.Title)
            {
                Body = taskContent.Body,
                Assignees = { student.GitHubUsername }
            });

        return TaskDto.FromIssue(issue);
    }
}
```

#### ✅ GOOD: DIP Compliant

```csharp
// Application layer: depends on abstraction
public interface IMcpClient
{
    Task<IssueResponse> CreateIssueAsync(TaskContent content);
}

public class TaskGenerationService
{
    private readonly IMcpClient _mcpClient; // Abstraction

    public TaskGenerationService(IMcpClient mcpClient)
    {
        _mcpClient = mcpClient;
    }
}

// Infrastructure layer: implements abstraction
public class McpClient : IMcpClient
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;

    public async Task<IssueResponse> CreateIssueAsync(TaskContent content)
    {
        var mcpUrl = _config["MCP_SERVER_URL"];
        var response = await _httpClient.PostAsJsonAsync(
            $"{mcpUrl}/mcp/tools/create-issue", content);
        return await response.Content.ReadFromJsonAsync<IssueResponse>();
    }
}

// Startup: wire dependencies
services.AddScoped<IMcpClient, McpClient>();
```

### Automated Enforcement

- **Roslyn Analyzers**: Custom rules to detect SRP/DIP violations
- **Architecture Tests**: NuGet package `NetArchTest.Rules` to enforce layer dependencies
- **Pre-commit Hooks**: Run architecture tests before allowing commit
- **CI Pipeline**: Fail build if architecture tests fail
- **MCP Service Isolation**: Static analysis ensures .NET backend never references Octokit directly

---

## 🔒 Security Model

### Security Layers

#### 1. Authentication & Authorization

- **JWT Tokens**: Issued by Java Auth Service, validated by .NET backend
- **Token Claims**: `sub` (user ID), `email`, `role` (student/maintainer), `exp` (expiration)
- **Token Storage**: Frontend stores JWT in `httpOnly` cookie (XSS protection)
- **Token Validation**: ASP.NET Core JWT middleware validates signature, expiry, audience
- **Role-Based Access**: Maintainer endpoints require `role: maintainer` claim

#### 2. GitHub App Security

- **App Token vs PAT**: Uses GitHub App installation token (scoped, revocable) instead of personal access token
- **Minimum Permissions**: Issues (R/W), Pull Requests (R/W), Contents (R), Webhooks (R)
- **Token Storage**: Environment variable `GITHUB_APP_PRIVATE_KEY` in **MCP server only** (never in .NET backend)
- **Webhook Validation**: GitHub signature verification using `HMAC-SHA256`
- **Token Isolation**: GitHub App token only accessible in MCP server, not exposed to other services

#### 3. MCP Server Security

- **Internal Service Only**: Not publicly routable (private network/VPN only)
- **Service-to-Service Auth**: Shared secret token in `X-Service-Token` header
- **Request Validation**: MCP server validates requests originate from trusted .NET backend
- **Rate Limiting**: 100 requests/minute per service to prevent abuse
- **Audit Logging**: All GitHub operations logged with trace ID
- **No Public Endpoints**: MCP tools only callable by authenticated backend services

#### 4. AI Security (Gemini)

- **Zero Secret Exposure**: Gemini never receives API keys, tokens, or connection strings
- **Tool Execution Boundary**: All tool calls executed in MCP server, not by Gemini
- **Prompt Injection Defense**: User input sanitized before sending to Gemini
- **Rate Limiting**: 10 requests/minute per student, 100 requests/minute per maintainer
- **Audit Logging**: Every Gemini call logged with trace ID, input/output

#### 5. Database Security

- **Connection Strings**: Stored in environment variables, never in code
- **Parameterized Queries**: EF Core prevents SQL injection
- **Least Privilege**: Database user has only required permissions (no DROP, TRUNCATE)
- **Encryption**: TLS for connections, encrypted backups

#### 6. Branch Protection

- **Protected Branches**: `main` and `develop` cannot be directly pushed
- **Required Checks**: CI must pass before merge
- **Required Reviews**: 1 maintainer approval required
- **No Force Push**: Prevents history rewriting on protected branches

#### 7. Secrets Management

- **Environment Variables**: All secrets in `.env` files (gitignored)
- **GitHub Secrets**: CI/CD secrets stored in GitHub Actions secrets
- **No Hardcoded Secrets**: Static analysis rejects commits with potential secrets
- **Secret Rotation**: GitHub App tokens rotated every 90 days
- **Service-Specific Secrets**: Each service only has access to its required secrets

### Security Checklist for PRs

- [ ] No hardcoded credentials in code
- [ ] All user input validated and sanitized
- [ ] Parameterized database queries (no string concatenation)
- [ ] JWT validated via middleware (no manual decoding)
- [ ] API endpoints have authorization checks
- [ ] Secrets loaded from environment variables
- [ ] No sensitive data in logs
- [ ] HTTPS enforced for all external communication
- [ ] MCP server not exposed publicly
- [ ] Service-to-service auth tokens validated

### Threat Model

| Threat | Mitigation |
|--------|------------|
| **XSS Attack** | Frontend sanitizes all user input, `httpOnly` cookies |
| **CSRF Attack** | SameSite cookies, CSRF tokens on state-changing endpoints |
| **SQL Injection** | Parameterized queries via EF Core |
| **Prompt Injection** | Sanitize user input before sending to Gemini, validate tool call responses |
| **Token Theft** | Short-lived JWTs (1 hour), refresh tokens rotated |
| **Unauthorized PR Merge** | Branch protection enforces CI + approval |
| **Secret Exposure** | Static analysis rejects commits with secrets, `.env` gitignored |
| **DoS via AI Abuse** | Rate limiting on AI endpoints, request queuing |
| **Unauthorized GitHub Access** | GitHub App token isolated in MCP server, service-to-service auth |
| **MCP Server Compromise** | Internal network only, no public routes, service auth required |

---

## 🤝 Contributing Guide Summary

### Getting Started

1. **Fork not required**: All work happens on branches within the main repository
2. **Claim an issue**: Comment "I'd like to work on this" on an open issue
3. **Get assigned**: Maintainer assigns the issue to you
4. **Create branch**: `git checkout -b feature/issue-{number}-{description}`
5. **Write code + tests**: Follow SOLID principles, add unit tests
6. **Commit with conventional commits**: `feat: add repository pattern #42`
7. **Push and open PR**: Title: `feat: implement feature #42`, Body: `Closes #42`
8. **Wait for CI**: GitHub Actions runs tests and AI review
9. **Address feedback**: Make requested changes, push updates
10. **Merge**: Maintainer approves and merges to `develop`
11. **Get next task**: AI automatically assigns your next issue within 2 minutes

### Code Standards

- **Language**: C# 12 for backend/MCP, Java 21 for auth, TypeScript for frontend
- **Formatting**: Use `.editorconfig` (auto-format on save)
- **Naming**: PascalCase for classes/methods (C#), camelCase for variables
- **Comments**: XML docs for public APIs, inline comments for complex logic
- **Tests**: Every new feature requires unit tests (minimum 80% coverage)
- **SOLID**: Strictly enforced (see SOLID Principles section)
- **MCP Integration**: Never call GitHub API directly; always use MCP client

### PR Review Process

1. **Automated Checks** (2-5 minutes):
   - Build passes (Backend, MCP, Auth, Frontend)
   - All tests pass
   - Code coverage ≥80%
   - No linting errors

2. **AI Review** (5-10 minutes):
   - Gemini analyzes diff via MCP server
   - Posts feedback on code quality, potential bugs, SOLID violations

3. **Human Review** (24-48 hours):
   - Maintainer reviews code and AI feedback
   - Requests changes or approves

4. **Merge** (immediate after approval):
   - Squash and merge to `develop`
   - Issue auto-closed
   - Next task auto-assigned

### What Makes a Good PR

- **Small and focused**: Changes one thing, < 400 lines
- **Well-tested**: Unit tests for new code, integration tests if needed
- **Descriptive**: Clear title and body explaining what and why
- **SOLID-compliant**: No violations of architectural rules
- **Documented**: XML docs for new public methods
- **MCP-aware**: GitHub operations delegated to MCP service

### What to Avoid

- **Large PRs**: Split into multiple smaller PRs if > 400 lines
- **Unrelated changes**: One PR per issue
- **Missing tests**: No PR without tests for new code
- **Skipping CI**: Never merge if CI fails
- **Force pushes**: Only maintainers can force push
- **Direct GitHub API calls**: Always use MCP client interface

---

## 🌍 Environment Variables Reference

### .NET Backend (`src/backend/Api/.env`)

```bash
# Google Gemini AI
GEMINI_API_KEY=AIzaSyXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX

# MCP Server Connection
MCP_SERVER_URL=http://localhost:5001
SERVICE_AUTH_TOKEN=shared-secret-with-mcp-server

# Database
DB_CONNECTION_STRING=Host=localhost;Port=5432;Database=ailearning;Username=postgres;Password=yourpassword

# Vector Store (Qdrant)
VECTOR_STORE_URL=http://localhost:6333
VECTOR_STORE_API_KEY=optional-api-key

# JWT Validation (points to Java Auth Service)
JWT_AUTHORITY=http://localhost:8080
JWT_AUDIENCE=ai-learning-platform-api

# Logging
LOG_LEVEL=Information
SERILOG_MINIMUM_LEVEL=Information

# Rate Limiting
RATE_LIMIT_STUDENT=10  # requests per minute
RATE_LIMIT_MAINTAINER=100
```

### MCP Server (`src/mcp/.env`)

```bash
# GitHub App Configuration
GITHUB_APP_ID=123456
GITHUB_APP_PRIVATE_KEY=-----BEGIN RSA PRIVATE KEY-----\nMIIE...
GITHUB_APP_INSTALLATION_ID=78901234
GITHUB_REPO_OWNER=your-org
GITHUB_REPO_NAME=ai-learning-platform

# Service Authentication
SERVICE_AUTH_TOKEN=shared-secret-with-dotnet-backend

# Server Configuration
MCP_PORT=5001
MCP_BIND_ADDRESS=127.0.0.1  # Internal only, not 0.0.0.0

# Database (for audit logging only)
DB_CONNECTION_STRING=Host=localhost;Port=5432;Database=ailearning;Username=postgres;Password=yourpassword

# Rate Limiting
RATE_LIMIT_PER_SERVICE=100  # requests per minute

# Logging
LOG_LEVEL=Information
SERILOG_MINIMUM_LEVEL=Information
```

### Java Auth Service (`src/auth/.env`)

```bash
# Database
DB_CONNECTION_STRING=jdbc:postgresql://localhost:5432/ailearning_auth
DB_USERNAME=postgres
DB_PASSWORD=yourpassword

# JWT Configuration
JWT_SECRET=your-256-bit-secret-key-change-in-production
JWT_EXPIRY_MINUTES=60
JWT_REFRESH_EXPIRY_DAYS=30

# Server
SERVER_PORT=8080
SERVER_ADDRESS=0.0.0.0

# Logging
LOGGING_LEVEL_ROOT=INFO
LOGGING_LEVEL_COM_YOURORG=DEBUG
```

### Next.js Frontend (`src/frontend/.env.local`)

```bash
# API Endpoints
NEXT_PUBLIC_API_URL=http://localhost:5000
NEXT_PUBLIC_AUTH_URL=http://localhost:8080

# GitHub Repository (for UI links)
NEXT_PUBLIC_GITHUB_REPO=https://github.com/your-org/ai-learning-platform

# Feature Flags
NEXT_PUBLIC_ENABLE_MONACO_EDITOR=true
NEXT_PUBLIC_ENABLE_AI_CHAT=true

# Analytics (optional)
NEXT_PUBLIC_GA_TRACKING_ID=G-XXXXXXXXXX
```

### Docker Compose (`.env` in root)

```bash
# Used by docker-compose.yml for all services

# PostgreSQL
POSTGRES_USER=postgres
POSTGRES_PASSWORD=yourpassword
POSTGRES_DB=ailearning

# Qdrant
QDRANT_API_KEY=optional-key-for-production

# Ports
DOTNET_PORT=5000
MCP_PORT=5001
AUTH_PORT=8080
FRONTEND_PORT=3000
POSTGRES_PORT=5432
QDRANT_PORT=6333

# Service Auth
SERVICE_AUTH_TOKEN=shared-secret-between-services
```

### GitHub Actions Secrets

Configure these in GitHub repository settings → Secrets and variables → Actions:

| Secret Name | Description |
|-------------|-------------|
| `API_URL` | .NET backend URL (production) |
| `MCP_SERVER_URL` | MCP server URL (internal only) |
| `SERVICE_AUTH_TOKEN` | Service-to-service authentication token |
| `GEMINI_API_KEY` | Google Gemini API key |
| `GITHUB_TOKEN` | Auto-provided by GitHub Actions |
| `DOCKER_USERNAME` | Docker Hub username (for image push) |
| `DOCKER_PASSWORD` | Docker Hub token |

### Security Notes

- **Never commit `.env` files** (add to `.gitignore`)
- **Rotate secrets regularly** (every 90 days minimum)
- **Use strong secrets** (minimum 32 characters, random)
- **Different secrets per environment** (dev, staging, production)
- **Store production secrets in secure vault** (Azure Key Vault, AWS Secrets Manager)
- **MCP server secrets isolated** (GitHub App token only in MCP, not in backend)
- **Service auth token shared only** between .NET backend and MCP server

---

## 📁 Project Structure

```
ai-learning-platform/
├── .github/
│   ├── workflows/
│   │   ├── dotnet-backend.yml          # .NET CI pipeline
│   │   ├── mcp-server.yml              # MCP server CI pipeline
│   │   ├── auth-service.yml            # Java CI pipeline
│   │   ├── frontend.yml                # Next.js CI pipeline
│   │   ├── ai-code-review.yml          # AI review on PR opened
│   │   └── next-task-assignment.yml    # Auto-assign on PR merged
│   ├── ISSUE_TEMPLATE/
│   │   └── learning-task.md            # Template for AI-generated issues
│   └── PULL_REQUEST_TEMPLATE.md
├── src/
│   ├── backend/                        # .NET Web API (Clean Architecture)
│   │   ├── Api/
│   │   │   ├── Controllers/
│   │   │   │   ├── StudentsController.cs
│   │   │   │   ├── TasksController.cs
│   │   │   │   ├── AiController.cs
│   │   │   │   └── WebhooksController.cs
│   │   │   ├── Middleware/
│   │   │   │   ├── JwtValidationMiddleware.cs
│   │   │   │   └── ExceptionHandlingMiddleware.cs
│   │   │   ├── Program.cs
│   │   │   └── DependencyInjection.cs
│   │   ├── Application/
│   │   │   ├── Common/
│   │   │   │   └── Interfaces/
│   │   │   │       ├── IGeminiClient.cs
│   │   │   │       ├── IMcpClient.cs         # MCP client interface
│   │   │   │       └── IVectorStoreService.cs
│   │   │   ├── Students/
│   │   │   │   ├── IStudentProgressService.cs
│   │   │   │   └── StudentProgressService.cs
│   │   │   └── Tasks/
│   │   │       ├── ITaskGenerationService.cs
│   │   │       └── TaskGenerationService.cs
│   │   ├── Domain/
│   │   │   ├── Entities/
│   │   │   │   ├── Student.cs
│   │   │   │   ├── Module.cs
│   │   │   │   ├── Task.cs
│   │   │   │   └── ProgressRecord.cs
│   │   │   ├── ValueObjects/
│   │   │   │   ├── GitHubUsername.cs
│   │   │   │   └── TaskDifficulty.cs
│   │   │   └── Events/
│   │   │       ├── TaskCompletedEvent.cs
│   │   │       └── ModuleAdvancedEvent.cs
│   │   └── Infrastructure/
│   │       ├── Persistence/
│   │       │   ├── AppDbContext.cs
│   │       │   ├── Repositories/
│   │       │   └── Migrations/
│   │       ├── AI/
│   │       │   └── GeminiClient.cs
│   │       ├── Mcp/
│   │       │   └── McpClient.cs             # HTTP client for MCP server
│   │       └── VectorStore/
│   │           └── QdrantService.cs
│   ├── mcp/                                # MCP Server (Separate Service)
│   │   ├── Controllers/
│   │   │   ├── McpToolsController.cs       # Tool endpoints
│   │   │   └── HealthController.cs
│   │   ├── Services/
│   │   │   ├── GitHubService.cs            # Octokit.NET wrapper
│   │   │   └── ToolExecutionService.cs     # Validates tool calls
│   │   ├── Middleware/
│   │   │   └── ServiceAuthMiddleware.cs    # Service-to-service auth
│   │   ├── Models/
│   │   │   ├── CreateIssueRequest.cs
│   │   │   ├── IssueResponse.cs
│   │   │   └── ToolCallRequest.cs
│   │   ├── Program.cs
│   │   └── DependencyInjection.cs
│   ├── auth/                               # Java Auth Service
│   │   ├── src/main/java/com/yourorg/auth/
│   │   │   ├── controller/
│   │   │   │   └── AuthController.java
│   │   │   ├── service/
│   │   │   │   └── AuthService.java
│   │   │   ├── repository/
│   │   │   │   └── UserRepository.java
│   │   │   ├── model/
│   │   │   │   └── User.java
│   │   │   ├── security/
│   │   │   │   └── JwtTokenProvider.java
│   │   │   └── AuthServiceApplication.java
│   │   └── pom.xml
│   └── frontend/                           # Next.js App
│       ├── app/
│       │   ├── (auth)/
│       │   │   ├── login/page.tsx
│       │   │   └── register/page.tsx
│       │   ├── dashboard/page.tsx
│       │   ├── tasks/page.tsx
│       │   ├── editor/page.tsx
│       │   ├── chat/page.tsx
│       │   └── layout.tsx
│       ├── components/
│       │   ├── ui/
│       │   ├── Dashboard/
│       │   ├── TaskList/
│       │   ├── CodeEditor/
│       │   └── AiChat/
│       ├── lib/
│       │   ├── api.ts
│       │   └── auth.ts
│       └── package.json
├── tests/
│   ├── backend/
│   │   ├── Unit/
│   │   │   ├── Services/
│   │   │   └── Domain/
│   │   └── Integration/
│   │       ├── Api/
│   │       └── Infrastructure/
│   ├── mcp/
│   │   ├── Unit/
│   │   │   └── Services/
│   │   └── Integration/
│   │       └── Controllers/
│   └── auth/
│       └── src/test/java/
├── docs/
│   ├── TECHNICAL.md                        # This document
│   ├── CONTRIBUTING.md
│   ├── API.md
│   └── architecture/
│       ├── diagrams/
│       └── decisions/                      # ADRs (Architecture Decision Records)
├── docker-compose.yml                      # Production compose
├── docker-compose.dev.yml                  # Development compose
├── .gitignore
├── .editorconfig
├── README.md
└── LICENSE
```

---

## 📊 Summary

This AI-powered learning platform represents a paradigm shift in software engineering education by:

1. **Eliminating the theory-practice gap**: Students contribute to real production code from day one
2. **Scaling personalized education**: AI generates tasks tailored to each student's level without human bottleneck
3. **Automating the feedback loop**: CI + AI review provides instant feedback, human review ensures quality
4. **Building portfolios automatically**: Every merged PR is a visible contribution on GitHub
5. **Teaching real-world workflows**: Students learn Git, PR reviews, CI/CD, code quality standards
6. **Enforcing architectural patterns**: SOLID principles, clean architecture, service separation (MCP)

### Key Architectural Decisions

- **MCP Server Separation**: GitHub operations isolated in dedicated service for security and scalability
- **Zero GitHub Secrets in Backend**: Only MCP server has access to GitHub App token
- **Service-to-Service Auth**: Trusted communication between .NET backend and MCP server
- **Stateless MCP**: No database, GitHub is source of truth for issue/PR state
- **Clean Architecture**: Strict layering with dependency inversion (backend never references Octokit)

The system is designed to be:
- **Autonomous**: Task generation and assignment happen without human intervention
- **Secure**: AI never receives secrets, GitHub ops isolated in MCP, all operations audited
- **Scalable**: Handles hundreds of students with minimal maintainer overhead
- **Extensible**: Clean architecture allows adding new modules, languages, AI models
- **Open-source**: Entire platform is public, students learn by reading production code

### Next Steps for Contributors

1. Read [CONTRIBUTING.md](CONTRIBUTING.md) for setup instructions
2. Claim an issue labeled `good-first-issue`
3. Follow the GitHub workflow described above
4. Join the community chat for questions
5. Share your learning journey with others

---

**Generated with ❤️ for the open-source education community**

*Last updated: 2026-04-12*
