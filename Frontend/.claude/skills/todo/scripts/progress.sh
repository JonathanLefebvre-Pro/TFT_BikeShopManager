#!/usr/bin/env bash
# Computes the backlog counters from the files themselves (never maintained by hand)
# and keeps the navigation menu identical in every backlog file.
#   progress.sh          -> print the summary
#   progress.sh --write  -> also sort (see sort.awk) and number (see number.awk) the tasks of todo.md,
#                           then number and order the blocks of docs/todo-details.md (see details.awk)
#                           and (re)write the menu between <!-- nav:start --> and <!-- nav:end -->
#                           in every backlog file (inserted under the H1 title if the markers are missing)
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/../../../.." && pwd)"
TODO="$ROOT/todo.md"
CHANGELOG="$ROOT/docs/changelog.md"
ANGULAR_REVIEW="$ROOT/docs/angular-review-2026-12-11.md"
UI_REVIEW="$ROOT/docs/ui-review-2026-12-14.md"
DETAILS="$ROOT/docs/todo-details.md"

# Menu order: file | icon | label
PAGES=(
  "$TODO|📋|To-do"
  "$DETAILS|📎|Détails"
  "$CHANGELOG|📜|Changelog"
  "$ANGULAR_REVIEW|🅰️|Revue Angular"
  "$UI_REVIEW|🎨|Revue UI"
)

# Only these files are numbered. The changelog is not (new entries go on top and would shift
# every number), nor the reviews (dated snapshots with their own numbering).
NUMBERED=("$TODO")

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
today=$(date +%F)

SUBS=(
  "🔴 $red · 🟠 $orange · 🟢 $green · ⚪ $idea"
  "$details_count tâches détaillées"
  "$done_count faits"
  "code, patterns, tests · 11/12"
  "interface, états, accessibilité · 14/12"
)

echo "todo.md   : 🔴 $red  🟠 $orange  🟢 $green  ⚪ $idea  (ouvertes : $((red + orange + green + idea)))"
echo "changelog : $done_count entrées"

[[ "${1:-}" == "--write" ]] || exit 0

# --- Navigation menu ------------------------------------------------------

# Menu for one file: links are relative to that file, the current page is highlighted, not linked.
build_nav() {
  local current="$1" dir head="|" sep="|" body="|" i file icon label
  dir="$(dirname "$current")"
  for i in "${!PAGES[@]}"; do
    IFS='|' read -r file icon label <<< "${PAGES[$i]}"
    if [[ "$file" == "$current" ]]; then
      head+=" 📍 **$label** |"
    else
      head+=" $icon [$label]($(realpath --relative-to="$dir" "$file")) |"
    fi
    sep+=":---:|"
    body+=" <sub>${SUBS[$i]}</sub> |"
  done
  printf '%s\n%s\n%s\n\n<sub>Compteurs calculés le %s · Utiliser la skill todo pour mettre à jour</sub>\n' \
    "$head" "$sep" "$body" "$today"
}

is_numbered() {
  local f
  for f in "${NUMBERED[@]}"; do [[ "$f" == "$1" ]] && return 0; done
  return 1
}

for page in "${PAGES[@]}"; do
  file="${page%%|*}"
  if is_numbered "$file"; then
    awk -f "$(dirname "${BASH_SOURCE[0]}")/sort.awk" "$file" > "$file.tmp" && mv "$file.tmp" "$file"
    awk -f "$(dirname "${BASH_SOURCE[0]}")/number.awk" "$file" "$file" > "$file.tmp" && mv "$file.tmp" "$file"
  fi
  if [[ "$file" == "$DETAILS" ]]; then
    awk -f "$(dirname "${BASH_SOURCE[0]}")/details.awk" "$TODO" "$file" > "$file.tmp" && mv "$file.tmp" "$file"
  fi
  nav="$(build_nav "$file")"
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
done
echo "-> menu mis à jour dans les ${#PAGES[@]} fichiers"
