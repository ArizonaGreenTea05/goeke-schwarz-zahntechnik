#!/bin/bash
# Measures a built site with Lighthouse (mobile: slow 4G, 4x slower CPU) and fails when a budget is missed.
# Usage: tools/lighthouse/check.sh <site folder> [report folder]
# The site must have been built with --index and --site-url http://localhost:8080/ (the SEO checks fail on noindex).
# Needs Chrome (CHROME_PATH if it is not found), Node.js and jq. Budgets (Core Web Vitals "good"):
#   LCP < 2.5 s, CLS < 0.1, TBT < 200 ms, and a score of at least 90 for performance, accessibility, best practices and SEO.
set -euo pipefail

site=${1:?site folder}
reports=${2:-lighthouse-reports}
port=8080
mkdir -p "$reports"

# Own process group, so that stopping it also stops the node process npx starts.
setsid npx --yes http-server "$site" -p $port -g -s -c-1 >/dev/null 2>&1 &
server=$!
trap 'kill -- -$server 2>/dev/null || true' EXIT
for _ in $(seq 1 30); do curl -sf "http://localhost:$port/" >/dev/null && break; sleep 1; done

failed=0
for page in "" en/; do
  name=${page%/}; name=${name:-de}
  npx --yes lighthouse@12 "http://localhost:$port/$page" --quiet \
    --chrome-flags="--headless=new --no-sandbox" \
    --only-categories=performance,accessibility,best-practices,seo \
    --output=json --output=html --output-path="$reports/$name" >/dev/null

  report="$reports/$name.report.json"
  jq -r --arg page "/${page}" '
    def ms: (.numericValue | round);
    .audits as $a | .categories as $c |
    [ ["LCP",  ($a["largest-contentful-paint"]  | ms), 2500],
      ["TBT",  ($a["total-blocking-time"]       | ms),  200],
      ["CLS*1000", ($a["cumulative-layout-shift"].numericValue * 1000 | round), 100] ] as $limits |
    "\($page)  performance \($c.performance.score*100)  accessibility \($c.accessibility.score*100)  best-practices \($c["best-practices"].score*100)  seo \($c.seo.score*100)",
    ($limits[] | "  \(.[0]) \(.[1]) (limit \(.[2]))")' "$report"

  if ! jq -e '
      .audits as $a | .categories as $c |
      $a["largest-contentful-paint"].numericValue < 2500 and
      $a["total-blocking-time"].numericValue < 200 and
      $a["cumulative-layout-shift"].numericValue < 0.1 and
      ([$c.performance.score, $c.accessibility.score, $c["best-practices"].score, $c.seo.score] | all(. >= 0.9))' "$report" >/dev/null; then
    echo "::error::The page /$page misses a Lighthouse budget (see above and the report)."
    failed=1
  fi
done
exit $failed
