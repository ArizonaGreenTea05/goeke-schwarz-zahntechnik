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

# Shared CI machines are noisy: a measurement that misses a budget is repeated, up to three times in all. A page that
# is really too slow misses every time.
failed=0
for page in "" en/; do
  name=${page%/}; name=${name:-de}
  passed=0
  for attempt in 1 2 3; do
    npx --yes lighthouse@12 "http://localhost:$port/$page" --quiet \
      --chrome-flags="--headless=new --no-sandbox" \
      --only-categories=performance,accessibility,best-practices,seo \
      --output=json --output=html --output-path="$reports/$name" >/dev/null

    report="$reports/$name.report.json"
    echo "/$page (attempt $attempt)"
    jq -r '
      .audits as $a | .categories as $c |
      "  performance \($c.performance.score*100)  accessibility \($c.accessibility.score*100)  best-practices \($c["best-practices"].score*100)  seo \($c.seo.score*100)",
      "  LCP \($a["largest-contentful-paint"].numericValue | round) ms (limit 2500)  TBT \($a["total-blocking-time"].numericValue | round) ms (limit 200)  CLS \($a["cumulative-layout-shift"].numericValue) (limit 0.1)"' "$report"

    if jq -e '
        .audits as $a | .categories as $c |
        $a["largest-contentful-paint"].numericValue < 2500 and
        $a["total-blocking-time"].numericValue < 200 and
        $a["cumulative-layout-shift"].numericValue < 0.1 and
        ([$c.performance.score, $c.accessibility.score, $c["best-practices"].score, $c.seo.score] | all(. >= 0.9))' "$report" >/dev/null; then
      passed=1
      break
    fi
  done

  if [ $passed = 0 ]; then
    echo "::error::The page /$page misses a Lighthouse budget in all three attempts (see above and the report)."
    failed=1
  fi
done
exit $failed
