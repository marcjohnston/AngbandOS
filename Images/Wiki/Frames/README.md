# Wiki fantasy frame assets

Approved style: thin, asymmetrical botanical linework in warm sepia, with transparent backgrounds.

- `Wiki-Frame-Master.svg` is the four-frame master reference sheet.
- `Frame-01.svg` through `Frame-04.svg` are the individual full-frame assets.
- Each `Frame-0N-Components.svg` contains nine addressable SVG symbols: top-left, top, top-right, left, center, right, bottom-left, bottom, bottom-right. Symbol IDs are `frame-0n-<component>` (lowercase).
- Use the corner symbols at fixed dimensions and stretch the edge symbols along one axis. The center symbol is intentionally empty.
- Initial nine-slice insets: 110 px on each side of the 640 × 400 source frame. Validate at actual WordPress block sizes before locking CSS dimensions.
