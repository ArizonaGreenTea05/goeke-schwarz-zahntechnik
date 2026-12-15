// Development only (dotnet run --project src/Website): the published site has no app running, so it is not part of it.
// There is one page and the app switches its texts in place. This sets <html lang> before the app starts: the visitor's
// earlier choice, else German for German browsers and English for all others.
(() => {
  // Prefixed: all GitHub Pages sites of an account share one origin. The same key as js/language.js.
  const key = 'goeke-schwarz.language';
  const root = document.documentElement;

  // Storage can be blocked: the page then works, but forgets the choice.
  let saved = null;
  try { saved = localStorage.getItem(key); } catch { }

  root.lang = saved === 'de' || saved === 'en' ? saved
    : /^de\b/i.test(navigator.language) ? 'de' : 'en';

  // Called by the app when the visitor switches.
  window.chooseLanguage = language => {
    root.lang = language;
    try { localStorage.setItem(key, language); } catch { }
  };
})();
