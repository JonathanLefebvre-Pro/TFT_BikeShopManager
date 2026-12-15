#!/usr/bin/env bash
# Computes the backlog counters from the files themselves (never maintained by hand)
# and keeps the navigation menu identical in every backlog file.
#   progress.sh          -> print the summary
#   progress.sh --write  -> also sort (see sort.awk) and number (see number.awk) the tasks of todo.md,
#                           number and order the blocks of docs/todo-details.md (see details.awk),
#                           sort docs/todo-changelog.md by date, then by theme of todo.md (see changelog.awk),
#                           number the files of DOCS_NUMBERED: decisions, test checklist, living reviews (see number-docs.awk)
#                           and (re)write the menu between <!-- nav:start --> and <!-- nav:end -->
#                           in every backlog file and every review report (inserted under the H1 title
#                           if the markers are missing)
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/../../../.." && pwd)"
SCRIPTS="$(dirname "${BASH_SOURCE[0]}")"
TODO="$ROOT/todo.md"
DETAILS="$ROOT/docs/todo-details.md"
CHANGELOG="$ROOT/docs/todo-changelog.md"
DECISIONS="$ROOT/docs/todo-decisions.md"
TESTS="$ROOT/docs/test-scalar-checklist.md"
REVIEWS="$ROOT/docs/review-index.md"

# Menu order: file | icon | label. Same pages, order and icons as the frontend menu.
PAGES=(
  "$TODO|📋|To-do"
  "$DETAILS|📎|Détails"
  "$CHANGELOG|📜|Changelog"
  "$DECISIONS|⚖️|Décisions"
  "$TESTS|🧪|Tests"
  "$REVIEWS|🔍|Reviews"
)

# Review reports, listed in docs/review-index.md: not in the menu, but they get it, with Reviews highlighted.
SHOP="$ROOT/docs/review-shop-schema.md"
REPORTS=("$SHOP")

# Files numbered by number-docs.awk. todo.md and docs/todo-details.md have their own scripts; the
# changelog is not numbered (new entries go on top and would shift every number).
DOCS_NUMBERED=("$DECISIONS" "$TESTS" "$SHOP")

# --- Counters -------------------------------------------------------------

# Open tasks of todo.md per priority: the icon that ends the title line once the optional detail link
# and the date are removed (🔴 / 🟠 / 🟢 / ⚪). The Sommaire links have no such icon.
count_priority() {
  awk -v icon="$1" '
    /^- / {
      line = $0; sub(/\\$/, "", line)
      sub(/ · [0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]$/, "", line)
      sub(/ · \[détail[^]]*\]\([^)]*\)$/, "", line)
      sub(/.* /, "", line)
      if (line == icon) n++
    }
    END { print n + 0 }' "$TODO"
}

red=$(count_priority "🔴")
orange=$(count_priority "🟠")
green=$(count_priority "🟢")
idea=$(count_priority "⚪")
details_count=$(grep -c '^<a id="d-' "$DETAILS" || true)
done_count=$(grep -c '^- \[x\]' "$CHANGELOG" || true)
# Rows of the "En attente" table of todo-decisions.md
pending=$(awk '/^## /{ inside = index($0, "En attente") > 0; next } inside && /^\| (`[0-9.]+` )?\*\*/ { n++ } END { print n + 0 }' "$DECISIONS")
tests_open=$(grep -cE '^\s*- \[ \]' "$TESTS" || true)
tests_total=$(grep -cE '^\s*- \[[ x]\]' "$TESTS" || true)
shop_open=$(grep -c '^- \[ \]' "$SHOP" || true)
today=$(date +%F)

SUBS=(
  "🔴 $red · 🟠 $orange · 🟢 $green · ⚪ $idea"
  "$details_count tâches détaillées"
  "$done_count faits"
  "$pending en attente"
  "$((tests_total - tests_open)) / $tests_total cas vérifiés"
  "${#REPORTS[@]} revue(s) · $shop_open points ouverts"
)

