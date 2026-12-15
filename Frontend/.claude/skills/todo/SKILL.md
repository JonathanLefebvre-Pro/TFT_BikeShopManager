---
name: todo
description: Rules for keeping the BikeShopManager frontend backlog readable — todo.md (open work, one section per theme, sorted by priority), docs/todo-details.md (task details), docs/todo-changelog.md (done work), docs/todo-decisions.md (pending and taken decisions), docs/test-ui-checklist.md (manual browser tests) and the reviews listed in docs/review-index.md (review-angular-*.md, review-ui-*.md). Use this skill whenever you add, finish, reprioritize or discuss a frontend task, record a decision, tick a manual test, turn a review into tasks, or when the user asks what to do next, what is left, or for the backlog status — even if they just say "todo", "next steps", "c'est fait", "ajoute ça à la liste" or "où en est-on".
---

# Backlog of the BikeShopManager frontend

The backlog is split by **purpose**, so that `todo.md` stays short enough to read at a glance.
All these files are written in **French**. Paths are relative to `Frontend/`.

> **Same skill in both projects.** This file and `Backend/.claude/skills/todo/SKILL.md` share the same text and the same scripts: only the project-specific parts differ (file table, themes, examples, checks, manual test tool, review reports). When changing a common rule, change it in both files, and the scripts in both folders.

| File | Contains | Never contains |
|---|---|---|
| `todo.md` | Open work only, two lines per task, one section per theme, sorted by priority then date | Done items, test procedures, long explanations |
| `docs/todo-details.md` | One block per task that needs more than two lines (diagnosis, files, options), numbered and ordered like the tasks | Tasks, status |
| `docs/todo-changelog.md` | Done work: one `## AAAA-MM-JJ` section per day, newest first, and in it one `### <theme>` sub-section per theme, in the order of `todo.md` (sorted by the script) | Open work, icons or emoji in the entries |
| `docs/todo-decisions.md` | Pending decisions (table) and taken decisions with their reason | Implementation details |
| `docs/test-ui-checklist.md` | Reusable manual test procedure in the browser, one group per area, one checkbox per case (menu page « Tests ») | Unit tests to write (those are tasks in `todo.md`) |
| `docs/review-index.md` | The list of the reviews: one item per review (title, date, link to its report, subject) | The findings themselves |
| `docs/review-angular-2026-12-11.md` | Code review report (organisation, patterns, tests): dated snapshot, the source of many tasks | Task status: it is never ticked or updated when a task is done |
| `docs/review-ui-2026-12-14.md` | UI review report (`anti-ui-slop` skill: states, accessibility, texts, design contract of the home screen): dated snapshot | Task status, same as above |

> Update these files only when the user asked for the change or approved it (finishing a task they asked for counts as approval to record it).

