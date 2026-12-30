<?php
// Install through Code Snippets without the opening PHP tag.
// Public placeholders for planned, unpublished Wiki pages; never render draft content.
add_action('parse_request', function ($wp) {
    if (is_admin() || !in_array($_SERVER['REQUEST_METHOD'] ?? '', ['GET', 'HEAD'], true)) return;
    if (($wp->query_vars['preview'] ?? '') !== 'true' && ($wp->query_vars['preview'] ?? '') !== true) return;
    $id = absint($wp->query_vars['page_id'] ?? 0);
    if (!$id || current_user_can('edit_post', $id)) return;
    $page = get_post($id);
    if (!$page || $page->post_type !== 'page' || $page->post_password ||
        !in_array($page->post_status, ['draft', 'pending', 'future'], true)) return;

    $theme = get_stylesheet();
    $toc = get_block_template($theme . '//wiki-shared-toc', 'wp_template_part');
    $template = get_block_template($theme . '//article', 'wp_template');
    if (!$toc || !$template || !class_exists('DOMDocument')) return;

    // Restrict placeholders to links already publicly listed in the shared TOC.
    $dom = new DOMDocument();
    $previous = libxml_use_internal_errors(true);
    $dom->loadHTML('<?xml encoding="UTF-8">' . $toc->content, LIBXML_NONET);
    libxml_clear_errors();
    libxml_use_internal_errors($previous);
    $xp = new DOMXPath($dom);
    $section_url = '';
    $home = wp_parse_url(home_url('/'));
    foreach ($xp->query('//nav[contains(concat(" ", normalize-space(@class), " "), " index ")]/details[@data-wiki-section]') as $section) {
        $links = $xp->query('.//a[@href]', $section);
        foreach ($links as $link) {
            $url = wp_parse_url($link->getAttribute('href'));
            if (!$url || strcasecmp($url['host'] ?? '', $home['host'] ?? '') !== 0 ||
                untrailingslashit($url['path'] ?? '') !== untrailingslashit($home['path'] ?? '')) continue;
            parse_str($url['query'] ?? '', $query);
            if (absint($query['page_id'] ?? 0) !== $id || ($query['preview'] ?? '') !== 'true') continue;
            $root = url_to_postid($links->item(0)->getAttribute('href'));
            $root_page = get_post($root);
            $section_url = $root && $root_page && $root_page->post_status === 'publish' && !$root_page->post_password
                ? get_permalink($root) : home_url('/');
            break 2;
        }
    }
    if (!$section_url) return;

    // Reuse the existing article shell, but remove ALL article-specific blocks before rendering.
    $start = '<section class="piece f3 aw-heavy aw-article">' . "
<!-- /wp:html -->";
    $end = '<!-- wp:html -->' . "
</section>";
    $a = strpos($template->content, $start);
    $b = $a === false ? false : strpos($template->content, $end, $a + strlen($start));
    if ($a === false || $b === false) return;
    $placeholder = "
<!-- wp:html -->
" .
        '<h1 class="wp-block-post-title">Article Under Development</h1>' .
        '<p>This article is currently being prepared for publication. Please check back soon.</p>' .
        '<p><a href="' . esc_url($section_url) . '">Return to the table of contents</a>.</p>' .
        "
<!-- /wp:html -->
";
    $content = substr($template->content, 0, $a + strlen($start)) . $placeholder . substr($template->content, $b);

    // Resolve as a 404, not as a draft, so no draft post enters the main query or template context.
    $wp->query_vars = ['error' => '404'];
    add_filter('redirect_canonical', '__return_false');
    add_filter('document_title_parts', function ($parts) {
        $parts['title'] = 'Article Under Development';
        return $parts;
    });
    add_filter('wp_robots', 'wp_robots_no_robots');
    add_action('template_redirect', function () {
        status_header(404);
        nocache_headers();
    }, 0);
    add_filter('template_include', function ($path) use ($content, $template) {
        global $_wp_current_template_content, $_wp_current_template_id;
        $_wp_current_template_content = $content;
        $_wp_current_template_id = $template->id;
        return ABSPATH . WPINC . '/template-canvas.php';
    }, PHP_INT_MAX);
}, 1);
