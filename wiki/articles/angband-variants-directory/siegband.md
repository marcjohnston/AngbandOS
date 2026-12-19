# Siegband

[Wiki QA draft](https://angbandos.skarstech.com/wiki-qa/?page_id=6801&preview=true)  
Source revision: `6723d08bed172db3ecc1d9e5fb99a069bf2f0d68`  
Verified: December 19, 2026

A FrogComposband fork that adds the playable Hyperborean, reports pet experience, and experiments with character subraces.

## Origins and release history

Siegband’s first verified gameplay commit is dated October 2, 2023 and builds directly on a FrogComposband source revision. The repository continued development into 2026. A separately packaged release has not been verified.

## Notable differences

- Hyperborean characters: The new playable race has its own character creation entry, level-based speed gains and resistances, and access to a demigod talent.
- Pet advancement: When a friendly or pet monster earns experience, the game can display its total and how much remains before it evolves.
- Experimental character subraces: Later source adds Astartes chapter choices. Some descriptions are explicitly placeholders, so the code does not establish a finished set of chapter-specific rules.

## Sources

- [First Siegband gameplay changes](https://github.com/sigkaiser/siegband/commit/3b7cd6c1f9a37ff5d6e3a68be573a623a86d70a6)
- [Hyperborean implementation](https://github.com/sigkaiser/siegband/blob/6723d08bed172db3ecc1d9e5fb99a069bf2f0d68/src/hyperborean.c)
- [Chapter subrace change](https://github.com/sigkaiser/siegband/commit/3c3c71754dd3ee1f4d978f673e9df9cb3561aaa6)
- [Upstream FrogComposband source baseline](https://github.com/sulkasormi/frogcomposband/commit/3d28f6b1d28a0246a1c4923414455eb669ea34b8)
- [Latest verified revision](https://github.com/sigkaiser/siegband/commit/6723d08bed172db3ecc1d9e5fb99a069bf2f0d68)
