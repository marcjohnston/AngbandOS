# Initial research conflict resolutions

Official Angband 4.2.6 takes precedence over legacy Wiki claims. These are research baselines, not verified AngbandOS behavior. Original sources remain unchanged.

| ID | Topic | Legacy source | Official source and locator | Resolution |
|---|---|---|---|---|
| C001 | Victory | AOS-0436 | ANG-0006 / Winning The Game | Prefer defeating Sauron at depth 99 and Morgoth at depth 100 over the fifty-quest victory description; verify actual AngbandOS quest system. |
| C002 | Ability scores | AOS-0061, AOS-0067 | ANG-0005 / Stats | Prefer five-stat baseline; do not assume Charisma is absent from AngbandOS. Verify configuration. |
| C003 | Stat generation | AOS-0061 | ANG-0005 / Stat rollers | Prefer point allocation or standard random roller over shuffled fixed starting scores. |
| C004 | Stat limits | AOS-0061 | ANG-0005 / Stats | Prefer official 18/100 permanent improvement baseline over legacy innate/actual numerical limits; verify representation. |
| C005 | Default command repeats | AOS-0602, AOS-0649 | ANG-0008 / Command Counts | Prefer official expanded list of repeatable commands including device use and equipment activation. Defer UI coverage. |
| C006 | Death threshold | AOS-0531 | ANG-0006 / Upon Death and Dying | Preserve official exception for blackguards in baseline; verify whether applicable. |
| C007 | Winner retirement | AOS-0529 | ANG-0006 / Winning The Game | Prefer retirement description rather than character suicide terminology; verify command and scoring. |

## Other findings (not source conflicts)
- AOS-0357 and AOS-0355 contain the same race table in extracted text; classify as race material, not class material. Prefer ANG-0005 / Stat Bonus Tables and Ability Tables for vanilla baseline; derive actual catalog values from configuration.
- AOS-0630 agrees with ANG-0009 / Throwing and Missile Weapons regarding quivers. This is a potential implementation difference, not a disagreement between documents. Verify backpack ammunition handling.
- Combat calculations, ego items and key assignments require implementation verification; no specific source conflict is asserted without paired evidence.
- AOS-0067 and other legacy-only topics are retained for verification rather than silently discarded.

Status: seven identified conflicts resolved at research-baseline level. Full passage-level comparison of all eligible sources is outstanding; no assertion of exhaustive conflict coverage.