**File names in `docs/`** start with their role: `todo-` for what goes with the todo (details, changelog, decisions), `review-<subject>` for a review (`review-<subject>-AAAA-MM-JJ.md` for a dated snapshot, `review-<subject>.md` for a living review, see [Turn a new review into tasks](#turn-a-new-review-into-tasks)), `test-<tool>-checklist.md` for a manual test procedure. Name any new file the same way, and add it to `progress.sh` (`PAGES` for a menu page, `REPORTS` for a review report).

`todo.md` and the other backlog files are written for a reader who does not edit them: no rules note, no entry format, no legend (the section titles and the priority colours speak for themselves). Their rules live in this skill only, the same for both projects: do not add explanatory notes to the files (a one-line intro saying what the file holds is enough).

After every UI change, check the render at 375px, 800px and 1280px and keyboard-only navigation.

## `todo.md` structure

One section per **theme**, in this fixed order:

| Section | Anchor |
|---|---|
| `## 🐞 Bug` | `bug` |
| `## ♿ Accessibilité` | `a11y` |
| `## 🎨 Design et UX` | `design` |
| `## 🧪 Tests` | `tests` |
| `## 📐 Bonnes pratiques` | `practices` |
| `## 🧩 Code` | `code` |
| `## 🏗️ Architecture` | `architecture` |
| `## 🛠️ Outillage` | `tooling` |

- **Headings** look like those of `readme.md`: emoji + name, no number.
- **Sommaire:** under the navigation menu, a `## 📑 Sommaire` heading lists the sections, one link per line (`- [🐞 Bug](#bug)`).
- **Anchors:** each section heading is preceded by its explicit anchor (`<a id="bug"></a>`…), which the Sommaire links to: keep them (automatic anchors of headings with emoji differ between VS Code and GitHub).
- **Section counter:** at the end of each heading line, the script writes the counter of the section, like the one of the menu: `## 🎨 Design et UX · <small><small><small>🟠 6 · 🟢 11 · ⚪ 1</small></small></small>`. A priority without task is not shown; an empty section has no counter. Three nested `<small>`: smaller than the heading and on its baseline (`<sup>` / `<sub>` move it too high / too low; the user validated this choice). GitHub shrinks `<small>` less than the VS Code preview: check on GitHub before changing the number of levels. Never edit it by hand.
- **Empty section:** it stays, with a single line `*Aucune tâche.*` under its heading. Remove that line when adding the first task to the section; write it back when removing the last one.

- Pick the theme of the **fix**, not of the symptom (an invalid table structure is ♿ even though it is also HTML). Do not add a theme without asking the user; if one is added, add its section, anchor and Sommaire line.
- **Sections shared with the other backlog** (`Backend/todo.md` ↔ `Frontend/todo.md`): 🐞 Bug, 🧪 Tests and 🧩 Code keep the same position in both files (1st, 4th and 6th), so that their tasks have the same numbers (`#1.x`, `#4.x`, `#6.x`). When adding or moving a section, keep these positions, in both files.
- **One icon = one theme** in both backlogs: an icon used by a theme of the other backlog is never reused for a different theme (a theme must read the same in both backlogs). Backend themes: 🐞 Bug · 🔒 Sécurité · ✅ Validation et règles métier · 🧪 Tests · 🌐 API · 🧩 Code · 🗄️ Base de données · ⚡ Performance · 💡 Fonctionnalités.
- Manual browser tests and unit tests to write go in 🧪; ESLint, build and dependencies in 🛠️.
- The icon right after the task number on the title line is its **priority**: 🔴 now (bug, security or data risk) · 🟠 soon (missing screen states, accessibility, alignment of Customers / Employees on Stock) · 🟢 later (cleanup, consistency) · ⚪ idea, only if needed.
- **Order inside a section:** by priority (🔴 → 🟠 → 🟢 → ⚪), then by date added, then by current position. `progress.sh --write` sorts the tasks (`sort.awk`, whose `priorities` list holds this order) and orders the blocks of `docs/todo-details.md` like the tasks that link to them (`details.awk`): never reorder by hand.
- Keep 🔴 tasks few (ideally ≤ 5 in the whole file). If everything is urgent, nothing is: ask the user which ones really block.

### One task = a title line and a description line

```markdown
- **Short title in bold** · 🟠 · [détail](docs/todo-details.md#d-slug) · 2026-12-14\
  Why it matters, in a few words
```

After `progress.sh --write` it becomes (see [Numbering](#numbering)):

```markdown
- **Short title in bold** · `#3.4` 🟠 · [détail #3.4](docs/todo-details.md#d-slug) · 2026-12-14\
  Why it matters, in a few words
```

- No `[ ]` checkbox: `todo.md` only holds open work, a finished task leaves the file for the changelog (where entries keep `- [x]`, which the script counts; the test checklist and the living reviews keep their checkboxes too).
- **Title line**, in this order, separated by ` · `: the title in bold (it comes first, so that title and description start in the same column in the rendered preview), the priority icon (the script inserts the number before it), the detail link if there is one, the date added. Then `\` (Markdown line break) if a description follows. Nothing else goes on the title line, not even text after the bold title: a precision goes in the description (the script finds the priority as the last word once the detail link and the date are removed).
- **Date:** ` · AAAA-MM-JJ`, the date the task was added (today for a new task; for a task taken from a review, the date of the review). Never change it when the task is edited or moved: the sort relies on it.
- **Description:** on the next line, indented by two spaces, starting with a capital letter, without date. No `—` between title and description. A task with nothing more to say has no description line (and no trailing `\`).
- **Links of the description:** the other links of a task go in its description, never on the title line:
  - blocked by a decision: start the description with `⏸️ [Décision en attente](docs/todo-decisions.md#en-attente) · ` and make sure the decision is in that table (its « Bloque » column names the task);
  - manual tests: one task per checklist group, ending its description with ` · [checklist](docs/test-ui-checklist.md#<group>)`, never the individual cases;
  - from a review: ` · [revue UI](docs/review-ui-2026-12-14.md#…)` instead of copying the diagnosis.
- **Title:** the action, starting with a verb (« Créer <samp>app-list-state</samp> »), not the diagnosis nor a mere subject (« Écran de connexion »).
- At most these two lines. Anything longer (diagnosis, options, files involved) goes in `docs/todo-details.md`, in a block `<a id="d-slug"></a>` + `## Title` (written without number), and the title line links to it with ` · [détail](docs/todo-details.md#d-slug)`, after the priority icon. The block can go anywhere in the file: the script orders the blocks like the tasks, and writes the task number in the link text (`[détail #3.4]`) and in the block heading (`## 3.4 Title`).
- In `docs/todo-details.md`, links are relative to `docs/`: `todo-decisions.md#en-attente`, `review-ui-2026-12-14.md#…`, `../src/app/…`.
- **One detail block per task.** A block linked by two tasks gets only one number: merge the tasks, or split the block.
- Tasks are separated by a blank line (the script adds it if missing). In the preview, this also spaces the items out.
- No sub-bullets in the theme sections.
- **Code in a task is written `<samp>…</samp>`, not between backticks** (title and description lines): backticks are kept for the task numbers, so that the two do not look alike. Inside `<samp>`, escape `<` `>` `&` as `&lt;` `&gt;` `&amp;`, and `*` `_` as `\*` `\_` (Markdown still applies there): <samp>&lt;label&gt;</samp>, <samp>libs/ui/\*\*</samp>. `docs/todo-details.md` and the other backlog files keep backticks.

## Workflows

### Add a task
1. Pick the theme (its section) and the priority; ask the user for the priority if it is not obvious.
2. Add the task (title line ending with today's date, then description line) anywhere in its theme section, the script sorts it; add a detail block only if two lines are not enough.
3. Run the progress script with `--write`, then check its output (the counters must include the new task) and the place the task was sorted to.

### Turn a new review into tasks
1. Save the report as `docs/review-<subject>-AAAA-MM-JJ.md` for a dated snapshot, never edited afterwards (the usual case), or as `docs/review-<subject>.md` for a living review whose points are checkboxes, removed once fixed and logged in the changelog.
2. List it in `docs/review-index.md`, newest last, in the same format as the tasks: `- **Revue <sujet>** · AAAA-MM-JJ · [rapport](<file name>)\` then its subject on the next line, indented by two spaces.
3. Add it to the `REPORTS` list of `progress.sh` (the report gets the menu, with 🔍 Reviews highlighted), and, for a living review, to `DOCS_NUMBERED` so that its points are numbered.
4. Add one task per actionable point to `todo.md`, in the section of its theme, dated with the date of the review, without duplicating a task already there; ask the user for the priorities of the 🔴 ones.
5. Run the progress script with `--write`.

### Finish a task
1. **Remove** the task (both lines) from `todo.md` (tasks have no checkbox: nothing is ticked in place), and its block in `docs/todo-details.md` if it has one.
2. Add an entry to `docs/todo-changelog.md`, under `## AAAA-MM-JJ` (today), then under the sub-heading of the task's theme: `### ` + its `todo.md` section heading without the counter (`### 🐞 Bug`). Create the heading and the sub-heading if missing, anywhere: `progress.sh --write` sorts the days (newest first) and, in each day, the themes (order of `todo.md`); it does not reorder the entries of a theme. The entry:
   `- [x] **Title** — what changed, main files, tests.` No icon nor emoji in a changelog entry (only the date and theme headings may have one), 1 to 3 lines, no essay.
3. Say in the entry what was checked: `npx ng build --configuration development`, `npx ng test --watch=false`, and for a UI change the render at 375px, 800px and 1280px plus keyboard navigation (or that it was **not** checked).
4. If the work left a follow-up, add it to `todo.md` as a new task instead of leaving notes in the changelog.
5. If it needs a manual check in the browser, add the cases to the matching group of the checklist (and the group task to `todo.md` if it is not there).
6. Run the progress script with `--write`.

### Record a decision
1. A choice that blocks a task goes in the « En attente » table of `docs/todo-decisions.md` (remove the line `*Aucune décision en attente.*` if present; the « Bloque » column names the task), and the task's description starts with `⏸️ [Décision en attente](docs/todo-decisions.md#en-attente) · `.
2. Once decided: move the row to the « Prises » table (decision + reason), then unblock / update the related task in `todo.md` (remove its `⏸️` link).
3. Run the progress script with `--write`.

### Manual tests
1. A new group of cases goes in `docs/test-ui-checklist.md`: one `## Group` per area preceded by its `<a id>` anchor, one `- [ ]` per case (remove the line `*Aucun groupe de tests pour l'instant.*` if present). `todo.md` gets one 🧪 task per group, ending its description with ` · [checklist](docs/test-ui-checklist.md#<group>)`.
2. Tick the cases as they are checked. When a whole group is ticked: remove its task from `todo.md` and add a changelog entry (« Navigateur : <groupe> vérifié »).
3. Leave the ticked cases in the checklist: it is reused after big changes — then untick them.

### "What's next?" / status
Look for the 🔴 then 🟠 tasks of `todo.md`, across all sections, and the pending decisions; run the script for the counters. Answer with the next 2–3 tasks, not the whole file.

## Numbering

Numbers are written by the scripts (run by `progress.sh --write`), never by hand:

- `todo.md` (`number.awk`): headings are **not** numbered, but their position (Sommaire excluded) is the section number: 🧪 is the 4th section, so its tasks are ``- **Title** · `#4.4` 🟠``; the detail link of the title line becomes `[détail #4.4](docs/todo-details.md#d-slug)`;
- `docs/todo-details.md` (`details.awk`): `## 3.4 Title` — a detail block gets the number of the task that links to its `#d-slug` anchor; a block no task links to stays unnumbered, at the end: delete it;
- decisions, test checklist and living reviews (`number-docs.awk`, files of `DOCS_NUMBERED`): `## 2. Title` for every H2; ``- [ ] `2.3` Case`` for top-level checkboxes; ``| `1.2` **Sujet** | …`` for table rows starting with a bold cell (decisions).

Rules:
- **Write new tasks, cases and headings without a number**, then run `progress.sh --write`. Existing numbers are stripped and recomputed, so the run is idempotent.
- Numbers are **positions, not identifiers**: they shift when a task is removed or moved. Use them to talk about the current state (« je prends la 3.4 »); for durable links between files, use the `<a id>` anchors, never a number (a number written inside a task's text is not updated either: avoid it).
- When the user names a task by its number, read the current `todo.md` first to confirm which one it is.
- Not numbered by the script: `docs/todo-changelog.md` (new entries go on top and would shift every number), `docs/review-index.md` and the dated review reports (they keep their own numbering).

## Navigation menu and counters

Every backlog file and every review report starts (under its H1 title) with the same navigation menu: a table linking the 6 pages, the current page shown as `📍 **Label**` (in a review report: `📍 [**Reviews**](review-index.md)`), and live counters under each link. Never edit the menu or the counters by hand; they are generated:

```bash
.claude/skills/todo/scripts/progress.sh          # print the summary
.claude/skills/todo/scripts/progress.sh --write  # sort and number todo.md and docs/todo-details.md, sort the changelog, number the other files, rewrite the menu in every file
```

Run it from `Frontend/` with the Bash tool (Git Bash: it needs `awk` and `realpath`).

- The script rewrites the block between `<!-- nav:start -->` and `<!-- nav:end -->`: keep these markers.
- The menu has the same pages, in the same order and with the same icons, in the two backlogs (`Frontend/` and `Backend/`): 📋 To-do · 📎 Détails · 📜 Changelog · ⚖️ Décisions · 🧪 Tests · 🔍 Reviews. Keep it so in both scripts.
- Links are computed relative to each file, so moving or adding a backlog file only means editing the `PAGES` list (and the matching `SUBS` counter) or the `REPORTS` list at the top of the script, then running it with `--write`; a file without markers gets the menu inserted under its H1.
