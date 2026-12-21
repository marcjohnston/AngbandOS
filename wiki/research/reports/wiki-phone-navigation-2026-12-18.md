# Wiki QA phone navigation

Implemented December 18, 2026 (Eastern time). This records the QA implementation; it does not promote the change to production.

## Ownership and behavior

- The shared WordPress header part `twentytwentyfive//wiki-shared-header` owns the progressive enhancement. No sidebar, theme template, theme/plugin setting, or artwork file was changed.
- At viewports up to 700 CSS px, the Menu disclosure contains the five existing artwork links and the original framed Wiki search. The links retain their targets and artwork. The layout uses two columns and centers the fifth link; the framed search spans both.
- The original search form is moved, not copied. The script remembers its sidebar position and returns it there above the breakpoint. Escape closes the disclosure and returns keyboard focus to Menu. If JavaScript is unavailable the desktop markup remains available at its original locations.
- The site is responsive by viewport rather than device detection. A phone held at a viewport wider than 700 px follows the existing wider layout. The existing 780 px masthead layout rule is independent and unchanged.

## Reproduction / rollback

Start from the current shared header and verify that each replacement is unique in the header's HTML block. Insert the following before its closing style tag. Leave the five existing anchors between the new opener and closer. Rollback removes the CSS and enhancement script, restoring the original opener `<div class="piece f1 banner"><nav>` and closer `</nav></div>`. The final verified QA content hash is `d00c6fc6abe7a7bd260a9c69bd586d09c96a97e4`. Never roll back by replacing unrelated edits.

CSS:

```css
#aw .banner .aw-phone-menu-toggle,#aw .banner .aw-phone-search-slot:empty{display:none}
@media(max-width:700px){
#aw .banner.aw-phone-menu-ready{aspect-ratio:auto;background-size:100% auto;background-position:top center}
#aw .banner.aw-phone-menu-ready .aw-phone-menu-toggle{display:flex;align-items:center;gap:.5rem;min-height:44px;margin:0 0 0 2%;border-radius:.25rem;position:relative}
#aw .banner.aw-phone-menu-ready>nav{position:static;inset:auto;display:grid;grid-template-columns:repeat(2,minmax(0,1fr));align-items:center;gap:5px;padding:.5rem .4rem;max-width:32rem;margin-inline:auto}
#aw .banner.aw-phone-menu-ready>nav>a.header-button{width:100%;min-width:0;max-width:none;background-size:contain!important}
#aw .banner.aw-phone-menu-ready>nav>a.header-button:nth-child(5){grid-column:1/-1;max-width:184px;justify-self:center}
#aw .banner.aw-phone-menu-ready>nav[hidden]{display:none}
#aw .banner.aw-phone-menu-ready .aw-phone-search-slot:not(:empty){grid-column:1/-1}
#aw .banner.aw-phone-menu-ready .aw-phone-search-slot .aw-search form{width:100%;max-width:none;margin:0}
#aw .banner.aw-phone-menu-ready .aw-phone-search-slot .aw-search :is(input,button){min-height:44px}
}
```

Opener:

```html
<div class="piece f1 banner"><button type="button" class="aw-phone-menu-toggle" aria-expanded="false" aria-controls="aw-wiki-primary-nav"><span aria-hidden="true">☰</span> Menu</button><nav id="aw-wiki-primary-nav" aria-label="Wiki navigation">
```

Closer and enhancement:

```html
<div class="aw-phone-search-slot"></div></nav></div><script>
(function () {
  function initializeWikiPhoneMenu() {
    const banner = document.querySelector('#aw .banner');
    const button = banner && banner.querySelector('.aw-phone-menu-toggle');
    const nav = banner && banner.querySelector('#aw-wiki-primary-nav');
    const slot = nav && nav.querySelector('.aw-phone-search-slot');
    if (!button || !nav || !slot || !window.matchMedia) return;
    const phone = window.matchMedia('(max-width: 700px)');
    if (!phone.addEventListener) return;
    const search = document.querySelector('#aw aside .piece.f3.aw-search');
    const home = search && document.createComment('Wiki sidebar search restore point');
    if (home) search.before(home);
    function setOpen(open) {
      button.setAttribute('aria-expanded', String(open));
      nav.hidden = !open;
    }
    function sync() {
      const active = document.activeElement;
      const inSearch = search && search.contains(active);
      if (phone.matches) {
        if (search && search.parentNode !== slot) slot.append(search);
        setOpen(inSearch || nav.contains(active));
        if (inSearch) active.focus({preventScroll:true});
      } else {
        if (home && home.parentNode && search.parentNode === slot) home.after(search);
        nav.hidden = false;
        button.setAttribute('aria-expanded', 'false');
        if (inSearch) active.focus({preventScroll:true});
        if (active === button) nav.querySelector('a[href]').focus({preventScroll:true});
      }
    }
    button.addEventListener('click', function () {
      if (phone.matches) setOpen(nav.hidden);
    });
    banner.addEventListener('keydown', function (event) {
      if (event.key !== 'Escape' || !phone.matches || nav.hidden) return;
      event.preventDefault();
      setOpen(false);
      button.focus();
    });
    banner.classList.add('aw-phone-menu-ready');
    phone.addEventListener('change', sync);
    sync();
  }
  if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', initializeWikiPhoneMenu, {once:true});
  else initializeWikiPhoneMenu();
})();
</script>
```
