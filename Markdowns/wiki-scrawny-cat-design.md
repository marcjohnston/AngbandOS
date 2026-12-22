# AngbandOS Wiki — Scrawny Cat Design

**Status:** Character selected and design discussion recorded 2026-12-21. Artwork, frame counts and behavior tuning remain prototype proposals.
**Engine:** [HTML Creature Engine](wiki-creature-engine-standard.md).

## Character and visual identity

Use the Scrawny Cat from Angband as the first small autonomous Wiki creature, inspired by Neko's desktop presence, not a copy of its pixel art. The initial concept study depicts a wiry, thin, scruffy cat with alert ears, whiskers, visible ribs and shaggy fur. It is a review concept, not an approved production asset. Use the Wiki's Leonardo da Vinci–inspired hard-pencil style, short crisp strokes, clean contours and close hatching/crosshatching. Follow the [illustration](wiki-illustration-standard.md), [color](wiki-color-standard.md) and [asset](wiki-asset-namespace-standard.md) owners; no new color exception, smudging, baked parchment or stray strokes. Verify every nontransparent master pixel and alpha, and inspect the actual parchment at display size.

Approve a master model sheet with front, rear, side and front/rear three-quarter views, consistent proportions, fur patterns, facial expressions and tail poses. Maintain the same character across all frames. A production-only skeletal rig, mesh deformation or hand-drawn replacement poses may help generate consistent frames; the browser receives completed raster animations, not a rig. Refine the same approved artwork instead of regenerating unrelated cats. Check temporal texture stability and silhouette consistency.

## Scale and directional artwork

Keep a consistent anatomical scale rather than a fixed frame rectangle. Proposed browser scale is two source pixels per CSS pixel, with approximately 64×48 CSS px side-view bounds. A 512×384 PNG master is an illustrative side-view starting size, not a fixed canvas requirement. Crop each frame and retain anchor offsets. Example browser bounds (not mandatory):

| Pose | Source px | Display CSS px |
| --- | --- | --- |
| Walking sideways | 128×96 | 64×48 |
| Running extended | 160×80 | 80×40 |
| Facing reader | 80×96 | 40×48 |
| Standing on hind legs | 96×128 | 48×64 |
| Sitting | 96×112 | 48×56 |
| Sleeping curled | 96×64 | 48×32 |
| Stretching | 160×64 | 80×32 |
| Hissing arched | 128×112 | 64×56 |
| Vertical jump | 96×144 | 48×72 |

Use eight movement directions: toward/away from reader, left/right and four diagonals. Five unique directions plus three mirrored directions are a proposed optimization. Include smooth turning and compatible directional transitions. Test 128-class versus larger source artwork before selecting one deployed scale.

## Animation inventory

The following is a preliminary single-direction/base-clip budget; counts exclude additional directional variants and transition clips. Use 60 FPS for fast movement where visibly useful, 30 for slower actions, 15 for subtle idles, with 60 FPS position updates. Author timing to natural motion rather than artificially duplicating frames.

| Clip | FPS | Frames |
| --- | ---: | ---: |
| Walk | 60 | 60 |
| Run | 60 | 36 |
| Jump | 60 | 60 |
| Land | 60 | 24 |
| Sit down | 30 | 30 |
| Stand up | 30 | 30 |
| Sitting idle | 15 | 60 |
| Lie down | 30 | 45 |
| Sleep/breathe | 15 | 75 |
| Wake | 30 | 60 |
| Stretch | 30 | 60 |
| Scratch | 30 | 60 |
| Lick paw | 30 | 90 |
| Yawn | 30 | 60 |
| Hiss | 30 | 45 |
| Claw swipe | 60 | 30 |
| Pounce | 60 | 48 |
| Eat | 30 | 90 |
| Turn | 60 | 36 |
| Standing idle | 15 | 60 |
| Total base frames | | 1063 |

Additional required design coverage before a complete library: trot, stalk, climb up/down, stand on hind legs and return, look around, blink, ear rotation, tail twitch/flick, wash face, defensive crouch, raised fur, arched sideways walk, single and double-paw attacks, repeated swipes, backward retreat facing threat, peek from shelter, lower head to food and recover, takeoff and landing variants. Final counts are determined by the transition graph and tests; do not treat 1063 as the total multi-direction library.

## Pose graph

- Standing ↔ walking ↔ trotting/running; turn through compatible directional poses.
- Locomotion → takeoff → jump → landing → standing or locomotion.
- Standing → sit down → sitting idle → scratch/lick/wash/yawn → sitting idle → stand up.
- Standing or sitting → lie down → sleep/breathe → wake → stretch → standing.
- Standing → defensive crouch/arched stance → hiss → warning swipe or attack/pounce → recover or retreat → hide/peek → standing.
- Standing → lower head → eat loop → raise head → standing.
- Standing → rise on hind legs → investigate/claw → return to four paws.
- Approach climbable surface → climb → grounded perch → climb down or jump/land.

Provide authored connecting sequences and safe interruption points. Keep paws planted at grounded transitions. A sleeping cat should not snap directly to running. Preserve animation phase during depth-layer transfers.

## Pointer reactions and personality

The user specifically likes hissing when the pointer approaches. Proposed graduated response distances are CSS pixels from the cat's visible/collision boundary, to be tuned:

| Distance | Response |
| --- | --- |
| Beyond 150 | Ignore |
| 100–150 | Turn head toward pointer |
| 60–100 | Watch cautiously, twitch tail |
| 30–60 | Lower body, flatten ears |
| Within 30 | Arch back and hiss |
| Persistent intrusion | Warning claw swipe |
| Continued intrusion | Retreat and hide behind an HTML object |

Use dwell times, hysteresis, cooldowns and approach speed to avoid rapid state oscillation. Vary reactions with curiosity, irritation, trust, hunger, fatigue, fear and playfulness. Peaceful stationary pointers may invite investigation; repeated approaches increase irritation; sleep may start with one eye opening, then waking and stretching before defensive behavior. Retreat rather than endlessly attacking. Optional sound is a future choice and off by default. Do not block clicks, follow relentlessly or simulate hover on touch. No pointer data leaves the browser.

## Autonomous page behavior

Explore actual HTML surfaces: walk along dividers and frame edges, perch on buttons or masthead, climb illustrations, jump between surfaces, hide behind TOC or footer, peek around corners, walk behind and then in front of an object with split-sprite rendering, chase or investigate a pointer, eat an occasional food sprite and sleep in sheltered areas. Avoid obscuring text or controls; respect restricted regions and reading activity. Hunger/fatigue and randomized bounded choices provide personality without AI inference. Food is decorative and does not modify article content.

## Production and refinement

1. Approve the master character sheet and intended display scale.
2. Produce one consistent side-view walk loop and standing pose, using production rig or controlled drawing if useful.
3. Export PNG masters and cropped WebP test atlases; compare visual quality, palette, alpha, size and compression at actual display dimensions.
4. Refine gait, foot contact, texture flicker, silhouette and loop seam using frame stepping and slow playback.
5. Add sitting transitions and idle, then directional movement and depth/occlusion tests in the engine fixture.
6. Add hiss, warning swipe, retreat and hiding as the first personality milestone; then remaining animation groups.
7. Validate every clip, transition, direction, atlas metadata and pointer response. Record approvals and revisions; archive only approved masters and keep review proofs separate.
8. Integrate only after engine and artwork acceptance, following the engine standard and existing Wiki owners.

Open decisions: final model sheet, exact frame dimensions and rates, transition count, direction coverage for nonlocomotion actions, temperament thresholds, food design, optional sound and mobile behavior. No production assets, implementation, installation or measured performance are claimed here.
