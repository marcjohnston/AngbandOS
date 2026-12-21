# Angstband

[Wiki QA draft](https://angbandos.skarstech.com/wiki-qa/?page_id=6800&preview=true)  
Source revision: `5020798abdc18a9c4fcfd646579c56187da26878`  
Verified: December 19, 2026

An Angband 3.2.0 fork with animal character races, revised classes, and changes to starting equipment and shops.

## Origins and release history

The preserved Angstband source identifies itself as version 0.0.8. Its README still describes Angband 3.2.0, but its character data and game code differ from the original 3.2.0 tag. The August 2016 import includes a Windows executable. That establishes what the archive contains, not when the variant was first released.

## Notable differences

- Animal character races: Wolf, Cat, Fox, Ringtail, Hawk and Rabbit are playable choices, replacing many of the inherited humanoid race entries. Their ability bonuses and class restrictions are defined separately.
- Reworked class lineup: Archer and Oracle are added alongside familiar classes. Starting equipment changes for several classes, and stores carry a revised selection of stock.

## Sources

- [Archived source import](https://github.com/rtmf/angstband/commit/02c7108f3bddd98ecada7d0b3ef0c8b579be9783)
- [Angstband 0.0.8 version declaration](https://github.com/rtmf/angstband/blob/5020798abdc18a9c4fcfd646579c56187da26878/src/defines.h)
- [Playable races](https://github.com/rtmf/angstband/blob/5020798abdc18a9c4fcfd646579c56187da26878/lib/edit/p_race.txt)
- [Class rules and starting equipment](https://github.com/rtmf/angstband/blob/5020798abdc18a9c4fcfd646579c56187da26878/lib/edit/p_class.txt)
- [Shop stock definitions](https://github.com/rtmf/angstband/blob/5020798abdc18a9c4fcfd646579c56187da26878/lib/edit/store.txt)
- [Angband 3.2.0 comparison baseline](https://github.com/angband/angband/tree/6e81b4a3da6bd6ad63747ed792488c6d6a95ec4a)
