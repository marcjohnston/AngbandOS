<?php
// Install through Code Snippets without the opening PHP tag.
// Wiki article footer rendering; canonical behavior is owned by WordPress Rendering.
add_shortcode('angbandos_article_navigation', function () {
    if (!is_singular('page') || !class_exists('DOMDocument')) return '';
    $current = get_queried_object_id();
    $post = get_post($current);
    if (!$post || strpos($post->post_content, 'angbandos-chapter-nav') !== false) return '';
    $ancestors = get_post_ancestors($current);
    $root = $ancestors ? end($ancestors) : $current;
    $toc = get_block_template(get_stylesheet() . '//wiki-shared-toc', 'wp_template_part');
    if (!$toc || empty($toc->content)) return '';
    $dom = new DOMDocument();
    $prior = libxml_use_internal_errors(true);
    $dom->loadHTML('<?xml encoding="UTF-8">' . $toc->content, LIBXML_NONET);
    libxml_clear_errors();
    libxml_use_internal_errors($prior);
    $xp = new DOMXPath($dom);
    $resolve = function ($href) {
        $url = wp_parse_url($href);
        if (empty($url['host']) || strcasecmp($url['host'], wp_parse_url(home_url(), PHP_URL_HOST)) !== 0) return 0;
        parse_str($url['query'] ?? '', $query);
        return !empty($query['page_id']) ? absint($query['page_id']) : url_to_postid($href);
    };
    foreach ($xp->query('//nav[contains(concat(" ", normalize-space(@class), " "), " index ")]/details[@data-wiki-section]') as $section) {
        $links = $xp->query('.//a[@href]', $section);
        if (!$links->length || $resolve($links->item(0)->getAttribute('href')) !== $root) continue;
        $ordered = [];
        foreach ($links as $link) {
            $id = $resolve($link->getAttribute('href'));
            if (!$id || isset($ordered[$id])) continue;
            if ($id !== $root && !in_array($root, get_post_ancestors($id), true)) continue;
            $label = trim($link->getAttribute('aria-label') ?: $link->textContent);
            $ordered[$id] = $label;
        }
        $ids = array_keys($ordered);
        $position = array_search($current, $ids, true);
        if ($position === false) return '';
        $render = function ($id, $direction) use ($ordered) {
            if (!$id) return '';
            $target = get_post($id);
            if (!$target || $target->post_type !== 'page') return '';
            if ($target->post_status === 'publish' && !$target->post_password) $url = get_permalink($id);
            // QA navigation shows every planned TOC neighbor; WordPress still controls preview access.
            elseif (in_array($target->post_status, ['draft', 'pending', 'future'], true) && !$target->post_password && (untrailingslashit((string) wp_parse_url(home_url(), PHP_URL_PATH)) === '/wiki-qa' || current_user_can('edit_post', $id))) $url = get_preview_post_link($id);
            else return '';
            $label = $direction === 'Previous' ? '← Previous article' : 'Next article →';
            return '<a class="aw-' . esc_attr(strtolower($direction)) . '" href="' . esc_url($url) . '"><span class="aw-nav-direction">' . esc_html($label) . '</span><span class="aw-nav-title">' . esc_html($ordered[$id]) . '</span></a>';
        };
        $neighbor = function ($step) use ($ids, $position, $root) {
            for ($i = $position + $step; isset($ids[$i]); $i += $step) {
                return $ids[$i];
            }
            return 0;
        };
        $previous = $render($neighbor(-1), 'Previous');
        $next = $render($neighbor(1), 'Next');
        if (!$previous && !$next) return '';
        return '<nav class="aw-article-navigation" aria-label="Article navigation">' . $previous . $next . '</nav>';
    }
    return '';
});

add_shortcode('angbandos_article_field', function ($atts) {
    if (!is_singular('page') || !function_exists('get_field')) return '';
    $atts = shortcode_atts(['name' => ''], $atts);
    if (!in_array($atts['name'], ['article_sources', 'article_related_articles'], true)) return '';
    $value = get_field($atts['name'], get_queried_object_id(), false);
    if (!is_string($value) || trim($value) === '') return '';
    return wp_kses_post($value);
});
