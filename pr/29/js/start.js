// Starts the app, and downloads a runtime file again when it fails.
// Blazor gives up the whole app when one of its ~35 files fails a single time, and GitHub Pages now and then
// answers one file with 503. The visitor then sees "An error has occurred" until they reload the page.
(() => {
  // Pauses before the first, second and third retry (ms): a file gets four tries in about 6 seconds at most.
  const pauses = [500, 1500, 4000];

  // The files of the runtime. All have a hash in their name, so the browser may keep them (see below).
  const files = new Set(['assembly', 'pdb', 'dotnetwasm']);

  const wait = ms => new Promise(resolve => setTimeout(resolve, ms));

  async function download(address, integrity) {
    for (let attempt = 0; ; attempt++) {
      let failure;
      try {
        const url = new URL(address, document.baseURI);
        // A retry uses another address and skips the browser's cache, in case either kept the error.
        if (attempt > 0) url.searchParams.set('retry', attempt);
        // The hash is checked here as it would be without this script: a damaged file is a failure too.
        const response = await fetch(url, { cache: attempt > 0 ? 'reload' : 'force-cache', integrity });
        if (response.ok) return response;
        failure = response;
      } catch (error) {
        failure = error;
      }

      if (attempt === pauses.length) {
        // Hand the failure to Blazor, which reports it as it always did.
        if (failure instanceof Response) return failure;
        throw failure;
      }
      await wait(pauses[attempt]);
    }
  }

  // Returning nothing lets Blazor download everything else (its scripts) itself.
  Blazor.start({
    loadBootResource: (type, name, address, integrity) => files.has(type) ? download(address, integrity) : undefined,
  });
})();
