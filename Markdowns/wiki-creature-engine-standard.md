# AngbandOS Wiki — HTML Creature Engine Standard

**Status:** Design baseline recorded 2026-12-21; implementation and numeric targets pending prototype validation.
**Scope:** Optional animated creatures inhabiting the existing WordPress Wiki, not the separate game site or 3D Wiki.
**Character design:** [Scrawny Cat](wiki-scrawny-cat-design.md).

## Decisions and ownership

The user selected pre-rendered animations for browser playback, small variable-sized sprites, interaction with real HTML elements, coordinated foreground/background rendering and split-sprite occlusion. The engine is generic; creature-specific art and behavior belong in creature packages. Proposed values below are starting points, not measured results or release approvals. Existing [rendering](wiki-wordpress-rendering-standard.md), [design](wiki-design-standard.md), [color](wiki-color-standard.md), [asset](wiki-asset-namespace-standard.md) and [illustration](wiki-illustration-standard.md) owners remain authoritative.

## Runtime architecture

Use JavaScript and Canvas 2D as the initial implementation, without requiring WebGL, a graphics framework, runtime skeletal deformation, AI inference or server simulation. A single logical entity owns position, velocity, facing, depth, animation clock, current frame, state and temperament. Rendering layers never own independent copies of simulation state. Use requestAnimationFrame with elapsed time, capped simulation steps and one shared frame snapshot. Target display-synchronized 60 FPS movement; animation frames may have different authored rates. Pause hidden tabs, reset elapsed time on resume and avoid catch-up bursts.

Maintain document coordinates for world position, viewport coordinates for rendering and a virtual Z coordinate for depth. Z may influence perspective scale, occlusion and route selection; it is not a real 3D scene. Preserve anatomical scale across poses. Mirror symmetric directions only where artwork and metadata permit.

## Coordinated canvases and occlusion

Provide transparent foreground and background rendering layers around selected HTML objects, above parchment. Prefer small movable canvases or bounded dirty regions for a single creature; viewport canvases are an alternative to benchmark. Never allocate a canvas covering the entire scrollable document. Size backing stores for device pixel ratio with a tested cap. Both layers use pointer-events:none, are decorative and excluded from keyboard focus and accessibility trees.

Render a single frame into both layers when crossing a depth boundary. Compute complementary clipping regions in a shared coordinate system, then draw with identical transforms, anchor, frame index and timestamp. Use vertical, horizontal, diagonal or polygon clips; optional alpha masks can follow irregular PNG ornaments. Avoid overlap/double alpha and gaps. HTML opacity and stacking contexts determine actual occlusion; transparent frames are not automatically solid. Use explicit masks or local stacking layers where necessary. Do not change approved page backgrounds to hide a sprite. Multiple overlapping objects may require additional depth regions; prototype before expanding beyond two layers.

Acceptance example: approach an illustration, turn away, walk behind it, emerge on the opposite side, turn toward the reader and walk in front. During emergence the head may be foreground while the tail remains behind. No snapping, duplicated pixels, frame reset or discontinuous movement.

## HTML environment and physics

Discover eligible surfaces through a shared adapter and optional data-creature-surface annotations. Proposed capabilities: walkable, climbable, occluder, solid, jumpable, perch, shelter, restricted and interactive. Allow multiple capabilities per element. Use actual DOM geometry, not a screenshot. Cache geometry and invalidate on resize, scroll, layout changes, image/font loading and TOC expansion; batch DOM reads and writes, avoid layout queries every frame. Account for nested scroll containers, sticky/fixed elements, zoom and responsive layout. Use conservative fallback when geometry is unavailable.

Use simple gravity, grounded anchors, collision bounds and route planning around obstacles. Jump trajectories are computed by the engine while pre-rendered frames describe body movement; synchronize takeoff, apex and landing. Walking speed and gait contact timing must agree to prevent foot sliding. Candidate surfaces: dividers, illustration edges, frame edges, header buttons, sidebar, tables, masthead and footer. Avoid text, forms, focus indicators, menus and active reading areas. Never intercept navigation, selection, scrolling or touch gestures. Pointer observation is passive; no synthetic clicks or changes to page content.

