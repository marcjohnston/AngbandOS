# Phase 1I: Native Angband novice walkthrough checks

Pinned native Angband 4.2.6 (`f3082213b73f3e463e3d0d60bff4b00462beae6e`). These are verification findings, not authored chapters. The intended reader is new to both Angband and RPGs.

## Runtime evidence

Built the upstream source with the headless test front end and no curses or Borg build dependency. Executed the four official birth fixture inputs in new disposable per-test user/save/score/panic/archive directories, comparing actual output with the pinned expected fixtures. Four of four passed. The ordinary upstream shell runner initially pointed at the sandbox’s unwritable default user directory; explicit directory flags corrected the environment, not the game. No upstream source changes or user game files were required. This does not substitute for testing visual presentation, shop and dungeon travel, or beating the game.

## Quick Start

Built the pinned native release with the test front end. Ran the upstream Dwarf Priest, Human Warrior, new-game-0 and new-game-1 fixtures. All stdout matched upstream expected output. The new-game fixtures send input through the birth screens, but this does not validate presentation, graphical tiles, or browser behavior.

Evidence: [test front-end commands](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/main-test.c#L121-L131), [Human Warrior fixture](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/tests/birth/Hu-Wa/input#L1-L5), [Dwarf Priest fixture](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/tests/birth/Dw-Pa/input#L1-L5), [key-driven birth fixture](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/tests/birth/new-game-0/input#L1-L12), [alternate key-driven fixture](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/tests/birth/new-game-1/input#L1-L14).

Next: Validate the actual first-session display and controls in a supported interactive native client.

## Preparing for Your Adventure

The default-kit Warrior configuration includes food, wooden torches, a potion of Berserk Strength, a dagger, body armor and Word of Recall unless that birth option excludes it. Starter data and the auto-wield loop support a concrete novice example; quantities with ranges are not fixed. A wooden torch consumes itself when exhausted; a refillable lantern uses compatible fuel.

Evidence: [Warrior starting gear](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/class.txt#L136-L158), [outfit and equip](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/player-birth.c#L605-L666), [fuel decay and warning](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/player-util.c#L682-L731), [refill checks](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/cmd-obj.c#L1071-L1099).

Next: Check first shop and initial equipment screen in a live native build. Do not promise uniform shop stock.

## Exploration and Progression

Moving into a non-camouflaged monster attacks instead of moving into that space. Death of a monster through the checked player path grants experience. Character level follows experience thresholds independent of the floor number. The path also records maximum level and may restore drained stats on advancement.

Evidence: [native movement/contact](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/cmd-cave.c#L1058-L1090), [experience from a kill](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/mon-util.c#L1084-L1108), [level thresholds and XP gain/loss](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/player.c#L229-L285).

Next: Run an interactive descent, an early fight and return-up-stair check; source confirms the general progression rules, not a prescribed dungeon route.

## Survival and Strategy

The native Cure Light Wounds potion has healing plus blindness, cut and confusion effects. Phase Door is a short-range teleport effect, unlike delayed Word of Recall. Teleport can be blocked under some conditions; neither scroll is a universal escape. Hunger makes characters less effective and can lead to fainting and damage.

Evidence: [Cure Light Wounds](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/object.txt#L3120-L3137), [Phase Door](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/object.txt#L2535-L2545), [Word of Recall](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/lib/gamedata/object.txt#L2824-L2833), [teleport constraints](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/effect-handler-general.c#L2506-L2560), [digestion and starvation](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/game-world.c#L655-L714), [hunger penalties](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/player-calcs.c#L2094-L2116).

Next: Validate these techniques in an interactive game before treating an exact action sequence or message as observed.

## Winning the Game

After the final fixed quest, the winner state is set before retirement. The retirement prompt differs for winners and characters who have not won. The score logic rejects some states, including non-winning retirement, so do not promise every retired character appears on the high score list.

Evidence: [winner state](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/player-quest.c#L241-L257), [retirement confirmation](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/ui-command.c#L160-L186), [score eligibility](https://github.com/angband/angband/blob/f3082213b73f3e463e3d0d60bff4b00462beae6e/src/score.c#L256-L288).

Next: Core win/retire behavior is verified statically; no full game completion was played through.

No article, game code, TOC or WordPress content changed. The evidence belongs to vanilla Angband only, not the AngbandOS Web client or configured game.
