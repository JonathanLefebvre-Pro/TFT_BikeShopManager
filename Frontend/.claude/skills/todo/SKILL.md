---
name: todo
description: Rules for keeping the BikeShopManager frontend backlog readable — todo.md (open work, one section per theme, sorted by priority), docs/changelog.md (done work) and the dated reviews in docs/ (angular-review-*.md, ui-review-*.md). Use this skill whenever you add, finish, reprioritize or discuss a frontend task, turn a review into tasks, or when the user asks what to do next, what is left, or for the backlog status — even if they just say "todo", "next steps", "c'est fait", "ajoute ça à la liste" or "où en est-on".
---

# Backlog of the BikeShopManager frontend

The backlog is split by **purpose**, so that `todo.md` stays short enough to read at a glance.
All these files are written in **French**. Paths are relative to `Frontend/`.

| File | Contains | Never contains |
|---|---|---|
| `todo.md` | Open work only, two lines per task, one section per theme, sorted by priority then date | Done items, long explanations |
| `docs/changelog.md` | Done work, dated, newest first | Open work |
| `docs/angular-review-2026-12-11.md` | Code review (organisation, patterns, tests): dated snapshot, the source of many tasks | Task status: it is never ticked or updated when a task is done |
| `docs/ui-review-2026-12-14.md` | UI review (`anti-ui-slop` skill: states, accessibility, texts, design contract of the home screen): dated snapshot | Task status, same as above |

> Update these files only when the user asked for the change or approved it (finishing a task they asked for counts as approval to record it).

`todo.md` is written for a reader who does not edit it: it has no rules note and no legend (the section titles and the priority colours speak for themselves). Its rules live in this skill only: do not add explanatory notes to the file.

After every UI change, check the render at 375px, 800px and 1280px and keyboard-only navigation.

## `todo.md` structure

One section per **theme**, in this fixed order, then `## 📎 Détails`:

| Section | Anchor |
|---|---|
| `## 🐞 Bug` | `bug` |
| `## ♿ Accessibilité` | `a11y` |
| `## 🎨 Design et UX` | `design` |
| `## 🧪 Tests` | `tests` |
| `## ✅ Bonnes pratiques` | `practices` |
| `## 🧩 Code` | `code` |
| `## 🏗️ Architecture` | `architecture` |
| `## 🛠️ Outillage` | `tooling` |
| `## 📎 Détails` | `details` |

Each H2 is preceded by its anchor (`<a id="bug"></a>`…), used by the one-line **Sommaire** under the navigation menu: keep them. A section with no task stays, with `*Aucune tâche.*`.

- Pick the theme of the **fix**, not of the symptom (an invalid table structure is ♿ even though it is also HTML). Do not add a theme without asking the user; if one is added, add its section, anchor and Sommaire link.
- The icon at the end of a task's title line is its **priority**: 🔴 now (bug, security or data risk) · 🟠 soon (missing screen states, accessibility, alignment of Customers / Employees on Stock) · 🟢 later (cleanup, consistency) · ⚪ idea, only if needed.
- **Order inside a section:** by priority (🔴 → 🟠 → 🟢 → ⚪), then by date added, then by current position. `progress.sh --write` sorts the tasks (`sort.awk`, whose `priorities` list holds this order) and puts the `📎 Détails` blocks in the order of the tasks that link to them: never reorder by hand.
- Keep 🔴 tasks few (ideally ≤ 5 in the whole file). If everything is urgent, nothing is: ask the user which ones really block.

### One task = a title line and a description line

```markdown
- **Short title in bold** · 🟠\
  Why it matters, in a few words · [détail](#d-slug) · 2026-12-14
```

