# Ormeq

[Wiki QA draft](https://angbandos.skarstech.com/wiki-qa/?page_id=6767&preview=true)  
Source revision: `f26f77bdc71203302fbeca5da780f8fea9a2047b`  
Verified: December 19, 2026

A FrogComposband fork with an original setting shared with Ammerow, an SDL3 interface, a persistent quest journal, and a panel that explains combat results.

## Origins and release history

Ormeq places FrogComposband’s character and dungeon systems in a fictional country assembled from places taken from other worlds. It shares that setting with Ammerow: Lands Beyond, but it is a separate project based on FrogComposband. The creator announced Ormeq on October 21, 2026; the accessible source history and first Windows release notes agree on the published line.

The source distinguishes the playable distribution from the source checkout: packaged art and audio do not all live in the public repository. The original binary download link was not independently verified in this check.

## Notable differences

- Quest journal and new setting: The journal records actual quest rewards and known failure reasons, and keeps those records across saves. Revised dialogue, place names, and descriptions connect the quests to Ormeq’s own setting.
- The Reckoner: The optional panel and recent history explain recorded combat and other resolved effects. Reviewing a result does not reroll it, reveal hidden information, or spend a turn.
- SDL3 presentation: The project offers ASCII, hybrid, and full-tile modes with glyph fallbacks. Mouse and keyboard navigation, resizable windows, zoom and independent sound controls are part of the documented release.

## Sources

- [Creator’s October 21 release announcement](https://www.reddit.com/r/roguelikes/comments/1x1msio/ammerow_lands_beyond_a_free_angband_fork_with/)
- [Initial public source snapshot](https://github.com/DonLos1776/Ormeq/commit/88daa67bacec602810b1e60ac98ef05e17792076)
- [0.1.0 release notes](https://github.com/DonLos1776/Ormeq/blob/f26f77bdc71203302fbeca5da780f8fea9a2047b/RELEASE_NOTES.md)
- [Official play guide at the source revision](https://github.com/DonLos1776/Ormeq/blob/f26f77bdc71203302fbeca5da780f8fea9a2047b/PLAYING.md)
- [Ormeq quest source record](https://github.com/DonLos1776/Ormeq/blob/f26f77bdc71203302fbeca5da780f8fea9a2047b/lib/edit/q_ormeq.txt)
