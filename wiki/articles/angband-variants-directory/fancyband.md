# Fancyband

[Wiki QA draft](https://angbandos.skarstech.com/wiki-qa/?page_id=6751&preview=true)  
Verified December 19, 2026. Source commit `62f83781f8300a854bf8c4300f4954e3eb70d579`.

An Angband 4.2.6 interface fork with terminal tiles, mouse-driven screens, and a built-in tile editor. Its stated goal is to preserve vanilla rules.

## Origins and release history

Fancyband began with an Angband 4.2.6 source import. The author’s engine notes date the Fancyband modifications to October 28, 2026. The public release archive starts with 0.3.0 on November 6 and lists 0.3.2 the following day. These are package dates, not the first development commit.

This is an interface fork rather than a rules overhaul. It builds on its own copy of the Angband engine, adds hooks for screens and prompts, and connects it to a separate terminal client. The release archives include a Linux x86-64 build and source, not working releases for every planned platform.

## Notable differences

- Tiles and mouse controls: The client renders graphic tiles within a compatible terminal, including over SSH, and replaces a number of keyboard-oriented screens with mouse-friendly layouts.
- Layered tile editing: Choose tiles and effects such as a colored outline or an animation without rewriting the original tile sheet. The source separates shipped defaults, preferences shared across characters, and overrides for one character. Changes show on the map immediately; leaving without saving restores the saved settings.

## Sources

- [Pinned project README](https://github.com/mmatis/fancyband/blob/62f83781f8300a854bf8c4300f4954e3eb70d579/README.md)
- [Engine change register and vanilla baseline](https://github.com/mmatis/fancyband/blob/62f83781f8300a854bf8c4300f4954e3eb70d579/engine/FANCYBAND-CHANGES.md)
- [Tile editor implementation](https://github.com/mmatis/fancyband/blob/62f83781f8300a854bf8c4300f4954e3eb70d579/client/internal/ui/tileeditor.go)
- [Layering and virtual tiles](https://github.com/mmatis/fancyband/blob/62f83781f8300a854bf8c4300f4954e3eb70d579/client/internal/tiles/edits.go)
- [Earliest archived release: 0.3.0](https://github.com/mmatis/fancyband/releases/tag/v0.3.0)
- [Latest verified release: 0.3.2](https://github.com/mmatis/fancyband/releases/tag/v0.3.2)
