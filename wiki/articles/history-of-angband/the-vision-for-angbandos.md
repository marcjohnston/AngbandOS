---
title: "The Vision for AngbandOS"
slug: the-vision-for-angbandos
last_updated: 2026-12-16
excerpt: "A familiar dungeon crawl, with tools intended to let more people design their own games."
featured_image: ../../../Images/wiki-the-vision-for-angbandos-featured.png
featured_alt: "A technical drawing of separate dungeon pieces designed to fit together"
---

# The Vision for AngbandOS

Angband's variants show how much a familiar dungeon crawl can change in different hands. Traditionally, creating a variant begins with a copy of another game's source code and may require rewriting parts of it. AngbandOS asks how much of that design work could happen in configuration instead. The project traces that goal back to its refactor of Cthangband. [1]

## One engine, distinct game designs

The project separates the rules engine from the interface that presents it. A browser client can display the dungeon and accept commands while the core resolves what those commands do. A **GamePack** supplies definitions for a particular game, including the character races and classes it offers. The project's goal is to let a designer create a class that plays differently, rather than rename an existing class and inherit its behavior. A June 2026 project update reported support for JSON configuration and compiled GamePacks. A later commit records the move toward configurable race definitions. [1], [2], [3]

The distinction matters in this Wiki. Vanilla Angband has its own catalog and rules. The Cthangband-derived content used during AngbandOS development belongs to a different game lineage. A configurable engine does not make those two sets of content interchangeable.

## Make room for designers who don't write code

The long-term goal is a browser-based workflow for creating or adapting a game without first learning to program. A designer should be able to decide what choices a class offers the player, then test those choices in play. The README describes this workflow as an objective. Configurable parts in the code show progress toward it; they do not establish that a designer can already build and publish a complete GamePack without coding. [1], [3]

## Related Articles

- [AngbandOS Chronology](angbandos-chronology.md)
- [Origins of Angband](origins-of-angband.md)

## References

1. [AngbandOS project README and design goals](https://github.com/marcjohnston/AngbandOS/blob/418db7cf4ced1221c24df4909615aebafd102837/README.md)
2. [AngbandOS developer's GamePack and configuration update](https://angband.live/forums/forum/angband/development/258099-angbandos)
3. [Configurable races implementation change](https://github.com/marcjohnston/AngbandOS/commit/af5822e0ecb781e95af3b284d41f683cc0e111c7)

[1]: https://github.com/marcjohnston/AngbandOS/blob/418db7cf4ced1221c24df4909615aebafd102837/README.md
[2]: https://angband.live/forums/forum/angband/development/258099-angbandos
[3]: https://github.com/marcjohnston/AngbandOS/commit/af5822e0ecb781e95af3b284d41f683cc0e111c7

Last updated: December 16, 2026
