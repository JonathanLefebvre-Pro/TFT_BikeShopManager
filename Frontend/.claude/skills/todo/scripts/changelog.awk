# Sorts docs/todo-changelog.md: the "## AAAA-MM-JJ" sections newest first, then, inside every "## "
# section, its "### <theme>" sub-sections in the order of the theme sections of todo.md.
# Usage: awk -f changelog.awk todo.md docs/todo-changelog.md > docs/todo-changelog.md.tmp
# - Everything before the first "## " heading (title, menu, format note) is left untouched.
# - "## " sections that are not a date (e.g. the history) keep their order, after the dated ones.
# - In a section, the lines before its first "### " (the "## " heading, an intro) stay first; a
#   "### " sub-section is its heading, the <a id> anchor line above it (blank lines between them
#   allowed), and every line below it.
# - A "### " heading that is not a theme of todo.md goes after the themes (stable sort).
# - Blank lines: one between blocks, one at the end of each section (the entries are not touched).

# --- todo.md: theme order -------------------------------------------------
FNR == NR {
  if ($0 ~ /^## / && $0 !~ /Sommaire/) {
    t = substr($0, 4); sub(/ · <small>.*$/, "", t)
    rank[t] = ++themes
  }
  next
}

# --- changelog ------------------------------------------------------------
function trim(arr, len) {                 # drops the blank lines at the end of arr[1..len]
  while (len > 0 && arr[len] ~ /^[ \t]*$/) len--
  return len
}

function theme_rank(head,    t) {
  t = substr(head, 5)
  return (t in rank) ? rank[t] : themes + 1
}

# Stores the section being read (lines sec[1..sec_n]) as section number nsec, its sub-sections sorted.
function end_section(    i, j, k, tmp, nb, start, stop, out, o) {
  if (!in_section) return
  nsec++
  # Split: intro = lines before the first sub-section; block b = from bstart[b] to the line before bstart[b+1].
  nb = 0
  for (i = 1; i <= sec_n; i++) {
    if (sec[i] ~ /^### /) {
      start = i
      j = i - 1
      while (j > 1 && sec[j] ~ /^[ \t]*$/) j--
      if (j > 1 && sec[j] ~ /^<a id=/) start = j
      bstart[++nb] = start; bhead[nb] = sec[i]
    }
  }
  bstart[nb + 1] = sec_n + 1
  o = 0
  stop = (nb > 0) ? bstart[1] - 1 : sec_n
  for (i = 1; i <= stop; i++) out[++o] = sec[i]
  if (nb > 0) {
    o = trim(out, o)
    for (i = 1; i <= nb; i++) ord[i] = i
    for (i = 2; i <= nb; i++) {            # stable insertion sort on the theme rank
      tmp = ord[i]
      for (j = i - 1; j >= 1 && theme_rank(bhead[ord[j]]) > theme_rank(bhead[tmp]); j--) ord[j + 1] = ord[j]
      ord[j + 1] = tmp
    }
    for (k = 1; k <= nb; k++) {
      i = ord[k]
      out[++o] = ""
      blen = 0
      for (j = bstart[i]; j < bstart[i + 1]; j++) blk[++blen] = sec[j]
      blen = trim(blk, blen)
      for (j = 1; j <= blen; j++) out[++o] = blk[j]
    }
  }
  o = trim(out, o)
  text = ""
  for (i = 1; i <= o; i++) text = text out[i] "\n"
  sections[nsec] = text
  heading = out[1]
  sdate[nsec] = (heading ~ /^## [0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9][ \t]*$/) ? substr(heading, 4, 10) : ""
  sec_n = 0; in_section = 0
}

/^## / { end_section(); in_section = 1 }

{
  if (in_section) sec[++sec_n] = $0
  else head_lines[++head_n] = $0
}

END {
  end_section()
  for (i = 1; i <= head_n; i++) print head_lines[i]
  # Dated sections newest first (stable), then the others in their order.
  n = 0
  for (i = 1; i <= nsec; i++) if (sdate[i] != "") sorder[++n] = i
  for (i = 2; i <= n; i++) {
    tmp = sorder[i]
    for (j = i - 1; j >= 1 && sdate[sorder[j]] < sdate[tmp]; j--) sorder[j + 1] = sorder[j]
    sorder[j + 1] = tmp
  }
  for (i = 1; i <= nsec; i++) if (sdate[i] == "") sorder[++n] = i
  for (i = 1; i <= n; i++) {
    printf "%s", sections[sorder[i]]
    if (i < n) print ""
  }
}
