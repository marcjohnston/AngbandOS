---
title: "Credits"
slug: credits
last_updated: 2026-12-18
excerpt: "The creators, maintainers, and contributors behind Moria, Angband, and AngbandOS."
featured_image: ../../../Images/wiki-credits-featured.png
featured_alt: "An open scroll with a quill and inkwell"
---

# Credits

## Project, Community, and Wiki Credits

- **Iggy Hunter**: AngbandOS project lead. Refactors the game engine and Web client, guides the Wiki, and reviews its editorial and visual direction. [5], [6]
- **Dean Anderson**: Creator of Cthangband. His C# rewrite provided the starting code for AngbandOS. [7]
- **Gwarl**: Launched the experimental angband.live browser server in 2017 and documented its ongoing administration. The site is a separate community project. [12], [13]
- **Dot (OpenAI)**: Assisted with Wiki research, drafting, illustrations, and page layout. This credit is for Wiki production, not game development.

## Design Inspirations

## Rogue and the terminal tools behind it

Michael Toy and Glenn Wichman created the original Rogue at UC Santa Cruz. Toy wrote most of the early code, while both contributed to the design and Wichman supplied the name. Ken Arnold joined development at UC Berkeley. Jon Lane later worked with Toy to bring Rogue to the IBM PC. [9], [11]

The tools deserve separate credit. Ken Arnold wrote Berkeley’s `curses` screen library. In his original documentation, Arnold credits Bill Joy for the terminal descriptions and cursor-motion routines that the library built on. [10]

