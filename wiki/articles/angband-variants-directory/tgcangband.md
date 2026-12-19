# TGCAngband

An experimental Angband source fork that implemented new status effects and mage spells while exploring a Legend-inspired class system.

- **Author:** danaris (fork repository); Angband contributors (base game)
- **Current Maintainer:** No active fork maintainer verified
- **Current Version:** May 2015 development source snapshot (no numbered fork release verified)
- **First Release:** Unknown; development notes date to April 2013
- **Last Maintained:** May 2015 (latest verified activity on the inspected master branch)
- **Repository:** https://github.com/danaris/tgcangband

## Origins and Release History

The public repository and macOS project use the name TGCAngband. The repository also contains a design document called LegendBand, which is why the project can turn up under that name. The document describes proposed class features; the source tree is a better guide to what was actually implemented.

The developer committed design notes in April 2013 and added an Xcode project that spring. The inspected master snapshot from May 2015 still merges upstream Angband work and contains fork-specific changes. No independent release number, packaged public release, or successful modern build was verified.

## Notable Differences

- Entanglement: The fork adds an Entangled status to the player display and blocks ordinary walking while it is active. This is implemented code, not just a proposed effect in the design notes.
- Dazzle Monsters: An added mage spell applies two effects to monsters in sight, reducing their chance to hit and the damage they can deal. The spell record and the two monster-status handlers are present in the archived source.

## Sources

- [Original repository](https://github.com/danaris/tgcangband)
- [April 2013 design-notes commit](https://github.com/danaris/tgcangband/commit/3febe4c58d6502221f4b76ff987e90e64793dd03)
- [September 2014 status-effect changes](https://github.com/danaris/tgcangband/commit/2c3cff0c33ca39508a8671dd408b0e1daaac03ef)
- [May 2015 source snapshot](https://github.com/danaris/tgcangband/tree/2bc6e46ccc0fda5e310ff7ab6fa2ca34708c74f8)
- [TGCAngband app target](https://github.com/danaris/tgcangband/blob/2bc6e46ccc0fda5e310ff7ab6fa2ca34708c74f8/TGCAngband/TGCAngband.xcodeproj/project.pbxproj#L2838-L2865)
- [Entangled walking check](https://github.com/danaris/tgcangband/blob/2bc6e46ccc0fda5e310ff7ab6fa2ca34708c74f8/src/cmd-cave.c#L1175-L1181)
- [Dazzle Monsters spell data](https://github.com/danaris/tgcangband/blob/2bc6e46ccc0fda5e310ff7ab6fa2ca34708c74f8/lib/edit/class.txt#L166-L179)
- [Monster hit and damage adjustment handlers](https://github.com/danaris/tgcangband/blob/2bc6e46ccc0fda5e310ff7ab6fa2ca34708c74f8/src/project-mon.c#L763-L772)

Last substantive update: December 19, 2026. QA draft #6588.
