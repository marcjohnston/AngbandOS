<?php
/**
 * WordPress Code Snippets helper for the Wiki Article Heading.
 * The template opts in with aw-featured-caption-enabled on the featured
 * image block and owns the presentation of aw-featured-caption.
 * Caption text is read from the attachment's native caption field.
 * QA pilot: Activations. No article IDs or environment URLs are required.
 */
add_filter('render_block_core/post-featured-image', function ($html, $block, $instance) {
    $classes = preg_split('/\s+/', $block['attrs']['className'] ?? '', -1, PREG_SPLIT_NO_EMPTY);
    if (!in_array('aw-featured-caption-enabled', $classes, true) || !is_singular()) {
        return $html;
    }
    $post_id = (int) ($instance->context['postId'] ?? get_the_ID());
    $image_id = get_post_thumbnail_id($post_id);
    $caption = trim(wp_strip_all_tags((string) wp_get_attachment_caption($image_id)));
    $end = strrpos($html, '</figure>');
    if (!$image_id || $caption === '' || $end === false || strpos($html, '<figcaption') !== false) {
        return $html;
    }
    return substr_replace($html, '<figcaption class="aw-featured-caption">' . esc_html($caption) . '</figcaption>', $end, 0);
}, 10, 3);
