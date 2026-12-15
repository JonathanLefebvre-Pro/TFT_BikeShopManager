# Numbers the tasks of todo.md and writes the counter of each section. Idempotent: existing numbers
# and counters are stripped and recomputed.
# Usage: awk -f number.awk todo.md todo.md > todo.md.tmp   (the file is read twice: the first pass counts)
#   ## Title                 -> ## Title · <small><small><small>🟠 6 · 🟢 11</small></small></small>   (smaller, on the heading's baseline)
#   (headings stay unnumbered, their position is the section number; the counter gives the tasks of the
#   section per priority, a priority without task is not shown, an empty section has no counter)
#   - **Task** · 🟠 · [détail](docs/todo-details.md#d-slug) · 2026-12-14
#     -> - **Task** · `#3.2` 🟠 · [détail #3.2](docs/todo-details.md#d-slug) · 2026-12-14
#   (top-level list items, per section; the line below a task, indented by two spaces, is its description)
# The detail blocks themselves (docs/todo-details.md) are numbered by details.awk.
# Lines inside the nav block, the table of contents and code fences are left untouched.

BEGIN { npriorities = split("🔴 🟠 🟢 ⚪", priorities, " ") }

FNR == 1 { sec = 0; item = 0; in_nav = 0; in_code = 0; in_toc = 0; after_heading = 0; prev = ""; cur = "" }

# Priority icon of a title line: its last word once the optional detail link and the date are removed.
function priority_of(line) {
  sub(/\\$/, "", line)
  sub(/ · [0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]$/, "", line)
  sub(/ · \[détail[^]]*\]\([^)]*\)$/, "", line)
  sub(/.* /, "", line)
  return line
}

function section_counter(s,    i, p, out) {
  out = ""
  for (i = 1; i <= npriorities; i++) {
    p = priorities[i]
    if (count[s, p] > 0) out = out (out == "" ? "" : " · ") p " " count[s, p]
  }
  return out == "" ? "" : "<small><small><small>" out "</small></small></small>"
}

# Previous input line (second pass), used to keep a blank line between tasks.
NR != FNR { prev = cur; cur = $0 }

/<!-- nav:start -->/ { in_nav = 1 }
/<!-- nav:end -->/   { in_nav = 0; if (NR != FNR) print; next }
in_nav || /^```/ {
  if (/^```/) in_code = !in_code
  if (NR != FNR) print
  next
}
in_code { if (NR != FNR) print; next }

# The table of contents is not a section: its links are neither tasks nor counted.
/^## 📑 Sommaire/ { in_toc = 1; if (NR != FNR) print; next }

# Section headings are not numbered in the text (like readme.md), but their position gives the
# first part of the task numbers: Bug = 1, Accessibilité = 2… The section counter ends the heading line.
/^## / {
  line = $0
  sub(/^## ([0-9]+\. )?/, "", line)
  sub(/( ·)? *(<sup>|<sub>|<small>)*(<sub>|<small>)[^<]*(<\/small>|<\/sub>)(<\/sub>|<\/sup>|<\/small>)*$/, "", line)
  sec++; item = 0; in_toc = 0
  if (NR != FNR) {
    counter = section_counter(sec)
    print "## " line (counter != "" ? " · " counter : "")
    after_heading = 1
  }
  next
}

in_toc { if (NR != FNR) print; next }

# Second pass, right under a heading: drop blank lines (and a counter line left by an older format),
# then put back one blank line.
after_heading {
  if ($0 == "" || $0 ~ /^<sub>(🔴|🟠|🟢|⚪) [0-9]/) next
  after_heading = 0
  print ""
  prev = ""
}

/^- / && sec > 0 {
  rest = substr($0, 3)
  sub(/^\[[ x]\] /, "", rest)
  item++; num = sec "." item
  if (NR == FNR) { count[sec, priority_of(rest)]++; next }
  bs = ""
  if (rest ~ /\\$/) { bs = "\\"; rest = substr(rest, 1, length(rest) - 1) }
  # Tasks are separated by a blank line, for readability.
  if (item > 1 && prev != "") print ""
  # Suffixes after the priority icon: " · [détail #2.3](docs/todo-details.md#d-slug)" and " · AAAA-MM-JJ".
  date = ""; link = ""
  if (match(rest, / · [0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]$/)) { date = substr(rest, RSTART); rest = substr(rest, 1, RSTART - 1) }
  if (match(rest, / · \[détail[^]]*\]\(docs\/todo-details\.md#d-[a-z0-9-]+\)$/)) {
    link = substr(rest, RSTART); rest = substr(rest, 1, RSTART - 1)
    sub(/\[détail[^]]*\]/, "[détail #" num "]", link)
  }
  # Title line: "**Title** · `#2.3` 🟠" -> the number goes between the separator and the priority icon.
  if (match(rest, / · (`#?[0-9]+\.[0-9]+` |#[0-9]+\.[0-9]+ )?[^ ]+$/)) {
    icon = substr(rest, RSTART + length(" · ")); sub(/^(`#?[0-9]+\.[0-9]+`|#[0-9]+\.[0-9]+) /, "", icon)
    print "- " substr(rest, 1, RSTART - 1) " · `#" num "` " icon link date bs
  } else {
    print "- " rest link date bs
  }
  next
}

# Second line of a task (its description, indented): re-indented by two spaces.
/^  +[^ ]/ && item > 0 {
  if (NR == FNR) next
  line = $0; sub(/^ +/, "", line)
  print "  " line
  next
}

NR != FNR { print }