After `progress.sh --write` it becomes (see [Numbering](#numbering)):

```markdown
- **Short title in bold** · `#3.4` 🟠\
  Why it matters, in a few words · [détail](#d-slug) · 2026-12-14
```

- No `[ ]` checkbox: `todo.md` only holds open work, a finished task leaves the file for the changelog (where entries keep `- [x]`, which the script counts).
- The title comes first, so that title and description start in the same column in the rendered preview. It is followed by ` · ` and the priority icon (the script inserts the number between them), then `\` (Markdown line break).
- The description goes on the next line, indented by two spaces, starting with a capital letter. No `—` between title and description.
- The description ends with ` · AAAA-MM-JJ`, the date the task was added (today for a new task; for a task taken from a review, the date of the review). Never change it when the task is edited or moved: the sort relies on it.
- A task with nothing else to say still has its description line, with the date only: `  2026-12-14`. A task whose only addition is its link: `  [détail](#d-slug) · 2026-12-14`.
- Title: the action (« Créer <samp>app-list-state</samp> »), not the diagnosis.
- At most these two lines. Anything longer (diagnosis, options, files involved) goes under `## 📎 Détails` in a `### …` block preceded by `<a id="d-slug"></a>`, and the description links to it with `· [détail](#d-slug)`.
- **One detail block per task.** A block linked by two tasks gets only one number: merge the tasks, or split the block.
- A task that comes from a review may also link to it (`· [revue UI](docs/ui-review-2026-12-14.md#…)`) instead of copying the diagnosis.
- Tasks are separated by a blank line (the script adds it if missing). In the preview, this also spaces the items out.
- No sub-bullets in the theme sections.
- **Code in a task is written `<samp>…</samp>`, not between backticks** (title and description lines): backticks are kept for the task numbers, so that the two do not look alike. Inside `<samp>`, escape `<` `>` `&` as `&lt;` `&gt;` `&amp;`, and `*` `_` as `\*` `\_` (Markdown still applies there): <samp>&lt;label&gt;</samp>, <samp>libs/ui/\*\*</samp>. The `📎 Détails` section keeps backticks.

## Workflows

### Add a task
1. Pick the theme (its section) and the priority; ask the user for the priority if it is not obvious.
2. Add the task (title line, then description line ending with today's date) anywhere in its theme section, the script sorts it; add a detail block only if two lines are not enough.
3. Run the progress script with `--write`.

### Turn a new review into tasks
1. Save the review as `docs/<subject>-review-AAAA-MM-JJ.md` (dated, never edited afterwards).
2. Add it to the `PAGES` list (and a matching `SUBS` entry) of `progress.sh`.
3. Add one line per actionable point to `todo.md`, without duplicating a task already there; ask the user for the priorities of the 🔴 ones.
4. Run the progress script with `--write`.

### Finish a task
1. **Remove** the task (both lines) from `todo.md` (tasks have no checkbox: nothing is ticked in place), and its detail block if it has one.
2. Add an entry at the top of `docs/changelog.md`, under `## AAAA-MM-JJ` (today; create the heading if missing):
   `- [x] 🎨 **Title** — what changed, main files, tests.` The icon is the theme of the task (its `todo.md` section), 1 to 3 lines, no essay.
3. For a UI change, say in the entry what was checked: `npx ng build --configuration development`, `npx ng test --watch=false`, and the render at 375px, 800px and 1280px plus keyboard navigation (or that it was **not** checked).
4. If the work left a follow-up, add it to `todo.md` as a new task instead of leaving notes in the changelog.
5. Run the progress script with `--write`.

### "What's next?" / status
Look for the 🔴 then 🟠 tasks of `todo.md`, across all sections; run the script for the counters. Answer with the next 2–3 tasks, not the whole file.

## Numbering

`todo.md` sections and items are numbered by the script (`number.awk`, run by `progress.sh --write`), never by hand:

- `## 3. 🎨 Design et UX` — every H2 of the file, in order;
- ``- **Title** · `#3.4` 🟠`` — top-level list items of the theme sections (not those of `📎 Détails`), `section.item`; the `[détail](#d-slug)` link may be on the task's description line;
- `### 3.4 Title` — a detail block gets the number of the task that links to its `#d-slug` anchor.

Rules:
- **Write new tasks and headings without a number**, then run `progress.sh --write`. Existing numbers are stripped and recomputed, so the run is idempotent.
- Numbers are **positions, not identifiers**: they shift when a task is removed or moved. Use them to talk about the current state (« je prends la 3.4 »); for durable links, use the `<a id>` anchors, never a number (a number written inside a task's text is not updated either: avoid it).
- When the user names a task by its number, read the current `todo.md` first to confirm which one it is.
- The changelog and the reviews are not numbered by the script (the reviews keep their own numbering).

## Navigation menu and counters

Every backlog file starts (under its H1 title) with the same navigation menu: a table linking the files, the current page shown as `📍 **Label**`, and counters under each link (fixed descriptions for the reviews). Never edit the menu or the counters by hand; they are generated:

```bash
.claude/skills/todo/scripts/progress.sh          # print the summary
.claude/skills/todo/scripts/progress.sh --write  # sort and number todo.md, rewrite the menu in every file
```

Run it from `Frontend/` with the Bash tool (Git Bash: it needs `awk` and `realpath`).

- The script rewrites the block between `<!-- nav:start -->` and `<!-- nav:end -->`: keep these markers.
- Links are computed relative to each file, so moving or adding a backlog file only means editing the `PAGES` list (and the matching `SUBS` entry) at the top of the script, then running it with `--write`; a file without markers gets the menu inserted under its H1.
