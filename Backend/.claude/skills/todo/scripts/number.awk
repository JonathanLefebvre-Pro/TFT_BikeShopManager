# Numbers sections and items of a backlog file. Idempotent: existing numbers are stripped and recomputed.
# Usage: awk [-v plain=1] -f number.awk FILE FILE > FILE.tmp   (the file is read twice)
#   ## Title                 -> ## 3. Title
#   - [ ] Task / - [x] Case  -> - [ ] `3.2` Task      (top-level checkboxes, per section)
#   - Task   (with plain=1)  -> - `3.2` Task          (top-level bullets before <a id="details">: todo.md tasks)
#   | **Row** | ...          -> | `3.2` **Row** | ...  (table rows starting with a bold cell, e.g. decisions)
#   <a id="d-slug"></a> + ### Detail -> ### 3.2 Detail  (number of the task that links to #d-slug)
# Lines inside the nav block and inside code fences are left untouched.

function reset_state() { sec = 0; item = 0; in_nav = 0; in_code = 0; in_details = 0; pending = "" }

FNR == 1 { reset_state() }

/<!-- nav:start -->/ { in_nav = 1 }
/<!-- nav:end -->/   { in_nav = 0; if (NR != FNR) print; next }
in_nav || /^```/ {
  if (/^```/) in_code = !in_code
  if (NR != FNR) print
  next
}
in_code { if (NR != FNR) print; next }

/^## / {
  line = $0
  sub(/^## ([0-9]+\. )?/, "", line)
  sec++; item = 0
  if (NR != FNR) print "## " sec ". " line
  next
}

/^<a id="details"><\/a>/ { in_details = 1; if (NR != FNR) print; next }

/^- \[[ x]\] / || (plain && !in_details && /^- /) {
  if (/^- \[[ x]\] /) { box = substr($0, 1, 6); rest = substr($0, 7) }
  else                 { box = "- ";              rest = substr($0, 3) }
  sub(/^`[0-9]+\.[0-9]+` /, "", rest)
  item++; num = sec "." item
  if (NR == FNR) {
    # First pass: remember which task links to which detail anchor.
    if (match(rest, /\(#d-[a-z0-9-]+\)/)) task_of[substr(rest, RSTART + 2, RLENGTH - 3)] = num
    next
  }
  print box "`" num "` " rest
  next
}

/^\| (`[0-9]+\.[0-9]+` )?\*\*/ {
  rest = substr($0, 3)
  sub(/^`[0-9]+\.[0-9]+` /, "", rest)
  item++
  if (NR != FNR) print "| `" sec "." item "` " rest
  next
}

/^<a id="d-[a-z0-9-]+"><\/a>/ {
  pending = $0
  sub(/^<a id="/, "", pending); sub(/".*/, "", pending)
  if (NR != FNR) print
  next
}

/^### / && pending != "" {
  line = $0
  sub(/^### ([0-9]+\.[0-9]+ )?/, "", line)
  pending_num = task_of[pending]; pending = ""
  if (NR != FNR) print (pending_num != "" ? "### " pending_num " " line : "### " line)
  next
}

NR != FNR { print }
