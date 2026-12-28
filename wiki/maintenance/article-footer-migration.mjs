// Safe, pure candidate preparation. No network writes or publication changes.
// Call only after checking the QA ledger and current page revision.
export function prepareArticleFooterMigration(content, fields = {}) {
  // Return a candidate only. The caller must compare to the current Page
  // revision, stage and verify fields, then save body and re-read it.
  const proposed = {};
  let body = content;
  const assign = (name, value) => {
    if (fields[name] && fields[name] !== value) throw Error(`Conflicting populated field: ${name}`);
    proposed[name] = value;
  };
  const sources = content.match(/<!-- wp:heading[^>]*-->\s*<h2[^>]*>Sources<\/h2>\s*<!-- \/wp:heading -->\s*<!-- wp:html -->\s*<div class="angbandos-technical-sources"[^>]*>([\s\S]*?)<\/div>\s*<!-- \/wp:html -->\s*<!-- wp:heading[^>]*-->\s*<h2[^>]*>Related Articles<\/h2>\s*<!-- \/wp:heading -->\s*<!-- wp:paragraph -->\s*(<p>[\s\S]*?<\/p>)\s*<!-- \/wp:paragraph -->\s*$/);
  if (sources) {
    const value = sources[1].trim().replace(/ style="[^"]*"/g, "");
    if (!/<p class="angbandos-source-evidence"><a href="https:\/\/github\.com\/marcjohnston\/AngbandOS\/commit\/[0-9a-f]{40}">Source evidence: AngbandOS commit [0-9a-f]+\.<\/a><\/p>$/.test(value)) throw Error("Missing or unrecognized final source evidence");
    if (!/^(?:<p(?: class="angbandos-source-evidence")?><a href="[^"]+">[^<]+<\/a><\/p>\s*)+$/.test(value)) throw Error("Sources contain unrecognized content");
    if (!/^<p><a href="[^"]+">[^<]+<\/a>(?: · <a href="[^"]+">[^<]+<\/a>)*<\/p>$/.test(sources[2])) throw Error("Related links contain unrecognized content");
    assign("article_sources", value);
    assign("article_related_articles", sources[2]);
    body = content.slice(0, sources.index).trimEnd();
  } else {
    const related = content.match(/<!-- wp:heading[^>]*-->\s*<h2[^>]*>Related Articles<\/h2>\s*<!-- \/wp:heading -->\s*<!-- wp:list -->\s*<ul[^>]*>([\s\S]*?)<\/ul>\s*<!-- \/wp:list -->\s*$/);
    if (related) {
      const links = [...related[1].matchAll(/<li>(<a href="[^"]+">[^<]+<\/a>)<\/li>/g)].map(x => x[1]);
      const remainder = related[1].replace(/<li><a href="[^"]+">[^<]+<\/a><\/li>/g, "").replace(/<!-- \/?wp:list-item -->/g, "").trim();
      if (!links.length || remainder) throw Error("Related list has unrecognized content");
      assign("article_related_articles", `<p>${links.join(" · ")}</p>`);
      body = content.slice(0, related.index).trimEnd();
    }
  }
  const nav = body.match(/<!-- wp:paragraph {"className":"angbandos-chapter-nav"} -->\s*<p class="angbandos-chapter-nav">([\s\S]*?)<\/p>\s*<!-- \/wp:paragraph -->/);
  if (nav) {
    if (!/^<a href="[^"]+">[^<]+<\/a>(?: · <a href="[^"]+">[^<]+<\/a>)*$/.test(nav[1])) throw Error("Legacy navigation contains unrecognized content");
    const extra = [...nav[1].matchAll(/<a href="[^"]+">[^<]+<\/a>/g)].map(x => x[0]).filter(x => !/>Previous:|>Next:/.test(x));
    body = body.replace(nav[0], extra.length ? `<!-- wp:paragraph -->\n<p>${extra.join(" · ")}</p>\n<!-- /wp:paragraph -->` : "");
  }
  if (/<h2[^>]*>(Sources|Related Articles|References)<\/h2>|"className":"angbandos-chapter-nav"|<p class="angbandos-chapter-nav">/.test(body)) throw Error("Unmigrated footer requires editorial review");
  return { content: body, acf: proposed, changed: body !== content || Object.keys(proposed).length > 0 };
}
