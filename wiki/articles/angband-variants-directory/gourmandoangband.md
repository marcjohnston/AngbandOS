# gourmandoAngband

**Status:** QA editorial draft · **Last checked:** 2026-12-19  
**Preview:** [gourmandoAngband](https://angbandos.skarstech.com/wiki-qa/?page_id=6111&preview=true)  
**Verified source revision:** `cf30135a79c42de971edce273693ca78838bd1aa`

| Field | Verified value | Evidence |
| --- | --- | --- |
| Author / last documented maintainer | dos350 | [Original project](https://github.com/dos350/gourmandoangband) |
| Current version | 0.0.1 (packaged build 0.0.1-10690-gcf30135a7) | [Official release](https://github.com/dos350/gourmandoangband/releases/tag/0.0.1-10690-gcf30135a7) |
| First public release | November 2, 2026 (earliest verified package) | [Release/date evidence](https://github.com/dos350/gourmandoangband/releases/tag/0.0.1-10690-gcf30135a7) |
| Last maintained | November 2, 2026 (verified source and package) | [Source and release](https://github.com/dos350/gourmandoangband) |
| Website | No separate site verified; official repository listed below. | Not applicable |
| Source repository | [https://github.com/dos350/gourmandoangband](https://github.com/dos350/gourmandoangband) | GitHub project |

An Angband 4.2.6 fork with a food-powered Gourmand class, a classic class roster and a reworked bestiary.

## Origins and Release History

dos350 based this game on vanilla Angband 4.2.6. The project calls 0.0.1 a rolling work in progress. The first retained release packages a Windows build, a macOS disk image and a tar archive. Earlier development commits do not establish the date people could first download a build.

## Notable Differences

- Food as a class resource - Gourmands digest food faster, take periodic damage when poorly fed, and shed their class’s speed penalty when fed or full. Food and mushrooms can grant experience; qualifying foods can also heal, hasten or remove a harmful effect.
- A different opening - The fork restores its classic class list apart from the new Gourmand and changes the default to random artifacts. A new diner, themed foods and equipment support the new class.
- A more demanding no-selling economy - The release notes lower the no-selling gold multiplier and cap ordinary gold drops, while increasing prices of some starting consumables.

## Sources

- [First archived release and platform assets](https://github.com/dos350/gourmandoangband/releases/tag/0.0.1-10690-gcf30135a7)
- [Developer’s baseline and release changes](https://github.com/dos350/gourmandoangband/blob/cf30135a79c42de971edce273693ca78838bd1aa/changes.txt)
- [Pinned Gourmand class notes](https://github.com/dos350/gourmandoangband/blob/cf30135a79c42de971edce273693ca78838bd1aa/GOURMAND.md)
- [Food bonuses in the release code](https://github.com/dos350/gourmandoangband/blob/cf30135a79c42de971edce273693ca78838bd1aa/src/cmd-obj.c#L404-L439)
