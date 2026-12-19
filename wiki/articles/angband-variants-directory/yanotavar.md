# Yanotavar

QA draft: [Yanotavar](https://angbandos.skarstech.com/wiki-qa/?page_id=6710&preview=true)  
Research checked: 2026-12-19  
Official code revision: Subversion r27  
Earliest archived build: r001, 2013-05-07  
Latest numbered archive package: r005, 2013-06-11

An SDL-focused Angband fork published in 2013, with a custom display layer, torch-lit walls and basic sound.

## Origins and release history

Yanotavar originated as a graphical fork of Angband. Hajo’s April 30, 2013 source import identifies Angband 3.4.1 as the base. The carried-over README says 3.4.0; the import’s explicit statement is the better evidence for ancestry.

The first numbered package in the project archive is r001, dated May 7, 2013. The archive ends at r005 on June 11, which is also the date of the last visible source revision, r27. The package and source revision numbers are separate. A more recent project-page timestamp is not evidence of a newer game build.

## Notable differences

- SDL display layer: The fork added its own display code and bitmap font drawing. Its source history also records torch-lit walls and a change to the on-screen Options button.
- Cursor and sound: The June 2013 revision improved how the display handled the cursor and added basic sound support. The project described its gameplay changes as limited; the surviving evidence supports a display-focused fork rather than a major redesign of Angband’s progression.

## Sources

- [First-party project summary](https://sourceforge.net/projects/yanotavar/)
- [Earliest numbered package (r001)](https://sourceforge.net/projects/yanotavar/files/r001/)
- [Latest numbered package in the archive (r005)](https://sourceforge.net/projects/yanotavar/files/r005/)
- [Source tree: original import and inherited README](https://sourceforge.net/p/yanotavar/code/HEAD/tree/yanovatar_source/trunk/)
- [Source tree: rendering and torch-lit wall changes](https://sourceforge.net/p/yanotavar/code/HEAD/tree/yanovatar_source/trunk/src/)
- [Source revision 27: cursor and sound](https://sourceforge.net/p/yanotavar/code/27/)
- [Creator profile: Hajo (h_malthaner)](https://sourceforge.net/u/h_malthaner/profile/)

**Verification boundary:** The author's history, package timestamps, source tree and revision were checked; archive binaries were not launched. No more recent build or active maintainer was verified.
