# Phase 1I corpus verification closeout

The verification pass is complete and stops before Phase 1J. **111 of 112** destinations have verified core claims; one has a documented editorial disposition pending. Every destination has a recorded result. Verified means there is evidence for the core claim, not exhaustive playtesting or publication readiness.

| Destination group | Core verified | Editorial hold |
| --- | ---: | ---: |
| Getting Started with Angband | 5 | 0 |
| AngbandOS Web | 9 | 0 |
| Game Reference | 68 | 0 |
| Angband Catalog | 29 | 1 |
| **Total** | **111** | **1** |

- **Vanilla coverage:** Getting Started with Angband and the Angband Catalog use official native Angband 4.2.6 sources, pinned at `f3082213b73f3e463e3d0d60bff4b00462beae6e`. Keep Getting Started concrete and readable for a first-time player with no RPG background. Its survival evidence includes [actual rest and controlled lantern-refueling trials](implementation-verification-37.md).
- **AngbandOS coverage:** AngbandOS Web and Game Reference use versioned AngbandOS evidence. The [active save/restore test](implementation-verification-39.md) verifies a matching local build, not deployed Web persistence or compatibility with older saves. The ledger identifies other static-only or bounded checks individually.
- **Editorial handoff:** The native Catalog **Gods** destination remains in place. Native evidence supports divine-magic and lore references, not an interactive deity roster. Choose a lore-only cross-reference or a scope note later; no decision was made in this pass.
- **Mechanics handoff:** Keep shooting and throwing distinct. Review any formulas one at a time, and do not turn a shared implementation helper into an approved shared formula or a published formula collection. Potential implementation discrepancies are recorded as verified component behavior or unconfirmed risks, as appropriate, in the numbered reports.

## Corpus and evidence

- [Verification ledger](implementation-verification-ledger.json) and [decision queue](decision-queue.json)
- [Original workbook](AngbandOS-Wiki-Research.xlsx), [source matrix](../matrices/source-matrix.json), and [bibliography](bibliography.md)
- [Coverage gaps](content-coverage.md), [unmapped passages](unmapped-content.md), [obsolete material](obsolete-content.md), and [conflicts](conflicting-content.md)
- [History of Angband and Variants cross-reference](history-variants-cross-reference.md): supplemental destinations are separate from the 112 gameplay ledger rows. The variants tree is not part of this corpus handoff.

Research artifacts only. No game code, article drafts, TOC, variants tree, or WordPress changes were made in this phase.
