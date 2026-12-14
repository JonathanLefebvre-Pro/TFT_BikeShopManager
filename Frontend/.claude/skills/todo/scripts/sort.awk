# Sorts the tasks of each theme section of todo.md: by priority (order below), then by date
# added (the "· AAAA-MM-JJ" at the end of the task), then by current position (stable sort).
# Usage: awk -f sort.awk FILE > FILE.tmp    (run before number.awk, which renumbers and re-spaces)
# A task = a "- " line (title) and the indented lines below it (description). Blank lines between
# tasks are dropped here: number.awk puts one back between every two tasks.
# The detail blocks (after <a id="details">) are put in the order of the tasks that link to them.
# Code fences in the theme sections are left untouched.

BEGIN {
  # Priority order, most urgent first. Keep in sync with the legend of todo.md and SKILL.md.
  split("🔴 🟠 🟢 ⚪", priorities, " ")
  for (i in priorities) rank[priorities[i]] = i
  n = 0; blank = 0
}

function priority_rank(title,    t) {
  t = title; sub(/\\$/, "", t)
  sub(/.* /, "", t)                       # last word of the title line: the priority icon
  return (t in rank) ? rank[t] : 99
}

function task_date(text,    d) {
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
  for (k = 1; k <= n; k++) {
    printf "%s", block[order[k]]
    # Remember the order of the detail links, to sort the detail blocks the same way.
    if (match(block[order[k]], /\(#d-[a-z0-9-]+\)/)) slugs[++nslugs] = substr(block[order[k]], RSTART + 2, RLENGTH - 3)
  }
  delete key; delete block; delete title; delete order
  n = 0
  if (blank) { print ""; blank = 0 }
}

/^<a id="details">/ { flush(); details = 1 }

# Details section: everything up to the first detail anchor is printed as is; each detail block
# (from its <a id="d-slug"></a> to the next one) is kept and printed at the end, in task order.
details && /^<a id="d-[a-z0-9-]+"><\/a>/ {
  slug = $0; sub(/^<a id="/, "", slug); sub(/".*/, "", slug)
  dorder[++ndetails] = slug; dblock[slug] = $0 "\n"
  next
}
details && ndetails > 0 { dblock[slug] = dblock[slug] $0 "\n"; next }
details { print; next }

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
  if (n > 0 && !(n in key)) key[n] = sprintf("%02d|%s|%04d", priority_rank(title[n]), task_date(last), n)
}

function print_details(    i, s, first, printed) {
  first = 1
  for (i = 1; i <= nslugs; i++) {
    s = slugs[i]
    if ((s in dblock) && !(s in printed)) { print_block(dblock[s], first); first = 0; printed[s] = 1 }
  }
  # Blocks no task links to: kept, after the others, in their current order.
  for (i = 1; i <= ndetails; i++) {
    s = dorder[i]
    if (!(s in printed)) { print_block(dblock[s], first); first = 0; printed[s] = 1 }
  }
}

# One blank line between two blocks, none at the end of the file.
function print_block(b, first) {
  sub(/\n+$/, "\n", b)
  printf "%s%s", (first ? "" : "\n"), b
}

END { finish_key(); flush(); print_details() }
