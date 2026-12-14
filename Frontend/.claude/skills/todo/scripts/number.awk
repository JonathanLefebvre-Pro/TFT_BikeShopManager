# Numbers sections and items of a backlog file. Idempotent: existing numbers are stripped and recomputed.
# Usage: awk -f number.awk FILE FILE > FILE.tmp   (the file is read twice)
#   ## Title                 -> ## 3. Title
#   - **Task** · 🎨         -> - **Task** · `#3.2` 🎨  (top-level list items before the details section, per section;
#                                                   the line below a task, indented by two spaces, is its description)
#   <a id="d-slug"></a> + ### Detail -> ### 3.2 Detail  (number of the task that links to #d-slug)
# Lines inside the nav block and inside code fences are left untouched. Tables are never numbered
# (the backend version also numbered rows starting with a bold cell, for its decisions file).

function reset_state() { prev = ""; cur = ""; sec = 0; item = 0; in_nav = 0; in_code = 0; in_details = 0; pending = "" }

FNR == 1 { reset_state() }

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

/^## / {
  line = $0
  sub(/^## ([0-9]+\. )?/, "", line)
  sec++; item = 0
  if (NR != FNR) print "## " sec ". " line
  next
}

/^<a id="details">/ { in_details = 1 }

/^- / && !in_details {
  rest = substr($0, 3)
  sub(/^\[[ x]\] /, "", rest)
  bs = ""
  if (rest ~ /\\$/) { bs = "\\"; rest = substr(rest, 1, length(rest) - 1) }
  item++; num = sec "." item
  if (NR == FNR) {
    # First pass: remember which task links to which detail anchor.
    if (match(rest, /\(#d-[a-z0-9-]+\)/)) task_of[substr(rest, RSTART + 2, RLENGTH - 3)] = num
    next
  }
  # Tasks are separated by a blank line, for readability.
  if (item > 1 && prev != "") print ""
  # Title line: "**Title** · `#2.3` 🎨" -> the number goes between the separator and the theme icon.
  if (match(rest, / · (`#?[0-9]+\.[0-9]+` |#[0-9]+\.[0-9]+ )?[^ ]+$/)) {
    icon = substr(rest, RSTART + length(" · ")); sub(/^(`#?[0-9]+\.[0-9]+`|#[0-9]+\.[0-9]+) /, "", icon)
    print "- " substr(rest, 1, RSTART - 1) " · `#" num "` " icon bs
  } else {
    print "- " rest bs
  }
  next
}

# Second line of a task (its description, indented): it may hold the detail link.
/^  +[^ ]/ && !in_details && item > 0 {
  if (NR == FNR) {
    if (match($0, /\(#d-[a-z0-9-]+\)/)) task_of[substr($0, RSTART + 2, RLENGTH - 3)] = sec "." item
    next
  }
  line = $0; sub(/^ +/, "", line)
  print "  " line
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
