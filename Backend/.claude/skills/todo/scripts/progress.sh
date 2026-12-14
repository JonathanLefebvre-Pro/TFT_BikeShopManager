#!/usr/bin/env bash
# Computes the backlog counters from the files themselves (never maintained by hand)
# and keeps the navigation menu identical in every backlog file.
#   progress.sh          -> print the summary
#   progress.sh --write  -> also number sections and items (see number.awk, changelog excluded)
#                           and (re)write the menu between <!-- nav:start --> and <!-- nav:end -->
#                           in every backlog file (inserted under the H1 title if the markers are missing)
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/../../../.." && pwd)"
TODO="$ROOT/todo.md"
DECISIONS="$ROOT/docs/decisions.md"
CHECKLIST="$ROOT/docs/tests/scalar-checklist.md"
SHOP="$ROOT/docs/shop-schema-review.md"
CHANGELOG="$ROOT/docs/changelog.md"

# Menu order: file | icon | label
PAGES=(
  "$TODO|📋|To-do"
  "$DECISIONS|⚖️|Décisions"
  "$CHECKLIST|🧪|Tests Scalar"
  "$SHOP|🛒|Revue Shop"
  "$CHANGELOG|📜|Changelog"
)

# --- Counters -------------------------------------------------------------

# Open top-level tasks of todo.md, per priority section (## 🔴 / ## 🟠 / ## 🟢 / ## ⚪), stopping at the details section.
count_section() {
  awk -v icon="$1" '
    /^<a id="details">/ { exit }
    /^## / { inside = index($0, icon) > 0; next }
    inside && /^- / { n++ }
    END { print n + 0 }' "$TODO"
}

red=$(count_section "🔴")
orange=$(count_section "🟠")
green=$(count_section "🟢")
idea=$(count_section "⚪")
# Rows of the "En attente" table of decisions.md
pending=$(awk '/^## /{ inside = index($0, "En attente") > 0; next } inside && /^\| (`[0-9.]+` )?\*\*/ { n++ } END { print n + 0 }' "$DECISIONS")
scalar_open=$(grep -cE '^\s*- \[ \]' "$CHECKLIST" || true)
scalar_total=$(grep -cE '^\s*- \[[ x]\]' "$CHECKLIST" || true)
shop_open=$(grep -c '^- \[ \]' "$SHOP" || true)
done_count=$(grep -c '^- \[x\]' "$CHANGELOG" || true)
today=$(date +%F)

SUBS=(
  "🔴 $red · 🟠 $orange · 🟢 $green · ⚪ $idea"
  "$pending en attente"
  "$((scalar_total - scalar_open)) / $scalar_total cas vérifiés"
  "$shop_open points ouverts"
  "$done_count faits"
)

echo "todo.md         : 🔴 $red  🟠 $orange  🟢 $green  ⚪ $idea  (ouvertes : $((red + orange + green + idea)))"
echo "décisions       : $pending en attente"
echo "checklist Scalar: $((scalar_total - scalar_open)) / $scalar_total cas vérifiés"
echo "revue Shop      : $shop_open points ouverts"
echo "changelog       : $done_count entrées"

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
  printf '%s\n%s\n%s\n\n<sub>Compteurs calculés le %s par `.claude/skills/todo/scripts/progress.sh`</sub>\n' \
    "$head" "$sep" "$body" "$today"
}

for page in "${PAGES[@]}"; do
  file="${page%%|*}"
  # Number sections and items (not the changelog: new entries go on top and would shift every number).
  if [[ "$file" != "$CHANGELOG" ]]; then
    # todo.md tasks are plain bullets, without checkbox: a finished task leaves the file for the changelog.
    plain=0; [[ "$file" == "$TODO" ]] && plain=1
    awk -v plain="$plain" -f "$(dirname "${BASH_SOURCE[0]}")/number.awk" "$file" "$file" > "$file.tmp" && mv "$file.tmp" "$file"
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
