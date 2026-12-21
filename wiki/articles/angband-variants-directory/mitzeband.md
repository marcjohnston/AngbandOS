# MITZEband

[Wiki QA draft](https://angbandos.skarstech.com/wiki-qa/?page_id=6818&preview=true)  
Source revision: `d4cad86bc1f6b19ee765096be1737d7c497a3cf7`

A small FrogComposband fork with its own build identity, rewritten monster dialogue, and a correction to artifact sensing.

## Origins and Release History

MITZEband is a small fork of FrogComposband. The repository’s default branch stops at a February 2021 build-related merge, but the 0.0.official branch has a separate MITZEband version declaration and additional changes. The repository is now named MITZEband-Old. The former MITZEband URL points to the same project, not a second variant.

The branch label is not proof of a packaged release. The comparison shows a modest fork centered on presentation and maintenance; it does not establish an overhaul of the parent game.

## Notable Differences

- Monster dialogue: Rewrites and adds several messages shown when named monsters die, while retaining FrogComposband’s underlying encounters.
- Artifact sensing: Corrects the floor-location check used during artifact sensing, so the test compares the item’s location rather than assigning to it.
- Build identity: Names the executable and source distribution MITZEband and records its own 0.0.official version.

## Sources

- [FrogComposband base compared with the 0.0.official branch](https://github.com/ThatGitMITZE/MITZEband-Old/compare/46db75f898189beeb49d64d735cc3a39e9a843e8...d4cad86bc1f6b19ee765096be1737d7c497a3cf7)
- [First February 2021 build branch merge](https://github.com/ThatGitMITZE/MITZEband-Old/commit/8bb2250b2054963d54844644362f192325783351)
- [Project credits](https://github.com/ThatGitMITZE/MITZEband-Old/blob/d4cad86bc1f6b19ee765096be1737d7c497a3cf7/lib/file/credits.txt)
- [Version declaration](https://github.com/ThatGitMITZE/MITZEband-Old/blob/d4cad86bc1f6b19ee765096be1737d7c497a3cf7/src/defines.h)
- [Monster messages](https://github.com/ThatGitMITZE/MITZEband-Old/blob/d4cad86bc1f6b19ee765096be1737d7c497a3cf7/lib/file/mondeath.txt)
- [Pinned artifact-sensing logic](https://github.com/ThatGitMITZE/MITZEband-Old/blob/d4cad86bc1f6b19ee765096be1737d7c497a3cf7/src/object1.c)
