<?php
// Restrict the Wiki search to public pages and posts; exclude plugin products, forum records, attachments and other internal types.
add_action('pre_get_posts', function ($query) {
    if (is_admin() || !$query->is_main_query() || !$query->is_search()) return;
    $query->set('post_type', ['page', 'post']);
    $query->set('post_status', 'publish');
    $query->set('has_password', false);
});

// Search presentation only.  Native ranking and pagination remain unchanged.
add_filter('render_block_core/post-title', function ($html, $parsed, $block) {
    if (!is_search() || !in_array('aw-search-title', explode(' ', $parsed['attrs']['className'] ?? ''), true)) return $html;
    $id = (int) ($block->context['postId'] ?? 0);
    $labels = [];
    if (get_post_type($id) === 'page') {
        $ancestors = get_post_ancestors($id);
        $root = $ancestors ? get_post(end($ancestors)) : null;
        if ($root && $root->post_status === 'publish') $labels[] = get_the_title($root);
    } elseif (get_post_type($id) === 'post') {
        foreach (get_the_category($id) as $term) $labels[] = $term->name;
    }
    return ($labels ? '<p class="aw-search-section">' . esc_html(implode(' · ', $labels)) . '</p>' : '') . $html;
}, 10, 3);

add_filter('render_block_core/post-excerpt', function ($html, $parsed, $block) {
    if (!is_search() || !in_array('aw-search-excerpt', explode(' ', $parsed['attrs']['className'] ?? ''), true)) return $html;
    $id = (int) ($block->context['postId'] ?? 0);
    if (!$id) return $html;
    $date = '<time datetime="' . esc_attr(get_the_modified_date('Y-m-d', $id)) . '"><span class="aw-date-wide">' . esc_html(get_the_modified_date('F j, Y', $id)) . '</span><span class="aw-date-narrow">' . esc_html(get_the_modified_date('m/d/Y', $id)) . '</span></time>';
    $views = function_exists('pvc_get_post_views') ? pvc_get_post_views($id) : null;
    $views_text = is_numeric($views) ? ' · ' . esc_html(number_format_i18n((int) $views)) . ((int) $views === 1 ? ' view' : ' views') : '';
    return $html . '<p class="aw-search-meta">Updated ' . $date . $views_text . '</p>';
}, 10, 3);

add_shortcode('angbandos_search_summary', function () {
    if (!is_search()) return '';
    global $wp_query;
    $total = (int) $wp_query->found_posts;
    $size = (int) $wp_query->get('posts_per_page');
    $page = max(1, (int) $wp_query->get('paged'));
    $start = $total ? ($size > 0 ? ($page - 1) * $size + 1 : 1) : 0;
    $end = $total ? min($total, $start + $wp_query->post_count - 1) : 0;
    $count = $total ? 'Showing ' . number_format_i18n($start) . '–' . number_format_i18n($end) . ' of ' . number_format_i18n($total) . ($total === 1 ? ' result' : ' results') : 'No results';
    return '<p class="aw-search-term">' . esc_html($count) . ' for <strong>“' . esc_html(get_search_query(false)) . '”</strong></p>';
});

add_shortcode('angbandos_search_empty_art', function ($atts) {
    if (!is_search()) return '';
    $atts = shortcode_atts(['animated' => 0, 'still' => 0], $atts);
    $animated = wp_get_attachment_url(absint($atts['animated']));
    $still = wp_get_attachment_url(absint($atts['still']));
    if (!$still) return '';
    $image = '<img src="' . esc_url($still) . '" width="1254" height="1254" alt="" decoding="async">';
    if (!$animated) return '<div class="aw-search-empty-art">' . $image . '</div>';
    return '<div class="aw-crossroads-results"><input id="aw-crossroads-still-results" type="checkbox" class="aw-crossroads-choice"><label for="aw-crossroads-still-results">Show still illustration</label><picture class="aw-search-empty-art"><source media="(prefers-reduced-motion: no-preference)" type="image/webp" srcset="' . esc_url($animated) . '">' . $image . '</picture><img class="aw-crossroads-still" src="' . esc_url($still) . '" width="1254" height="1254" alt="" decoding="async"></div>';
});

// Search is a template, not a singular article.  Use the template record's own dates.
add_shortcode('angbandos_search_footer', function () {
    if (!is_search()) return '';
    $template = get_block_template(get_stylesheet() . '//search', 'wp_template');
    $record = !empty($template->wp_id) ? get_post($template->wp_id) : null;
    $dates = [];
    if ($record && $record->post_type === 'wp_template' && $record->post_status === 'publish') {
        $format = static function ($date) {
            return '<time datetime="' . esc_attr($date->format('Y-m-d')) . '"><span class="aw-date-wide">' . esc_html($date->format('F j, Y')) . '</span><span class="aw-date-narrow">' . esc_html($date->format('m/d/Y')) . '</span></time>';
        };
        $published = get_post_datetime($record, 'date');
        $updated = get_post_datetime($record, 'modified');
        if ($published) $dates[] = 'Published ' . $format($published);
        if ($updated) $dates[] = 'Updated ' . $format($updated);
    }
    return '<footer class="aw-article-meta aw-search-footer"><span>Views: not recorded</span>' . ($dates ? '<span class="aw-article-updated">' . implode(' - ', $dates) . '</span>' : '') . '</footer>';
});
