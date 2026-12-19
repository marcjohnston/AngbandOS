# Rhengband

[Wiki QA draft](https://angbandos.skarstech.com/wiki-qa/?page_id=6785&preview=true)  
Source revision: `0545c21436ebf8a80200590a26e09e94d470ff12`  
Verified: December 19, 2026

A Hengband fork by EpicMan with optional no-selling rules, walkover item identification, and player experience from pet kills.

## Origins and release history

Rhengband is EpicMan’s gameplay fork of Hengband. Its first fork-specific commit is dated September 7, 2025, and the name Rhengband appears in a September 8 commit. It later rebased on Hengband 3.0.2 Beta 7. The public repository is verified; a distinct packaged release and its date are not.

## Notable differences

- No selling: A character-creation option disallows selling items to shops. The December 6 revision sets its compensating gold-drop multiplier to two, rather than the three used in the initial implementation.
- Pet kills: Qualifying kills by pets can award part of their experience to the player.
- Item recognition and displays: The fork experimented with walking over objects to identify or assess them. Later changes include a configurable integer display for character stats without changing how those stats are stored or used.

## Sources

- [First fork-specific change](https://github.com/EpicMan/rhengband/commit/31e122bf7b20fbe0031160f6e374f69d3f5c2cd1)
- [Rhengband name recorded](https://github.com/EpicMan/rhengband/commit/0b1920c3a0e1870103838265eb2ff1ddd341890e)
- [Hengband comparison and development history](https://github.com/hengband/hengband/compare/develop...EpicMan:develop)
- [No-selling implementation](https://github.com/EpicMan/rhengband/commit/f6f2a1ea55d18999f5dac7d9f381e60a3402b365)
- [Current no-selling multiplier](https://github.com/EpicMan/rhengband/commit/0545c21436ebf8a80200590a26e09e94d470ff12)
- [Pet-kill experience change](https://github.com/EpicMan/rhengband/commit/9cad10437eb312da7be7da0cd18437748024124a)
- [Optional stat display](https://github.com/EpicMan/rhengband/commit/d85d2506e781c8d1dfabbec630e89ea5fefd3d49)
