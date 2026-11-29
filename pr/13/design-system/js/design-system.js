// Behaviour for the three interactive components. No dependencies.
// Load with <script src="js/design-system.js" defer></script>; it sets itself up from the markup.
(() => {
  // Signet disc: draws the tooth mark from top to bottom, like a scan.
  // Markup: <svg data-signet-scan viewBox="0 0 484 604"><use href="#signet"/></svg>
  // Needs the #signet symbol (assets/signet-symbol.svg) inline in the page.
  function signetScan(svg) {
    const edges = document.querySelector('#signet path').getAttribute('d')
      .split('M').filter(Boolean).map(s => s.split(/[L ]/).map(Number));
    const add = (type, attributes, delay) => {
      const el = document.createElementNS('http://www.w3.org/2000/svg', type);
      for (const [name, value] of Object.entries(attributes)) el.setAttribute(name, value);
      el.style.animationDelay = delay + 's';
      svg.append(el);
    };
    svg.replaceChildren();
    const points = new Map();
    for (const [x1, y1, x2, y2] of edges) {
      add('line', { x1, y1, x2, y2, pathLength: 1 }, (y1 + y2) / 2 / 604 * 1.6);
      points.set(x1 + ' ' + y1, [x1, y1]);
      points.set(x2 + ' ' + y2, [x2, y2]);
    }
    for (const [cx, cy] of points.values()) add('circle', { cx, cy, r: 3.6 }, cy / 604 * 1.6 + .45);
  }

  // Main menu on small screens.
  // Markup: <nav class="menueleiste"><button class="menue" aria-expanded="false">…</button><ul>…</ul></nav>
  function menu(nav) {
    const button = nav.querySelector('.menue');
    const set = open => {
      nav.classList.toggle('offen', open);
      button.setAttribute('aria-expanded', open);
    };
    button.addEventListener('click', () => set(!nav.classList.contains('offen')));
    nav.querySelectorAll('a').forEach(a => a.addEventListener('click', () => set(false)));
    addEventListener('keydown', event => {
      if (event.key !== 'Escape' || !nav.classList.contains('offen')) return;
      set(false);
      button.focus(); // added by the design system: return focus to the control that opened the menu
    });
  }

  // Dialogs. Markup: <button data-dialog="id">…</button> and <dialog class="dialog" id="id">…</dialog>
  function dialogTrigger(button) {
    button.addEventListener('click', () => document.getElementById(button.dataset.dialog).showModal());
  }

  function init() {
    document.querySelectorAll('[data-signet-scan]').forEach(signetScan);
    document.querySelectorAll('.menueleiste').forEach(menu);
    document.querySelectorAll('[data-dialog]').forEach(dialogTrigger);
  }

  init();

  // init: for markup rendered after this script ran. Call it once per render; it does not skip
  // elements that are already set up. signetScan: e.g. to replay the animation.
  window.GoekeSchwarz = { init, signetScan };
})();
