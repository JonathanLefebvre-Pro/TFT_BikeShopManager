# Sorts the tasks of each theme section of todo.md: by priority (order below), then by date
# added (the "· AAAA-MM-JJ" at the end of the title line), then by current position (stable sort).
# Usage: awk -f sort.awk todo.md > todo.md.tmp    (run before number.awk, which renumbers and re-spaces)
# A task = a "- " line (title) and the indented lines below it (description). Blank lines between
# tasks are dropped here: number.awk puts one back between every two tasks.
# Code fences in the theme sections are left untouched. The detail blocks (docs/todo-details.md)
# are ordered by details.awk.

BEGIN {
  # Priority order, most urgent first. Keep in sync with the legend of todo.md and SKILL.md.
  split("🔴 🟠 🟢 ⚪", priorities, " ")
  for (i in priorities) rank[priorities[i]] = i
  n = 0; blank = 0
}

# Title line: "- **Title** · `#2.3` 🟠 · [détail #2.3](…) · 2026-12-14\" (link optional).
function strip_suffixes(title,    t) {
  t = title; sub(/\\$/, "", t)
  sub(/ · [0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]$/, "", t)
  sub(/ · \[détail[^]]*\]\([^)]*\)$/, "", t)
  return t
}

function priority_rank(title,    t) {
  t = strip_suffixes(title)
  sub(/.* /, "", t)                       # last word once the link and date are removed: the priority icon
  return (t in rank) ? rank[t] : 99
}

function task_date(text,    d) {
  sub(/\\$/, "", text)
  if (match(text, /· [0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]$/)) return substr(text, RSTART + length("· "))
  return "9999-99-99"                     # no date: after the dated tasks of the same priority
}

function flush(    i, j, k, tmp) {
  finish_key()
  if (n == 0) return
  # Insertion sort on the keys (a section holds a few dozen tasks at most).
  for (i = 1; i <= n; i++) order[i] = i
  for (i = 2; i <= n; i++) {
    tmp = order[i]
    for (j = i - 1; j >= 1 && key[order[j]] > key[tmp]; j--) order[j + 1] = order[j]
    order[j + 1] = tmp
  }
  for (k = 1; k <= n; k++) printf "%s", block[order[k]]
  delete key; delete block; delete title; delete order
  n = 0
  if (blank) { print ""; blank = 0 }
}

# Everything before the first section heading (menu, table of contents) is left untouched.
/^## / && !/^## 📑 Sommaire/ { started = 1 }
!started { print; next }

/^```/ { flush(); in_code = !in_code; print; next }
in_code { print; next }

/^- / {
  finish_key()
  n++
  block[n] = $0 "\n"; last = $0
  title[n] = $0
  blank = 0
  next
}

/^  +[^ ]/ && n > 0 {
  block[n] = block[n] $0 "\n"; last = $0
  next
}

/^$/ && n > 0 { blank = 1; finish_key(); next }

{ finish_key(); flush(); print }

# The key is computed once the whole task is read (its date is on its last line).
function finish_key() {
  if (n > 0 && !(n in key)) key[n] = sprintf("%02d|%s|%04d", priority_rank(title[n]), task_date(title[n]), n)
}

END { finish_key(); flush() }
