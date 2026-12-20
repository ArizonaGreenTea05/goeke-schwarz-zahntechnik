// Every language has its own page (German at the root, English in en/). This script
// 1. remembers which language the visitor chose with the language links, and
// 2. sends a visitor who arrives at the German home page from outside the site to the English page when that is the language they want: the
//    language they chose earlier, else English unless the browser is set to German.
// Only the home page does that. The English address always shows English, so a link to it (from a search result) is
// not overruled. Search engines are not sent anywhere: each language must be found at its own address.
(() => {
  // Prefixed: all GitHub Pages sites of an account share one origin.
  const key = 'goeke-schwarz.language';
  const root = document.documentElement;

  // Storage can be blocked: the page then works, but forgets the choice.
  let saved = null;
  try { saved = localStorage.getItem(key); } catch { }

  document.addEventListener('click', event => {
    const link = event.target instanceof Element ? event.target.closest('a[data-language]') : null;
    if (!link) return;
    try { localStorage.setItem(key, link.dataset.language); } catch { }
  });

  // The build marks the home page with data-page-<code>="<address of that language's page>".
  if (!root.hasAttribute('data-language-home')) return;
  if (navigator.webdriver || /bot|crawl|spider|slurp|lighthouse|pagespeed|headless|preview|facebookexternalhit/i.test(navigator.userAgent)) return;

  // A visitor who follows a link from another page of this site (the menu or the logo on the Impressum) stays in the
  // language they were reading: only arrivals from outside are sent on.
  try {
    const from = new URL(document.referrer);
    if (from.origin === location.origin && from.pathname.startsWith(new URL('./', location.href).pathname)) return;
  } catch { }

  const wanted = saved === 'de' || saved === 'en' ? saved : /^de\b/i.test(navigator.language) ? 'de' : 'en';
  const page = root.getAttribute('data-page-' + wanted);
  if (wanted !== root.lang && page) location.replace(page + location.hash);
})();