## Asset and animation contract

Keep full-resolution lossless PNG masters under Images/ on dev only after approval, following the asset owner. Use transparent WebP publishing atlases derived from masters; prefer lossless or verified fidelity. No SVG or baked parchment. Crop each frame to its occupied bounds, preserve offsets and pack into bounded atlases with padding to prevent sampling bleed. One browser asset scale per release; variable frame dimensions are intentional. Use versioned lowercase wiki- filenames, e.g. wiki-v1-scrawny-cat-locomotion.webp and corresponding PNG master names. Store a versioned JSON manifest with atlas dimensions, frame rectangles, original bounds, pivot/ground anchor, collision bounds, duration, facing, mirror rules, contact points and event markers. Validate all references and bounds.

Each clip declares start/end pose, loop policy, frame timing, nominal speed, interruptible windows and allowed transitions. Use a pose/state graph with authored transition clips rather than arbitrary crossfades between incompatible silhouettes. A transition must preserve position, scale, contact anchors and direction. Queue or safely interrupt actions at designated frames; fall back to a compatible idle if an asset is unavailable. Optional blink/tail overlays require separate validated artwork and synchronization. Support eight directions using five unique views and three mirrored views where appropriate; not every action requires all directions.

## Delivery and performance

Proposed budgets: initial package under 500 KB, complete single-creature library under 15 MB, engine under 50 KB compressed, active decoded images under 32 MB, 60 FPS movement. These are targets, not guarantees. Start with standing/walking/turning; load running/jumping/landing next, then rest, grooming, defense and eating on demand or during idle. Do not block article rendering. Decode before use, bound concurrent fetch/decode, evict unused decoded atlases and handle errors gracefully. Cache versioned static assets on IIS with appropriate long-lived HTTP caching; use a manifest revision to invalidate changed packages. No per-frame network traffic.

RGBA decoded memory is width × height × 4 bytes per atlas, including padding; compressed transfer size is separate. For 1,000 uncropped frames, 128×96 is 46.9 MiB, 256×256 is 250 MiB. Cropping and selective residency reduce the active footprint. Illustrative 500 KB initial / 12 MB complete transfer at 5, 10, 25, 50 and 100 Mbps: 0.8/19.2, 0.4/9.6, 0.16/3.84, 0.08/1.92, 0.04/0.96 seconds respectively, excluding latency, server response and decode. Measure actual assets, cold/warm cache, mobile memory, decode time and frame pacing; directional variants can substantially increase library size.

## Accessibility and lifecycle

Proposed safeguards: opt-out/pause control, respect prefers-reduced-motion (default to disabled or static), no sound by default, no forced pointer following, no layout shifts, no focus stealing. On touch devices use autonomous behavior rather than simulated hover harassment. Stop when offscreen or hidden; clean up listeners, observers, timers and canvases on teardown. A failed or disabled engine must leave the Wiki fully usable. Keep behavior local; do not collect pointer telemetry or personal data. Multiple creatures are a future extension with explicit resource limits.

## Prototype and acceptance

1. Build a standalone HTML fixture with real headings, buttons, dividers, images and frames. Test standing, walking, sitting down, sitting idle and standing up.
2. Validate synchronized split rendering around one object, including transparent frame regions and scrolling. Compare small versus viewport canvases.
3. Test directional locomotion, jumps and anchor continuity; add pointer reactions and state transitions.
4. Benchmark actual 128-class versus larger derivatives at intended size, 30 versus 60 FPS artwork, cold/warm load, decoded memory, CPU and frame pacing.
5. Provide a test harness with animation/transition selectors, speed, size, frame stepping, anchors, collision and clipping overlays, FPS and measured resource statistics (label estimates).
6. Expand library only after visual and runtime approval. Integrate on Wiki QA only when authorized, check desktop/mobile, keyboard, reduced motion, navigation, TOC, forms, scroll and stacking. Preserve all approved layout. Record exact asset and code revisions, measurements, failed checks and user approval. No automatic production promotion.

Open decisions: final canvas sizing strategy, depth mapping, mask format, manifest schema version, asset package sizes, mobile default, final directional coverage and integration packaging. No implementation or benchmark is claimed by this document.
