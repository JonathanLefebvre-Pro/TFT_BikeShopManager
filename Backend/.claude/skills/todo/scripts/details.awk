# Numbers and orders the blocks of docs/todo-details.md after the tasks of todo.md.
# Usage: awk -f details.awk todo.md docs/todo-details.md > docs/todo-details.md.tmp
#   (run after number.awk: the task numbers of todo.md must be up to date)
# A block = <a id="d-slug"></a> + "## Title" + its content, up to the next anchor.
#   - its heading gets the number of the task that links to docs/todo-details.md#d-slug: "## 3.1 Title";
#   - blocks are printed in the order of these tasks; blocks no task links to come last, unnumbered,
#     in their current order (a task was removed: delete its block).
# Everything before the first anchor (title, menu, intro) is printed as is.

# --- First file: todo.md --------------------------------------------------
NR == FNR {
  if (match($0, /`#[0-9]+\.[0-9]+`/)) num = substr($0, RSTART + 2, RLENGTH - 3)
  if (match($0, /todo-details\.md#d-[a-z0-9-]+\)/)) {
    slug = substr($0, RSTART + length("todo-details.md#"), RLENGTH - length("todo-details.md#") - 1)
    if (!(slug in task_of)) { task_of[slug] = num; order[++ntasks] = slug }
  }
  next
}

# --- Second file: docs/todo-details.md ------------------------------------
/^<a id="d-[a-z0-9-]+"><\/a>/ {
  slug = $0; sub(/^<a id="/, "", slug); sub(/".*/, "", slug)
  dorder[++nblocks] = slug; block[slug] = $0 "\n"
  next
}
nblocks == 0 { print; next }
/^## / {
  line = $0; sub(/^## ([0-9]+\.[0-9]+ )?/, "", line)
  block[slug] = block[slug] (slug in task_of ? "## " task_of[slug] " " : "## ") line "\n"
  next
}
{ block[slug] = block[slug] $0 "\n" }

# One blank line between two blocks, none at the end of the file.
function print_block(b) {
  sub(/\n+$/, "\n", b)
  printf "%s%s", (printed_any ? "\n" : ""), b
  printed_any = 1
}

END {
  for (i = 1; i <= ntasks; i++) if (order[i] in block) { print_block(block[order[i]]); done[order[i]] = 1 }
  for (i = 1; i <= nblocks; i++) if (!(dorder[i] in done)) print_block(block[dorder[i]])
}
