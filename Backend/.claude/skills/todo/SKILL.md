---
name: todo
description: Rules for keeping the BikeShopManager backlog readable — todo.md (open work by priority), docs/changelog.md (done work), docs/decisions.md (pending and taken decisions), docs/tests/scalar-checklist.md (manual Scalar tests) and docs/shop-schema-review.md. Use this skill whenever you add, finish, reprioritize or discuss a task, record a decision, tick a manual test, or when the user asks what to do next, what is left, or for the backlog status — even if they just say "todo", "next steps", "c'est fait", "ajoute ça à la liste" or "où en est-on".
---

# Backlog of the BikeShopManager backend

The backlog is split by **purpose**, so that `todo.md` stays short enough to read at a glance.
All these files are written in **French**.

| File | Contains | Never contains |
|---|---|---|
| `todo.md` | Open work only, one line per task, grouped by priority | Done items, test procedures, long explanations |
| `docs/changelog.md` | Done work, dated, newest first | Open work |
| `docs/decisions.md` | Pending decisions (table) and taken decisions with their reason | Implementation details |
| `docs/tests/scalar-checklist.md` | Reusable manual test procedure, one group per area, one checkbox per case | Unit tests to write (those are tasks in `todo.md`) |
| `docs/shop-schema-review.md` | Issues found in `Database/init/init_Shop.sql` (draft schema, not used yet) | Anything not about the Shop schema |

> The golden rule of `bikeshop-backend-overview` still applies: update these files only when the user asked for the change or approved it (finishing a task they asked for counts as approval to record it).

## `todo.md` structure

Sections, in this order: `## 🔴 Maintenant`, `## 🟠 Ensuite`, `## 🟢 Plus tard`, `## ⚪ Idées (seulement si besoin)`, then `## 📎 Détails`.

- 🔴 bug, security or data risk · 🟠 to do soon · 🟢 cleanup / consistency · ⚪ only if needed.
- The priority is given by the **section**, not by an icon on the line.
- Keep 🔴 short (ideally ≤ 5). If everything is urgent, nothing is: ask the user which ones really block.

### One task = one line

```markdown
- **Short title in bold** — why it matters, in a few words · [détail](#d-slug)
```

After `progress.sh --write` it becomes ``- `2.4` **Short title in bold** — …`` (see [Numbering](#numbering)).

- No checkbox: a task is never ticked in `todo.md`, it leaves the file for the changelog when done (only the changelog and the Scalar checklist use `[x]`).

- Title: the action (« Remettre `[Authorize]` sur le stock »), not the diagnosis.
- At most one line in the list. Anything longer (diagnosis, options, files involved) goes under `## 📎 Détails` in a `### …` block preceded by `<a id="d-slug"></a>`, and the line links to it with `· [détail](#d-slug)`.
- Blocked by a decision: add `⏸️ [décision …](docs/decisions.md#en-attente)` and make sure the decision is in that table.
- Manual tests: one line per checklist group, linking to its anchor (`docs/tests/scalar-checklist.md#<group>`), never the individual cases.
- No sub-bullets in the priority sections.

## Workflows

### Add a task
1. Pick the priority with the user if it is not obvious.
2. Add the one-line task at the end of its section; add a detail block only if a line is not enough.
3. Run the progress script with `--write`.

### Finish a task
1. **Remove** the line from `todo.md` (do not tick it in place), and its detail block if it has one.
2. Add an entry at the top of `docs/changelog.md`, under `## AAAA-MM-JJ` (today; create the heading if missing):
   `- [x] **Title** — what changed, main files, tests.` 1 to 3 lines, no essay.
3. If the work left a follow-up, add it to `todo.md` as a new task instead of leaving notes in the changelog.
4. If it needs a manual check in Scalar, add the cases to the matching group of the checklist (and the group line to `todo.md` if it is not there).
5. Run the progress script with `--write`.

### Record a decision
Move the row from « En attente » to the « Prises » table of `docs/decisions.md` (decision + reason), then unblock / update the related task in `todo.md`.

### Manual tests
Tick cases in `docs/tests/scalar-checklist.md`. When a whole group is ticked: remove its line from `todo.md` and add a changelog entry (« Scalar : <groupe> vérifié »). Leave the ticked cases in the checklist: it is reused after big changes (e.g. after `[Authorize]` is restored) — then untick them.

### "What's next?" / status
Read the 🔴 then 🟠 sections of `todo.md` and the pending decisions; run the script for the numbers. Answer with the next 2–3 tasks, not the whole file.

## Numbering

Sections and items are numbered by the script (`number.awk`, run by `progress.sh --write`), never by hand:

- `## 2. 🟠 Ensuite` — every H2 of the file, in order;
- ``- `2.3` **Title**`` — top-level bullets of `todo.md` before `<a id="details">` (tasks), `section.item`; bullets of the detail blocks are not numbered;
- ``- [ ] `2.3` Case`` — top-level checkboxes in the other files (Scalar checklist, Shop review), `section.item`;
- ``| `1.2` **Sujet** | …`` — table rows starting with a bold cell (decisions);
- `### 2.3 Title` — a detail block of `todo.md` gets the number of the task that links to its `#d-slug` anchor.

Rules:
- **Write new tasks, cases and headings without a number**, then run `progress.sh --write`. Existing numbers are stripped and recomputed, so the run is idempotent.
- Numbers are **positions, not identifiers**: they shift when a task is removed or moved. Use them to talk about the current state (« je prends la 2.3 »); for durable links between files, use the `<a id>` anchors, never a number.
- When the user names a task by its number, read the current `todo.md` first to confirm which one it is.
- `docs/changelog.md` is not numbered (new entries go on top and would shift every number).

## Navigation menu and counters

Every backlog file starts (under its H1 title) with the same navigation menu: a table linking the 5 files, the current page shown as `📍 **Label**`, and live counters under each link. Never edit the menu or the counters by hand; they are generated:

```bash
.claude/skills/todo/scripts/progress.sh          # print the summary
.claude/skills/todo/scripts/progress.sh --write  # rewrite the menu in all 5 files
```

- The script rewrites the block between `<!-- nav:start -->` and `<!-- nav:end -->`: keep these markers.
- Links are computed relative to each file, so moving or adding a backlog file only means editing the `PAGES` list (and the matching `SUBS` counter) at the top of the script, then running it with `--write`; a file without markers gets the menu inserted under its H1.