Iggy Hunter first played Rogue on a school mainframe while attending Kensington High School in Buffalo, New York, from 1984 to 1988. He credits his computer science teachers Dave Stark, Robert Fritzinger Jr., and Ronald Astridge for that early influence. In his recollection, Fritzinger taught there before Astridge. See also [Kensington in the 1985 Congressional Record](https://www.govinfo.gov/content/pkg/GPO-CRECB-1985-pt9/pdf/GPO-CRECB-1985-pt9-3-2.pdf#page=113).

A February 1982 community newsletter called Kensington’s offering a four-year Computer Science magnet program and described its emphasis on math, programming languages, and hands-on computer operations. Its lab photograph identifies Robert Fritzinger Jr. as a teacher. [February 1982 newsletter and lab photograph](https://nyheritage.contentdm.oclc.org/digital/api/collection/p16694coll110/id/9360/download#page=1). A [University at Buffalo article](https://www.buffalo.edu/ubreporter/archive/vol28/vol28n24/partner1.html) documents Astridge’s later work as a computer instructor at City Honors. The school district lists him in its [2024 Kenmore East Hall of Fame class](https://www.ktufsd.org/athletics/hall-of-fame/kenmore-east-hall-of-fame).

## Neko the Cat

Neko the Cat was an animated desktop pet that ran over windows and chased the mouse pointer. It inspired the idea of a wizard that inhabits and reacts to the actual AngbandOS Wiki page. The wizard is an original design; it does not reuse Neko’s sprites. The historical Windows 3.x version shown below predates the later Windows 95 port. The Windows port’s license credits Masayuki Koba for the X Window source and David Harvey for the Windows port.

![A small animated Neko cat and its About dialog on a Windows 3.x desktop.](https://angbandos.skarstech.com/wiki-qa/wp-content/uploads/2026/12/wiki-neko-for-windows-3-historical-screenshot-redacted.png)

Neko for Windows 3.x, the edition by Dara T. Khani shown in the archive. Historic contact details obscured. [Source: Neko historical archive](https://github.com/eliot-akira/neko/blob/main/1992-neko-for-windows-3/neko-for-windows-3.jpg). The original third-party screenshot is not stored in the repository.

- [Historical screenshot of Neko running on Windows 3.x](https://github.com/eliot-akira/neko/blob/main/1992-neko-for-windows-3/neko-for-windows-3.jpg)
- [Neko historical archive](https://github.com/eliot-akira/neko#screenshots)
- [Windows port license and attribution](https://github.com/leiqunni/Neko98/blob/master/license.txt)

## The games that came before Angband

Robert Alan Koeneke created Moria, drawing inspiration from Rogue and writing the game for VMS. Jimmey Todd helped develop its character generator, and James E. Wilson adapted the game to C as Umoria. Angband inherited its starting code from Umoria, which is why the Angband project still credits both Koeneke and Wilson. [1], [2], [3]

## Angband's creators and maintainers

Alex Cutler and Andy Astrand started Angband at the University of Warwick with help from other students. The upstream historical record also names Sean Marsh, Geoff Hill, and Charles Teague for work on the early game. Teague adapted it for DOS, and Keith Randall adapted a later version for the Macintosh. Their work brought Angband to players using different computers and gave later developers working examples to build on. [2], [3], [4]

Charles Swiger maintained the game after its public debut, followed by Ben Harrison. Later maintainers included Robert Ruehlmann, Anna Sidwell, and Nick McConnell. The upstream credits acknowledge many more contributors, including the people who worked on code, ports, sound, and graphics, as well as those who reported problems and discussed changes. [2], [3]

## The AngbandOS project

Iggy Hunter documents the AngbandOS refactor and its development in the project's repository. AngbandOS grew out of Dean Anderson's Cthangband, which supplied its starting code. The AngbandOS work separated the game core from its interfaces and pursued a configurable system. Those are AngbandOS contributions; the work on the predecessor games remains credited to their own authors and maintainers. [5], [6], [7], [8]

Bug reports, testing, documentation, and the people who help other players are part of this history too. For more names and specific contributions, see the original project records below.

## Related Articles

- [Origins of Angband](origins-of-angband.md)
- [AngbandOS Chronology](angbandos-chronology.md)
- [The Angband Community](the-angband-community.md)

## References

1. [Umoria project credits](https://umoria.org/about/)
2. [Angband's upstream version history](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/docs/version.rst)
3. [Angband's upstream credits](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/docs/thanks.rst)
4. [Angband 2.4.frog-knows release archive](https://rephial.org/release/2.4.fk)
5. [AngbandOS project README](https://github.com/marcjohnston/AngbandOS/blob/418db7cf4ced1221c24df4909615aebafd102837/README.md)
6. [AngbandOS developer's community project update](https://angband.live/forums/forum/angband/development/258099-angbandos)
7. [Cthangband source repository](https://github.com/Gurbintroll/Cthangband)
8. [AngbandOS Web replay work, credited to Iggy Hunter](https://github.com/marcjohnston/AngbandOS/commit/c8d36183b3c9dad1ee2eab5c109bb6544d95a9a1)

9. [Glenn R. Wichman, A Brief History of Rogue](https://www.wichman.org/roguehistory.html)
10. [Ken Arnold, Screen Updating and Cursor Movement Optimization (4BSD documentation)](https://www.tuhs.org/cgi-bin/utree.pl?file=4BSD/usr/doc/curses/intro.0)
11. [4.2BSD documentation catalog, A Guide to the Dungeons of Doom](https://www.tuhs.org/cgi-bin/utree.pl?file=4.2BSD/usr/doc/misc/contents.t)

12. [Gwarl’s 2017 angband.live launch announcement](https://angband.live/forums/forum/angband/development/8060-experimental-webserver)
13. [Gwarl’s angband.live server update](https://angband.live/forums/forum/angband/development/9296-new-angband-live-server)

[12]: https://angband.live/forums/forum/angband/development/8060-experimental-webserver
[13]: https://angband.live/forums/forum/angband/development/9296-new-angband-live-server

[1]: https://umoria.org/about/
[2]: https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/docs/version.rst
[3]: https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/docs/thanks.rst
[4]: https://rephial.org/release/2.4.fk
[5]: https://github.com/marcjohnston/AngbandOS/blob/418db7cf4ced1221c24df4909615aebafd102837/README.md
[6]: https://angband.live/forums/forum/angband/development/258099-angbandos
[7]: https://github.com/Gurbintroll/Cthangband
[8]: https://github.com/marcjohnston/AngbandOS/commit/c8d36183b3c9dad1ee2eab5c109bb6544d95a9a1
[9]: https://www.wichman.org/roguehistory.html
[10]: https://www.tuhs.org/cgi-bin/utree.pl?file=4BSD/usr/doc/curses/intro.0
[11]: https://www.tuhs.org/cgi-bin/utree.pl?file=4.2BSD/usr/doc/misc/contents.t

Last updated: December 18, 2026