echo "todo.md   : 🔴 $red  🟠 $orange  🟢 $green  ⚪ $idea  (ouvertes : $((red + orange + green + idea)))"
echo "détails   : $details_count blocs"
echo "changelog : $done_count entrées"
echo "décisions : $pending en attente"
echo "tests     : $((tests_total - tests_open)) / $tests_total cas vérifiés"
echo "reviews   : ${#REPORTS[@]} revue(s), $shop_open points ouverts dans la revue Shop"

[[ "${1:-}" == "--write" ]] || exit 0

# --- Navigation menu ------------------------------------------------------

# Menu for one file: links are relative to that file; the highlighted page ($2: the file itself, or
# docs/review-index.md for a review report) is shown as "📍 **Label**".
build_nav() {
  local current="$1" highlighted="$2" dir head="|" sep="|" body="|" i file icon label
  dir="$(dirname "$current")"
  for i in "${!PAGES[@]}"; do
    IFS='|' read -r file icon label <<< "${PAGES[$i]}"
    if [[ "$file" == "$current" ]]; then
      head+=" 📍 **$label** |"
    elif [[ "$file" == "$highlighted" ]]; then
      head+=" 📍 [**$label**]($(realpath --relative-to="$dir" "$file")) |"
    else
      head+=" $icon [$label]($(realpath --relative-to="$dir" "$file")) |"
    fi
    sep+=":---:|"
    body+=" <sub>${SUBS[$i]}</sub> |"
  done
  printf '%s\n%s\n%s\n\n<sub>Compteurs calculés le %s · Utiliser la skill todo pour mettre à jour</sub>\n' \
    "$head" "$sep" "$body" "$today"
}

is_docs_numbered() {
  local f
  for f in "${DOCS_NUMBERED[@]}"; do [[ "$f" == "$1" ]] && return 0; done
  return 1
}

write_nav() {
  local file="$1" nav="$2"
  awk -v nav="$nav" '
    BEGIN { has = 0 }
    { lines[NR] = $0; if ($0 ~ /<!-- nav:start -->/) has = 1 }
    END {
      for (i = 1; i <= NR; i++) {
        if (has && lines[i] ~ /<!-- nav:start -->/) {
          print lines[i]; print nav; skip = 1; continue
        }
        if (lines[i] ~ /<!-- nav:end -->/) skip = 0
        if (skip) continue
        print lines[i]
        # No markers yet: insert the menu right after the H1 title.
        if (!has && !done && lines[i] ~ /^# /) {
          print ""; print "<!-- nav:start -->"; print nav; print "<!-- nav:end -->"; done = 1
        }
      }
    }' "$file" > "$file.tmp" && mv "$file.tmp" "$file"
}

for page in "${PAGES[@]}" "${REPORTS[@]}"; do
  file="${page%%|*}"
  if [[ "$file" == "$TODO" ]]; then
    awk -f "$SCRIPTS/sort.awk" "$file" > "$file.tmp" && mv "$file.tmp" "$file"
    awk -f "$SCRIPTS/number.awk" "$file" "$file" > "$file.tmp" && mv "$file.tmp" "$file"
  elif [[ "$file" == "$DETAILS" ]]; then
    # Needs the task numbers of todo.md, numbered just before (todo.md comes first in PAGES).
    awk -f "$SCRIPTS/details.awk" "$TODO" "$file" > "$file.tmp" && mv "$file.tmp" "$file"
  elif [[ "$file" == "$CHANGELOG" ]]; then
    # Needs the theme order of todo.md.
    awk -f "$SCRIPTS/changelog.awk" "$TODO" "$file" > "$file.tmp" && mv "$file.tmp" "$file"
  elif is_docs_numbered "$file"; then
    awk -f "$SCRIPTS/number-docs.awk" "$file" > "$file.tmp" && mv "$file.tmp" "$file"
  fi
  highlighted="$file"; [[ "$page" == *"|"* ]] || highlighted="$REVIEWS"
  write_nav "$file" "$(build_nav "$file" "$highlighted")"
done
echo "-> menu mis à jour dans les $(( ${#PAGES[@]} + ${#REPORTS[@]} )) fichiers"
