# Module 2 — Git & GitHub

**Time**: ~3 hours reading + 1 hour hands-on

---

## Why this matters

Every OIN contribution — whether it is code, documentation, a design file, or a content update — goes through Git and GitHub. Git is the version control system. GitHub is where the repo lives and where the community collaborates.

You do not need to be a developer to use Git. If you write `.md` files for documentation or marketing, you need Git. If you manage issues and the project board, you need to understand how branches and PRs work. This module covers everything a non-technical contributor needs plus the foundation that technical contributors will build on.

---

## Part 1 — Core concepts

### What is version control?

Version control is a system that tracks changes to files over time. Every change is recorded with who made it, when, and why. This means:

- You can see the full history of any file
- You can undo any change without losing everything that came after it
- Multiple people can work on the same project simultaneously without overwriting each other

Git is the most widely used version control system. GitHub is the platform that hosts Git repositories and adds collaboration features (Issues, Pull Requests, Actions, Projects).

### The repository

A **repository** (repo) is the folder that contains your project and its entire history. The OIN repo lives at `github.com/Open-IN/OIN`. When you work locally, you have a copy of this repo on your machine.

```
Remote repo (GitHub) ←→ Local repo (your machine)
```

### The three states of a file

At any moment, a file in your local repo is in one of three states:

```
Modified   → You changed it, but haven't told Git yet
Staged     → You told Git to include this change in the next commit
Committed  → The change is saved in your local history
```

And then there is a fourth state that matters:

```
Pushed     → Your local commits are now on the remote (GitHub)
```

### Branches

A **branch** is an independent line of development. When you start working on an issue, you create a branch — a separate copy of the code where your changes stay isolated until they're ready.

```
main (the official version everyone uses)
 │
 ├── feat/142-byok-key-storage   ← your work lives here
 └── fix/87-dashboard-null-ref   ← someone else's work, doesn't affect yours
```

The `main` branch is protected. You cannot push directly to it. All changes go through a Pull Request.

### Commits

A **commit** is a saved snapshot of your staged changes. Every commit has:
- A unique ID (a long hash like `896aae6`)
- The author's name and email
- A timestamp
- A message describing what changed and why

Good commit messages matter — they are the story of why the codebase is the way it is.

### Pull Requests

A **Pull Request** (PR) is a proposal to merge your branch into `main`. It is where code review happens. On OIN, a PR:

1. Must reference the issue it closes (`Closes #142`)
2. Must pass all CI checks before review starts
3. Requires one maintainer approval to merge
4. Is squash-merged by the maintainer (your branch commits are collapsed into one)

---

## Part 2 — Essential Git commands

