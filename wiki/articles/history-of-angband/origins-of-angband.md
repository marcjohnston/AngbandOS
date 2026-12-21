---
title: "Origins of Angband"
slug: origins-of-angband
last_updated: 2026-12-16
excerpt: "How a Rogue-inspired dungeon game became Angband, from Moria and Warwick to a project sustained by generations of volunteers."
featured_image: ../../../Images/wiki-origins-of-angband-featured.png
featured_alt: "A stone doorway and steps descending into a dungeon"
---

# Origins of Angband

## How terminal screens made Rogue possible

Around 1980, students often worked at text terminals connected to shared university computers. In an adventure game, descriptions and replies might simply scroll past. At UC Berkeley, Bill Joy’s work on a screen editor described what different terminals could do and provided routines to move the cursor efficiently. Ken Arnold reused that work in `curses`, a library that let programs place characters at specific positions and redraw just the parts of the screen that changed. [11]

At UC Santa Cruz, Michael Toy and Glenn Wichman realized that ordinary letters and symbols could form a live dungeon map. Both shaped Rogue’s design; Toy did most of the original programming, and Wichman named the game. They also had the program generate a new dungeon each time, so even its creators didn’t know what was around the next corner. After Toy transferred to Berkeley, Arnold joined him in developing the game. Its inclusion with 4.2BSD Unix helped it reach other universities. [10], [12]

## From Rogue to Moria

Angband began with a game that did not yet bear its name. While studying at the University of Oklahoma, Robert Alan Koeneke played Rogue and wanted a dungeon game on the VMS computers he could use. In his own account, he describes taking inspiration from Rogue, then writing Moria himself. Rogue inspired Moria; it was not the code the Warwick developers would later build on. James E. Wilson adapted Moria to C as Umoria, making it easier to run on other systems. Umoria 5.2.1 was the direct code base for Angband 1.0. [1], [2]

## The Warwick years

In 1990, Alex Cutler and Andy Astrand, with help from other University of Warwick students, created Angband 1.0. They built on the Tolkien setting, expanding the dungeon with more monsters and objects, including unique monsters, artifacts, and special rooms. Sean Marsh, Geoff Hill, Charles Teague, and others continued the work. [1]

The game existed at Warwick before outsiders could download it. The first public release outside the university was **2.4.frog-knows**, released for Unix on April 11, 1993, with a DOS port appearing about the same time. Teague's later PC releases went beyond adapting the game to different hardware. PC Angband 1.4, released March 7, 1994, introduced its own changes, including a revised speed system. Some PC changes made their way back into the main game. [1], [3], [4]

## A game maintained in public

By late 1993, Charles Swiger was collecting fixes and contributions for the main game. His December 8 beta was followed by 2.5.1 on December 15, his first official release as maintainer. Ben Harrison took over with 2.7.0 on January 1, 1995. His rewrite made it easier to support multiple platforms, building in part on Keith Randall's Macintosh port of 2.6.1. [1], [5]

- **2002: Angband 3.0.0.** Robert Ruehlmann's release incorporated Jonathan Ellis's balance work and spell lists from GWAngband. [6]
- **Angband 3.0.8 through 3.5.1.** The upstream credits identify Anna Sidwell as maintainer for this span. [7]
- **2015: Angband 4.0.0.** Nick McConnell coordinated a restructuring intended to make the code easier to work on before changing how the game played. [8]
- **2025: Angband 4.2.6.** Released December 15, the update included more informative descriptions for cursed objects and fixes to the automated player. [9]

The main game continued alongside ports and forks. A **port** adapts a game to a different platform; a **fork** takes a copy of the code in a new direction and can develop rules and releases of its own. In Angband's early history those paths sometimes overlapped, and changes traveled back to the main game.

## Related Articles

- [Credits](credits.md)
- [The Angband Community](the-angband-community.md)

## References

1. [Angband's upstream version history](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/docs/version.rst)
2. [Umoria project history and Robert Alan Koeneke's recollection](https://umoria.org/history/)
3. [Angband 2.4.frog-knows release archive](https://rephial.org/release/2.4.fk)
4. [PC Angband 1.4 release archive](https://rephial.org/release/pcangband-1.4)
5. [Angband 2.5.1 release archive](https://rephial.org/release/2.5.1)
6. [Angband 3.0.0 release archive](https://rephial.org/release/3.0.0)
7. [Angband's upstream credits](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/docs/thanks.rst)
8. [Angband 4.0.0 release archive](https://rephial.org/release/4.0.0)
9. [Angband release archive and 4.2.6 release notes](https://rephial.org/release)

10. [Glenn R. Wichman, A Brief History of Rogue](https://www.wichman.org/roguehistory.html)
11. [Ken Arnold, Screen Updating and Cursor Movement Optimization (4BSD documentation)](https://www.tuhs.org/cgi-bin/utree.pl?file=4BSD/usr/doc/curses/intro.0)
12. [4.2BSD documentation catalog, A Guide to the Dungeons of Doom](https://www.tuhs.org/cgi-bin/utree.pl?file=4.2BSD/usr/doc/misc/contents.t)

[1]: https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/docs/version.rst
[2]: https://umoria.org/history/
[3]: https://rephial.org/release/2.4.fk
[4]: https://rephial.org/release/pcangband-1.4
[5]: https://rephial.org/release/2.5.1
[6]: https://rephial.org/release/3.0.0
[7]: https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/docs/thanks.rst
[8]: https://rephial.org/release/4.0.0
[9]: https://rephial.org/release
[10]: https://www.wichman.org/roguehistory.html
[11]: https://www.tuhs.org/cgi-bin/utree.pl?file=4BSD/usr/doc/curses/intro.0
[12]: https://www.tuhs.org/cgi-bin/utree.pl?file=4.2BSD/usr/doc/misc/contents.t

Last updated: December 16, 2026
