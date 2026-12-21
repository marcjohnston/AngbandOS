# Utumno

Matt Craighead’s single-player Angband offshoot with real-time dungeon turns, an isometric view, and mouse-driven movement and combat.

- **Author:** Matt Craighead; Dave Bacher ported 1.0a5 to OS/2
- **First numbered alpha:** May 1997 (v0.1a1 in Craighead’s version history; exact first public release unverified)
- **Version:** 1.0a5 (last verified original alpha; OS/2 port also archived)
- **Last dated distribution evidence:** December 1998 (preserved OS/2 port build; last original maintenance date unverified)
- **QA draft:** https://angbandos.skarstech.com/wiki-qa/?page_id=6560&preview=true

## Origins and Release History

Utumno starts in town and retains Angband’s single-character journey to Morgoth. Its graphics are not just a different way to draw the same turns: the dungeon loop advances using elapsed time, and a mouse click can queue multiple steps or attacks while the dungeon continues to run.

Craighead’s bundled version history dates the first numbered alpha, v0.1a1, to May 1997 and identifies Angband 2.7.9v6 at the split. A later community FAQ lists 2.7.9v3 instead. This profile follows the author’s account, without treating May 1997 as a verified public release day.

The preserved 1.0a5 package has DOS and Windows builds as well as Dave Bacher’s OS/2 port. The December 1998 archive date is for the OS/2 distribution, not the original 1.0a5 release. The original README calls it an alpha and says it cannot load saves from earlier versions.

## Notable Differences

- Real-time dungeon turns: The dungeon loop accumulates elapsed time and uses the game-speed setting to decide when to run turns, rather than waiting for one command per turn.
- Isometric mouse control: Click a tile to walk around simple obstacles. Click a monster to chase and attack it until it dies or leaves sight. Keyboard commands still handle actions such as opening the inventory.

## Evidence

- [Preserved 1.0a5 package: original README, VERSION.HLP, COMMAND.HLP, and dungeon loop source; OS/2 port notes](https://hobbesgram.org/file/69c58f45_845f8931)
- [Craighead discussing Utumno in June 1997](https://groups.google.com/g/rec.games.roguelike.angband/c/_0XRh5MRHfw/m/pkb01rYBnnQJ)
- [December 2000 variant FAQ (comparison and conflicting base version)](https://groups.google.com/g/rec.games.roguelike.angband/c/OD0b2Z0QYc0)

Inspected archived ZIP SHA-256 `2661bee74fd42a53f51da9afc5793f5903d8e6ee22dbfb7f489f5989dda8dcbb`. Read `dat/HELP/VERSION.HLP`, `dat/HELP/GENERAL.HLP`, `dat/HELP/COMMAND.HLP`, `doc/README`, `doc/README.OS2`, and `doc/utum10a5.txt`; inspected elapsed-time loop in `source/V1.0A5/SRC/DUNGEON.CPP` lines 1523–1564. No executables were run. Date provenance: May 1997 is the start of the numbered versions in the author's account, not a verified date of first public availability. OS/2 archive date is not original branch maintenance and no port is counted as another ruleset on the present evidence.

## X11 Port

Marcello Sega and Marco Vecchiocattivi ported Utumno to GNU/Linux and X11 as Xutumno 1.0a6. The port help documents pausing while input remains available, not a return to the original Angband turn system. Read the [port source README](https://github.com/NickMcConnell/AngbandPlus/blob/6f7afcf66b0977b488ac86ef2982261f82117b09/README#L5-L43) and [command help](https://github.com/NickMcConnell/AngbandPlus/blob/6f7afcf66b0977b488ac86ef2982261f82117b09/dat/help/command.hlp#L90-L100). This port remains part of the Utumno profile; the archive does not establish a separate core ruleset.
