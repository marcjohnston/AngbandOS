# JLE Patched Angband

Last checked: 2026-12-18. WordPress QA page 5266. Status: draft, linked in directory and sidebar.

- Author: Jonathan Ellis
- Maintenance: Unknown; historical patch incorporated into vanilla Angband
- Version: Patched Angband 2.9.3 (archived; no separate patch version verified)
- First release evidence: By November 2001; first standalone date unknown
- Last maintenance evidence: 2002-01-26 (author discussion; not a release date)
- Lineage: Vanilla Angband 2.9.3; official integration in the 2.9.4 alpha series and 3.0.0 stable
- Pinned source archive: b793e7303988a905297663ef2637cb38fa04efbd

Jonathan Ellis’s Angband 2.9.3 data overhaul changed what players could encounter and find. It was later folded into vanilla Angband.

The surviving build identifies itself as Angband 2.9.3 and credits Jonathan Ellis for the patch on its title screen. The game kept the 2.9.3 version number, so that number cannot date the patch itself. The contemporary FAQ describes a downloadable set of game data and help files, separate from the executable’s core mechanics.

The official release history places integration in the 2.9.4 alpha series beginning November 8, 2001. It reached a stable vanilla release in 3.0.0 on May 30, 2002. Ellis was still discussing the balance decisions in January 2002. Those dates show when the patch was in use; an earlier standalone debut has not been verified.

## Notable Differences

- New contents and balance - The patch changed which monsters, items and artifacts appeared, their rarity, and their abilities. The integrated release credit includes new layouts, monsters, ego items and the playable Kobold race.
- Clearer roles for priests and paladins - Ellis explained that his later 2.9.3 patch lowered priests’ maximum melee blows and removed several priest spells from the paladin roster. He wanted the two classes to play differently.
- A data patch, not a new engine - The original package was a way to play a substantially different version of 2.9.3. Do not attribute the separate GWAngband mage, rogue and ranger spell-list changes in vanilla 3.0.0 to this patch.

## Primary Evidence

- [Preserved startup screen and patch author](https://github.com/NickMcConnell/AngbandPlus/blob/b793e7303988a905297663ef2637cb38fa04efbd/lib/file/news.txt#L4-L16)
- [Unchanged base version identifier](https://github.com/NickMcConnell/AngbandPlus/blob/b793e7303988a905297663ef2637cb38fa04efbd/src/defines.h#L43-L53)
- [Official integration and feature history](https://rephial.org/release/3.0.0)
- [Jonathan Ellis on paladin and priest changes](https://groups.google.com/g/rec.games.roguelike.angband/c/7GP669Zsppw)
- [Contemporary shipped FAQ on the standalone patch](https://sources.debian.org/data/main/a/angband-doc/3.0.3.4/Help-Page/angfaq1.html#10c)
