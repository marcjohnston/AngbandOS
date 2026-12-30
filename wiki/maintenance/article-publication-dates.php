<?php
// Native dates and publication status; independent of source-version badges.
add_shortcode('angbandos_article_dates', function () {
    if (!is_singular()) return '';
    $post = get_post(get_queried_object_id());
    if (!$post) return '';
    $parts = [];
    $add = function ($label, $field) use ($post, &$parts) {
        $date = get_post_datetime($post, $field, 'gmt');
        if (!$date) $date = get_post_datetime($post, $field, 'local');
        if (!$date) return;
        $parts[] = esc_html($label) . ' <time datetime="' . esc_attr($date->format(DATE_ATOM)) . '">' . esc_html($date->format('F j, Y')) . '</time>';
    };
    if (get_post_status($post) === 'publish') $add('Published', 'date');
    $add('Updated', 'modified');
    if (!$parts) return '';
    return '<span class="aw-article-updated"><span class="aw-date-pair">' . implode(' - ', $parts) . '</span></span>';
});