Install Git from [git-scm.com](https://git-scm.com/downloads). Verify:

```bash
git --version
```

### Configuration (do this once)

```bash
git config --global user.name "Your Name"
git config --global user.email "your@email.com"
```

Your name and email will appear on every commit you make.

### The OIN contribution workflow

```bash
# 1. Clone the repo (do this once)
git clone https://github.com/Open-IN/OIN.git
cd platform

# 2. Add the upstream remote so you can pull changes from the main repo
git remote add upstream https://github.com/Open-IN/OIN.git

# 3. Before starting any new work, sync with upstream
git checkout main
git pull upstream main

# 4. Create a branch for your issue
git checkout -b feat/142-byok-key-storage
#              └── type/issue-number-short-description

# 5. Make your changes, then stage them
git add path/to/changed-file.md
# Or stage everything in a folder:
git add docs/

# 6. Commit with a clear message
git commit -m "Add BYOK key storage documentation"

# 7. Push your branch to your fork
git push origin feat/142-byok-key-storage

# 8. Open a Pull Request on GitHub
# GitHub will show a prompt to open a PR when you push a new branch
```

### Commands you'll use daily

| Command | What it does |
|---|---|
| `git status` | Show which files are modified, staged, or untracked |
| `git diff` | Show what changed in unstaged files |
| `git log --oneline` | Show recent commit history in compact form |
| `git add <file>` | Stage a specific file |
| `git add .` | Stage all changes in the current directory |
| `git commit -m "message"` | Commit staged changes |
| `git push origin <branch>` | Push your branch to GitHub |
| `git pull upstream main` | Fetch and merge the latest from the main repo |
| `git checkout -b <branch>` | Create and switch to a new branch |
| `git checkout <branch>` | Switch to an existing branch |

### When things go wrong

**Staged something by mistake**:
```bash
git restore --staged path/to/file.md
```

**Committed but not pushed yet, want to undo the commit**:
```bash
git reset --soft HEAD~1   # undo the commit, keep your changes staged
```

**Merge conflict** — Git cannot automatically combine two changes to the same file. You will see:
```
<<<<<<< HEAD
your version of the line
=======
their version of the line
>>>>>>> upstream/main
```
Edit the file to keep the right version (delete the markers), then `git add` and `git commit`.

---

## Part 3 — Markdown

All documentation on OIN is written in **Markdown** — a lightweight format where plain text symbols become formatted output. GitHub renders Markdown automatically in `.md` files, issue bodies, PR descriptions, and comments.

### Creating a Markdown file

Any file with a `.md` extension is a Markdown file. Create one with your text editor or terminal:

```bash
# Create a new file
touch docs/my-document.md
```

Open it in any text editor. VS Code has a built-in Markdown preview (`Ctrl+Shift+V`).

### Syntax reference

#### Headings

```markdown
# Heading 1  (page title — use once per document)
## Heading 2 (major section)
### Heading 3 (subsection)
#### Heading 4 (rarely needed)
```

#### Text formatting

```markdown
**bold text**
*italic text*
~~strikethrough~~
`inline code`
```

#### Lists

```markdown
Unordered:
- Item one
- Item two
  - Nested item (indent with 2 spaces)

Ordered:
1. First step
2. Second step
3. Third step

Task list (renders as checkboxes in GitHub):
- [ ] Unchecked task
- [x] Completed task
```

#### Links and images

```markdown
[Link text](https://example.com)
[Link to another file in the repo](../CONTRIBUTING.md)
[Link to a specific section](../CONTRIBUTING.md#code-standards)

![Alt text for image](path/to/image.png)
```

#### Code blocks

````markdown
Inline: `const x = 1`

Block (specify language for syntax highlighting):
```javascript
const greeting = "Hello, OIN";
console.log(greeting);
```

```python
def greet():
    return "Hello, OIN"
```

```bash
git checkout -b feat/my-feature
```
````

#### Tables

```markdown
| Column 1 | Column 2 | Column 3 |
|---|---|---|
| Row 1, Col 1 | Row 1, Col 2 | Row 1, Col 3 |
| Row 2, Col 1 | Row 2, Col 2 | Row 2, Col 3 |
```

Alignment (optional):
```markdown
| Left | Centre | Right |
|:---|:---:|---:|
| text | text | text |
```

#### Blockquotes

```markdown
> This is a blockquote. Use for important notes or callouts.
> 
> Multiple lines work fine.
```

#### Horizontal rule

```markdown
---
```

### Markdown conventions on OIN

- Every `.md` file starts with a single `# Heading 1` — the document title
- Use `##` for major sections, `###` for subsections — don't skip levels
- One blank line between paragraphs and between sections
- Use backticks for file paths, commands, and code values inline: `src/backend/Api/`
- Tables for comparison data; bullet lists for non-ordered items; numbered lists for steps
- Link to other files in the repo using relative paths, not absolute URLs

---

## Part 4 — GitHub-specific features

### Issues

Issues are tasks, bugs, and feature requests. When you comment on an issue, use Markdown — GitHub renders it.

**Useful comment patterns**:

```markdown
## Progress update

Currently working on the storage layer. Blocked on:
- [ ] Understanding how the encryption key is rotated
- [ ] Clarifying whether we support multiple BYOK keys per user

Will update by EOD Thursday.
```

### Pull Requests

The PR description uses Markdown. Always fill in:

```markdown
## Summary
Closes #142

Adds encrypted storage for user-supplied AI API keys (BYOK).

## Changes
- Added `UserAiKey` entity and `IUserAiKeyRepository` interface
- Implemented AES-256 encryption/decryption in `Infrastructure/AI/AiKeyEncryptor.cs`
- Added migration for the `user_ai_keys` table

## Testing
- Unit tests for `AiKeyEncryptor` with happy path and invalid key scenarios
- Integration test verifying key round-trip through the database
```

### Reviews

When reviewing a PR, use the inline comment feature — click the `+` on a specific line. Your comment will be shown in context rather than at the bottom of the thread.

Use the **suggestion** feature to propose a specific change:

````markdown
```suggestion
const encryptedKey = await encryptor.EncryptAsync(rawKey);
```
````

The PR author can then accept your suggestion with one click.

---

## Hands-on practice

Do all of these before moving to Module 3:

1. Install Git. Run `git config --global user.name` and `git config --global user.email` and confirm both are set.

2. Fork the OIN repo on GitHub. Clone your fork locally.

3. Create a branch named `docs/0-your-github-username-prereq`. Inside `prerequisites/`, create a file named `practice/your-github-username.md`. Write a Markdown document with:
   - A `# Heading 1` title
   - A short paragraph about yourself (2–3 sentences)
   - A `## Heading 2` section called "What I want to contribute"
   - A bullet list of 3 things you want to work on

4. Stage and commit the file. Push the branch. Open a Pull Request on GitHub. **Do not merge it** — wait for review. This is your first real PR.

---

**Next**: [Module 3 — AI & LLM Basics](ai-llm-basics.md)
