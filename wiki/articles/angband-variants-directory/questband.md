# Questband

Enyah Eleets’s Entroband-derived variant reworks Half-Troll combat and adds an optional greater-vault room distribution.

- **Author:** Enyah Eleets (Questband); Entroband and Hengband contributors (inherited code)
- **Current Maintainer:** No active Questband maintainer verified
- **Version:** Archived as 1.0.0; retained in-game version constants resolve to 1.7.1
- **First Release:** Unknown; November 2005 in the bundled history is not independently verified
- **Last Maintained:** Unknown; April 2013 is the archive import, not verified maintenance
- **Repository:** https://github.com/NickMcConnell/AngbandPlus/tree/564232150e3512cc1d166d67badb718edb836707

## Origins and Release History

Questband is the project credited to Enyah Eleets in the archived opening screen. It is not Heino Vander Sanden’s Quest Angband or John Spetz’s QAngband. Its archived source closely matches Entroband, but has independently identifiable changes to combat and dungeon-room generation. The quest definition file itself is identical in the two archives, so Questband’s title is not evidence that these quests were new.

The splash shows 1.0.0, while the retained program constants calculate 1.7.1, the same as the compared Entroband source. The bundled help assigns Questband the same November 1, 2005 date that the predecessor help gives Entroband, with largely identical surrounding wording. Treat the first public release date as unverified rather than using that date or the 2013 archive import.

## Notable Differences

- Half-Troll combat: At level 30, Battle Frenzy heals, removes fear and temporarily increases speed. The combat calculations also add Half-Troll melee blows at levels 25 and 35.
- Optional unusual rooms: On eligible dungeon types, enabling the new option gives greater vaults all of the room-selection weight. Beginner, chameleon and smallest dungeons are exempt from this branch.

## Sources

- [Archived opening screen and credits](https://github.com/NickMcConnell/AngbandPlus/blob/564232150e3512cc1d166d67badb718edb836707/lib/file/news.txt#L1-L17)
- [Questband program version constants](https://github.com/NickMcConnell/AngbandPlus/blob/564232150e3512cc1d166d67badb718edb836707/src/defines.h#L42-L60)
- [Questband and Entroband history text](https://github.com/NickMcConnell/AngbandPlus/blob/564232150e3512cc1d166d67badb718edb836707/lib/help/version.txt#L1-L13)
- [Entroband history for comparison](https://github.com/NickMcConnell/AngbandPlus/blob/2cb056816f38c6c329c38ae354d12966d49e6452/lib/help/version.txt#L1-L10)
- [Battle Frenzy behavior](https://github.com/NickMcConnell/AngbandPlus/blob/564232150e3512cc1d166d67badb718edb836707/src/racial.c#L1559-L1569)
- [Battle Frenzy availability](https://github.com/NickMcConnell/AngbandPlus/blob/564232150e3512cc1d166d67badb718edb836707/src/racial.c#L2775-L2787)
- [Half-Troll blows](https://github.com/NickMcConnell/AngbandPlus/blob/564232150e3512cc1d166d67badb718edb836707/src/xtra1.c#L5165-L5176)
- [Unusual rooms option](https://github.com/NickMcConnell/AngbandPlus/blob/564232150e3512cc1d166d67badb718edb836707/src/tables.c#L5862-L5868)
- [Greater-vault room selector](https://github.com/NickMcConnell/AngbandPlus/blob/564232150e3512cc1d166d67badb718edb836707/src/rooms.c#L6346-L6355)
- [Archive import](https://github.com/NickMcConnell/AngbandPlus/commit/564232150e3512cc1d166d67badb718edb836707)

Last verified December 19, 2026. QA draft #6628.
