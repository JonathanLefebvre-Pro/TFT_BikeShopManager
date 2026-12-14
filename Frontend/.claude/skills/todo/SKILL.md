---
name: todo
description: Rules for keeping the BikeShopManager frontend backlog readable — todo.md (open work by priority, tagged by theme), docs/changelog.md (done work) and the dated reviews in docs/ (angular-review-*.md, ui-review-*.md). Use this skill whenever you add, finish, reprioritize or discuss a frontend task, turn a review into tasks, or when the user asks what to do next, what is left, or for the backlog status — even if they just say "todo", "next steps", "c'est fait", "ajoute ça à la liste" or "où en est-on".
---

# Backlog of the BikeShopManager frontend

The backlog is split by **purpose**, so that `todo.md` stays short enough to read at a glance.
All these files are written in **French**. Paths are relative to `Frontend/`.

| File | Contains | Never contains |
|---|---|---|
| `todo.md` | Open work only, one line per task, grouped by priority, tagged by theme | Done items, long explanations |
| `docs/changelog.md` | Done work, dated, newest first | Open work |
| `docs/angular-review-2026-12-11.md` | Code review (organisation, patterns, tests): dated snapshot, the source of many tasks | Task status: it is never ticked or updated when a task is done |
| `docs/ui-review-2026-12-14.md` | UI review (`anti-ui-slop` skill: states, accessibility, texts, design contract of the home screen): dated snapshot | Task status, same as above |

> Update these files only when the user asked for the change or approved it (finishing a task they asked for counts as approval to record it).

## `todo.md` structure

Sections, in this order: `## 🔴 Maintenant`, `## 🟠 Ensuite`, `## 🟢 Plus tard`, `## ⚪ Idées (seulement si besoin)`, then `## 📎 Détails`. Each H2 is preceded by its fixed anchor (`<a id="now">`, `next`, `later`, `ideas`, `details`), used by the one-line **Sommaire** under the `[!NOTE]` block: keep them.

- 🔴 bug, security or data risk · 🟠 to do soon (missing screen states, accessibility, alignment of Customers / Employees on Stock) · 🟢 cleanup / consistency · ⚪ only if needed.
- The priority is given by the **section**. The icon at the start of a line is its **theme**, not a priority.
- Keep 🔴 short (ideally ≤ 5). If everything is urgent, nothing is: ask the user which ones really block.

### Themes

Every task starts with exactly one theme icon; the legend is in the `[!NOTE]` block of `todo.md`:

🐞 Bug · 🎨 Design et UX · ♿ Accessibilité · 🏗️ Architecture · 🧩 Code · ✅ Bonnes pratiques · 🛠️ Outillage · 🧪 Tests

Pick the theme of the **fix**, not of the symptom (an invalid table structure is ♿ even though it is also HTML). Do not add a new theme without asking the user; if one is added, update the legend.

### One task = one line

```markdown
- [ ] 🎨 **Short title in bold** — why it matters, in a few words · [détail](#d-slug)
```

After `progress.sh --write` it becomes ``- [ ] `2.4` 🎨 **Short title in bold** — …`` (see [Numbering](#numbering)).

- Title: the action (« Créer `app-list-state` »), not the diagnosis.
- At most one line in the list. Anything longer (diagnosis, options, files involved) goes under `## 📎 Détails` in a `### …` block preceded by `<a id="d-slug"></a>`, and the line links to it with `· [détail](#d-slug)`.
- **One detail block per task.** A block linked by two tasks gets only one number: merge the tasks, or split the block.
- A task that comes from a review may also link to it (`· [revue UI](docs/ui-review-2026-12-14.md#…)`) instead of copying the diagnosis.
- No sub-bullets in the priority sections.

## Workflows

### Add a task
1. Pick the priority with the user if it is not obvious, and the theme.
2. Add the one-line task at the end of its section; add a detail block only if a line is not enough.
3. Run the progress script with `--write`.

### Turn a new review into tasks
1. Save the review as `docs/<subject>-review-AAAA-MM-JJ.md` (dated, never edited afterwards).
2. Add it to the `PAGES` list (and a matching `SUBS` entry) of `progress.sh`.
3. Add one line per actionable point to `todo.md`, without duplicating a task already there; ask the user for the priorities of the 🔴 ones.
4. Run the progress script with `--write`.

### Finish a task
1. **Remove** the line from `todo.md` (do not tick it in place), and its detail block if it has one.
2. Add an entry at the top of `docs/changelog.md`, under `## AAAA-MM-JJ` (today; create the heading if missing):
   `- [x] 🎨 **Title** — what changed, main files, tests.` Same theme icon as the task, 1 to 3 lines, no essay.
3. For a UI change, say in the entry what was checked: `npx ng build --configuration development`, `npx ng test --watch=false`, and the render at 375px, 800px and 1280px plus keyboard navigation (or that it was **not** checked).
4. If the work left a follow-up, add it to `todo.md` as a new task instead of leaving notes in the changelog.
5. Run the progress script with `--write`.

### "What's next?" / status
Read the 🔴 then 🟠 sections of `todo.md`; run the script for the numbers. Answer with the next 2–3 tasks, not the whole file.

## Numbering

`todo.md` sections and items are numbered by the script (`number.awk`, run by `progress.sh --write`), never by hand:

- `## 2. 🟠 Ensuite` — every H2 of the file, in order;
- ``- [ ] `2.3` 🎨 **Title**`` — top-level checkboxes, `section.item`;
- `### 2.3 Title` — a detail block gets the number of the task that links to its `#d-slug` anchor.

Rules:
- **Write new tasks and headings without a number**, then run `progress.sh --write`. Existing numbers are stripped and recomputed, so the run is idempotent.
- Numbers are **positions, not identifiers**: they shift when a task is removed or moved. Use them to talk about the current state (« je prends la 2.3 »); for durable links, use the `<a id>` anchors, never a number (a number written inside a task's text is not updated either: avoid it).
- When the user names a task by its number, read the current `todo.md` first to confirm which one it is.
- The changelog and the reviews are not numbered by the script (the reviews keep their own numbering).

## Navigation menu and counters

Every backlog file starts (under its H1 title) with the same navigation menu: a table linking the files, the current page shown as `📍 **Label**`, and counters under each link (fixed descriptions for the reviews). Never edit the menu or the counters by hand; they are generated:

```bash
.claude/skills/todo/scripts/progress.sh          # print the summary
.claude/skills/todo/scripts/progress.sh --write  # number todo.md and rewrite the menu in every file
```

Run it from `Frontend/` with the Bash tool (Git Bash: it needs `awk` and `realpath`).

- The script rewrites the block between `<!-- nav:start -->` and `<!-- nav:end -->`: keep these markers.
- Links are computed relative to each file, so moving or adding a backlog file only means editing the `PAGES` list (and the matching `SUBS` entry) at the top of the script, then running it with `--write`; a file without markers gets the menu inserted under its H1.
