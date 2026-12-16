---
title: "AngbandOS Chronology"
slug: angbandos-chronology
last_updated: 2026-12-16
excerpt: "How a Cthangband fork became a browser-playable project with a separate rules engine and configurable game content."
featured_image: ../../../Images/wiki-angbandos-chronology-featured.png
featured_alt: "Three archival notebooks stacked in sequence"
---

# AngbandOS Chronology

AngbandOS began with Dean Anderson's Cthangband, not a fresh copy of vanilla Angband. The fork kept a playable roguelike as its starting point while changing how the game was put together. The dates below come from public records. A commit records work in the repository, not necessarily the day players received it.

## 2022–2023: From inherited game to separate clients

- **March 17, 2022.** An early README in the inherited history still described Cthangband and its Windows desktop client. It documents the starting code, not an AngbandOS launch date. [1]
- **November–December 2022.** By November 2 the README heading had changed to AngbandOS while the text still described Cthangband. A December 23 commit records work on making the web home screen more usable on mobile. [2], [3]
- **February 2023.** A February 1 change records work on character-class properties. The February 2 README describes a shared game core, a public web interface, and continued maintenance of the inherited Windows desktop interface. These records do not establish the exact date the web interface became public. [4], [5]

## 2026: Save data, replay, and game configuration

- **April 8.** The project changed how individual objects describe the data needed to save and restore them. The change was part of reworking the game engine's save system. [6]
- **June 8–22.** A June 8 project update described configuration through JSON or compiled GamePacks and discussed recording time-stamped keystrokes for replay. GitHub lists version 1.0.0 as published June 17. A June 22 commit still labeled web replay work in progress, so the release date alone does not establish which replay features had shipped. [7], [8], [9]
- **December 7.** A commit on configurable races records another concrete step toward defining game content separately from the engine. [10]

## Related Articles

- [The Vision for AngbandOS](the-vision-for-angbandos.md)
- [Origins of Angband](origins-of-angband.md)
- [Credits](credits.md)

## References

1. [Inherited Cthangband README, March 2022](https://github.com/marcjohnston/AngbandOS/blob/b019c12e4e88b9b08ce87d366ac8e82ee014243b/README.md)
2. [AngbandOS README heading, November 2022](https://github.com/marcjohnston/AngbandOS/blob/e7ed6f68bbe5fd7f0dd9eaca83870eee74cd2683/README.md)
3. [Mobile web work, December 2022](https://github.com/marcjohnston/AngbandOS/commit/e4145844baebcd3bbe9defcb9e3a6ed20ce80133)
4. [Character-class work, February 2023](https://github.com/marcjohnston/AngbandOS/commit/4edc791b023b0979e2837056f1ae93c80cd530cd)
5. [Core and client description, February 2023](https://github.com/marcjohnston/AngbandOS/blob/80baf53dba0476e570a455dca249b0d8960b0f2c/README.md)
6. [Save-state implementation change](https://github.com/marcjohnston/AngbandOS/commit/22098f1f1e7f6bd068b575e3c4bc6f9a4975ffec)
7. [AngbandOS project update, June 2026](https://angband.live/forums/forum/angband/development/258099-angbandos)
8. [AngbandOS v1.0.0 release](https://github.com/marcjohnston/AngbandOS/releases/tag/v1.0.0)
9. [Web replay work in progress](https://github.com/marcjohnston/AngbandOS/commit/c8d36183b3c9dad1ee2eab5c109bb6544d95a9a1)
10. [Configurable races implementation change](https://github.com/marcjohnston/AngbandOS/commit/af5822e0ecb781e95af3b284d41f683cc0e111c7)

[1]: https://github.com/marcjohnston/AngbandOS/blob/b019c12e4e88b9b08ce87d366ac8e82ee014243b/README.md
[2]: https://github.com/marcjohnston/AngbandOS/blob/e7ed6f68bbe5fd7f0dd9eaca83870eee74cd2683/README.md
[3]: https://github.com/marcjohnston/AngbandOS/commit/e4145844baebcd3bbe9defcb9e3a6ed20ce80133
[4]: https://github.com/marcjohnston/AngbandOS/commit/4edc791b023b0979e2837056f1ae93c80cd530cd
[5]: https://github.com/marcjohnston/AngbandOS/blob/80baf53dba0476e570a455dca249b0d8960b0f2c/README.md
[6]: https://github.com/marcjohnston/AngbandOS/commit/22098f1f1e7f6bd068b575e3c4bc6f9a4975ffec
[7]: https://angband.live/forums/forum/angband/development/258099-angbandos
[8]: https://github.com/marcjohnston/AngbandOS/releases/tag/v1.0.0
[9]: https://github.com/marcjohnston/AngbandOS/commit/c8d36183b3c9dad1ee2eab5c109bb6544d95a9a1
[10]: https://github.com/marcjohnston/AngbandOS/commit/af5822e0ecb781e95af3b284d41f683cc0e111c7

Last updated: December 16, 2026
