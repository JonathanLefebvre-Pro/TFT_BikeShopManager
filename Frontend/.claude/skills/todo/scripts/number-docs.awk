# Numbers sections and items of the other backlog files (decisions, Scalar checklist, Shop review).
# todo.md is numbered by number.awk, docs/todo-details.md by details.awk.
# Idempotent: existing numbers are stripped and recomputed.
# Usage: awk -f number-docs.awk FILE > FILE.tmp
#   ## Title                 -> ## 3. Title
#   - [ ] Case / - [x] Case  -> - [ ] `3.2` Case      (top-level checkboxes, per section)
#   | **Row** | ...          -> | `3.2` **Row** | ...  (table rows starting with a bold cell, e.g. decisions)
# Lines inside the nav block and inside code fences are left untouched.

BEGIN { sec = 0; item = 0; in_nav = 0; in_code = 0 }

/<!-- nav:start -->/ { in_nav = 1 }
/<!-- nav:end -->/   { in_nav = 0; print; next }
in_nav || /^```/ {
  if (/^```/) in_code = !in_code
  print
  next
}
in_code { print; next }

/^## / {
  line = $0
  sub(/^## ([0-9]+\. )?/, "", line)
  sec++; item = 0
  print "## " sec ". " line
  next
}

/^- \[[ x]\] / {
  box = substr($0, 1, 6); rest = substr($0, 7)
  sub(/^`[0-9]+\.[0-9]+` /, "", rest)
  item++
  print box "`" sec "." item "` " rest
  next
}

/^\| (`[0-9]+\.[0-9]+` )?\*\*/ {
  rest = substr($0, 3)
  sub(/^`[0-9]+\.[0-9]+` /, "", rest)
  item++
  print "| `" sec "." item "` " rest
  next
}

{ print }
