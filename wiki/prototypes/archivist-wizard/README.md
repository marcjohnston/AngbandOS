# The Archivist: grayscale wizard prototype

An original, articulated travelling wizard for the AngbandOS Wiki. The mesh has a folded brim and crown, a stitched hat band, a pleated wool robe, a graphite-hatched silver beard, and a crooked walking staff. The monochrome textures are procedural pencil strokes mapped to the mesh, not a screenshot or an image cutout. Geometry, textures, rig, and animation are original. The GLB contains all textures and does not request external model assets.

| File | Purpose |
| --- | --- |
| `archivist-wizard.glb` | glTF 2.0 binary, with nine joints, `Idle` (~4 sec) and `Wave` (~3.2 sec). 34,776 triangles, 11 draw calls. |
| `archivist-wizard-poster.png` | Transparent, 680×800 neutral gray fallback with no visible chroma. |
| `model-viewer.min.js` | Unmodified Google `@google/model-viewer` 4.1.0 pinned release. See the separate license. |
| `MODEL-VIEWER-LICENSE.txt` | Upstream Apache 2.0 license. |
| `make.py`, `pencils.py` | Rebuild the model, Blender source file, original pencil textures, and still. |
| `archivist-wizard.blend` | Editable Blender source with packed textures. |
| `validation.json` | Khronos compliance report. |

## Rebuild

With Blender 4.3 and Python with Pillow, run `python pencils.py && blender -b -t 6 -P make.py`. The source saves an editable Blender scene, exports the binary and renders the PNG. Blender's Cycles denoiser is not required.

## View

The active interactive viewer is maintained in the WordPress article's sandboxed Custom HTML block under the [WordPress Rendering Standard](../../../Markdowns/wiki-wordpress-rendering-standard.md). The duplicate standalone HTML and local-only viewer test fixture were retired. Preserve the model, poster, pinned runtime, and license; the WordPress block references the pinned deployment assets. Use suitable MIME types for JavaScript, PNG and `model/gltf-binary`. No preloading is necessary. The still renders before the viewer, avoids animation and WebGL work until a visitor activates 3D, and remains if WebGL or the asset load fails. Color in the buttons belongs to the Wiki theme, not the wizard. The viewer dispatches no personal data or telemetry code and all assets can be self-hosted. Embed with a descriptive iframe title and enough height for the canvas, instructions and controls, including one extra toolbar row at the narrowest widths.

The button plays the Wave clip once and returns to Idle. Reduced-motion preferences suppress automatically looping idle; a deliberate click can still ask for one wave. Use the camera buttons as alternatives to drag and pinch. A single finger vertically over the canvas can continue scrolling the containing page.

Upstream runtime: https://github.com/google/model-viewer/tree/v4.1.0  
Validation: https://github.com/KhronosGroup/glTF-Validator
