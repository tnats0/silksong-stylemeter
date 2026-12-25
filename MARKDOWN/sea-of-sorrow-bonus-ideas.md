# Sea of Sorrow bonus ideas

Sixty fan-made bonus concepts for a possible Sea of Sorrow expansion to Stylemeter. Names, triggers, and base points
are proposals, not official game content or a commitment to implement them. Point values are drafts; tune them against
the existing scoring rules and multipliers.

The ideas build on the [existing bonus catalog](../docs/BONUSES.md) without simply repeating its generic kill,
multikill, fishing, or boss-win rewards. The official [Team Cherry announcement](https://store.steampowered.com/news/app/1030300/view/1851729137119766)
describes the forgotten sea, islands, raiders, new crest and tools, quests, characters, enemies, and bosses. Official
[patch notes](https://store.steampowered.com/news/app/1030300/view/1851729137128435) also refer to Linecaster catches
and reelbugs. For more detailed gameplay hooks, I consulted independent guides to the
[tools](https://silksongseaofsorrow.wiki/guides/sea-of-sorrow-tools),
[fishing](https://silksongseaofsorrow.wiki/guides/sea-of-sorrow-fishing),
[Seafarer Crest](https://silksongseaofsorrow.wiki/guides/sea-of-sorrow-crests), and
[bosses](https://silksongseaofsorrow.wiki/guides/sea-of-sorrow-bosses). The guides are not official; verify details
and event hooks against the game before implementation.

Implemented in Stylemeter: #1, #6, and #9 use installed-game map-zone identifiers; #25 uses the game's Deep Pearl
recharge counter and hit event. The other ideas remain proposals until their required triggers can be identified
reliably in-game.

## Island and raider encounters

| # | Bonus | Base points | How to earn it |
|---:|---|---:|---|
| 1 | ISLAND CIRCUIT | 80 | During one combo, score in three different Sea of Sorrow regions |
| 2 | FORT GATECRASHER | 80 | Open a hidden route in a fort while enemies are active, then kill a guard before leaving |
| 3 | RAIDERS' DUE | 80 | Interrupt a raider's telegraphed attack and hit that raider during its recovery |
| 4 | BOARDING PARTY | 100 | One attack hits three raiders gathered in the same encounter |
| 5 | SALT-SLICK ESCAPE | 60 | Cross a salt hazard without taking damage, then score before leaving the area |
| 6 | SHORE TO SHADOW | 100 | Score once on an island and once in an undersea region during one combo |
| 7 | NO SAFE HARBOUR | 150 | Clear every wave of a raider encounter without taking a hit |
| 8 | TREASURE UNDER FIRE | 100 | Find a Trextant-marked cache while enemies are active, then defeat one before leaving |
| 9 | ISLAND AMBUSH | 50 | Hit the first enemy in a newly entered island area within 2 s |
| 10 | THE LONG WAY ROUND | 100 | Reveal a hidden passage, cross into the next room, and score there without taking a hit |

## Fishing and reelbugs

| # | Bonus | Base points | How to earn it |
|---:|---|---:|---|
| 11 | FIRST BITE | 30 | Catch your first reelbug with the Linecaster |
| 12 | HEAVY TUG | 50 | React to a strong Linecaster bite and land the catch before it escapes |
| 13 | REELBUG ROLL CALL | 80 | Catch three different reelbug species before resting |
| 14 | FULL NET | 150 | Add ten previously uncaught species to the Linecaster Net in one expedition |
| 15 | DEEP-WATER SPECIMEN | 80 | Catch a reelbug in the deepest fishing area of Drowned Depths |
| 16 | LIFEBLOOD LURE | 100 | Catch a Lifeblood reelbug with the Lifeblood Lure |
| 17 | HOT CATCH | 80 | Catch a lava-dwelling reelbug with the Lava Lure |
| 18 | BOATBUG'S BEST | 100 | Reach 50 points in Boatbug's Flinnskipper score |
| 19 | ANGLER'S LEDGER | 200 | Complete the 60-species reelbug catalogue |
| 20 | CAST AGAIN | 40 | Miss a bite, cast again, and land a catch at the same spot |

## Sea tools

| # | Bonus | Base points | How to earn it |
|---:|---|---:|---|
| 21 | SALTPILLO SALVO | 100 | One Saltpillo explosion hits three enemies |
| 22 | BRINE LEFT BEHIND | 60 | Saltpillo's lingering salt damages an enemy after the initial blast |
| 23 | SALT-CURED STRIKE | 80 | Kill with a charged Needle Strike empowered by Salt Satchel |
| 24 | PEARL GUARD | 100 | Deep Pearl blocks a hit, then you defeat the attacker before it can hit again |
| 25 | SEVENFOLD SHELL | 120 | Recharge Deep Pearl with seven enemy hits without taking damage in between |
| 26 | TREXTANT TRIANGULATED | 60 | Follow the Trextant to a hidden item and collect it |
| 27 | FIVE-TOOL FLOTILLA | 200 | Use all five Sea of Sorrow tools before the next bench |
| 28 | SALT AND STEEL | 100 | Hit an enemy with Saltpillo, then finish it with a Salt Satchel-empowered strike |
| 29 | SHIELDED CATCH | 80 | Land a Linecaster catch while Deep Pearl's shield is still charged |
| 30 | FINDERS KEEPERS | 80 | Use Trextant to find a hidden breakable passage and collect what it conceals |

## Seafarer Crest, quests, and exploration

| # | Bonus | Base points | How to earn it |
|---:|---|---:|---|
| 31 | SEAFARER'S GRIP | 60 | Grapple two different enemies with the Seafarer Crest without landing |
| 32 | REND AND SEND | 100 | Use the Seafarer Crest's rend to knock an enemy into a hazard and kill it |
| 33 | HIGH-TIDE SKEWER | 80 | Grapple an enemy from below, then follow with a hit before landing |
| 34 | SECOND SLASH, SECOND CHANCE | 100 | Rend away from a boss attack, then hit the boss during its recovery |
| 35 | CREST THE WAVES | 100 | With the Seafarer Crest, grapple three enemies in one combo without taking contact damage |
| 36 | EVOLVED EDGE | 120 | With the evolved Seafarer Crest, kill using its rend follow-up |
| 37 | CHAPEL TO BAY | 80 | Find the Chapel of the Seafarer and score in Pharloom Bay before resting |
| 38 | REELER'S RIGHT HAND | 100 | Complete a Reeler's Rite objective and catch another new species before turning in |
| 39 | FARE PLAY | 60 | Travel by ferry to a new island and score before returning to the departure point |
| 40 | SALTY SHELL SHARK | 100 | Win a game at The Salty Shell without using all 15 shakes |

## Boss encounters

| # | Bonus | Base points | How to earn it |
|---:|---|---:|---|
| 41 | CANNONBALL BALLET | 120 | Dodge three falling cannonballs in Captain Blueblood's rematch, then hit him before the next volley |
| 42 | BLUEBLOOD'S SECOND BELL | 200 | Beat both Captain Blueblood encounters without taking a hit |
| 43 | LODESTONE'S DEBT | 100 | Parry three different Dreadclaw attacks in one fight |
| 44 | BULB-BREAKER | 120 | Pogo across three exploding bulbs and hit Plasmalax's exposed head before they burst |
| 45 | BREACH PUNISHER | 100 | Hit Plasmalax's exposed head during its recovery after breaching |
| 46 | PILLAR-TO-PILLAR | 150 | Hit Abersham in three successive arena phases without taking damage |
| 47 | SHATTER THE DEEP | 150 | Break Plasmidia's shield before she can complete a heal |
| 48 | LURE'S LAST CAST | 200 | Defeat Plasmidia without taking a hit after triggering the encounter with the Lifeblood Lure |
| 49 | PEARL-PERFECT | 200 | Beat a Sea of Sorrow boss without Deep Pearl's shield being broken |
| 50 | FIVE FIGHTS, ONE VOYAGE | 300 | Defeat all five Sea of Sorrow bosses without resting between fights |

## Cannonball encounters

These are additional speculative ideas inspired by cannonball hazards and encounters. Verify that each interaction is
possible in-game before implementing its scoring rule.

| # | Bonus | Base points | How to earn it |
|---:|---|---:|---|
| 51 | CANNONBALL PINBALL | 100 | Let one cannonball ricochet off two surfaces before it hits an enemy |
| 52 | RETURN TO SENDER | 120 | Deflect a cannonball into the raider or boss that fired it |
| 53 | BROADSIDE | 120 | Hit two enemies with the same cannonball before it leaves the arena |
| 54 | SALVO SURVIVOR | 150 | Evade a complete cannonball volley without taking a hit |
| 55 | THREAD THE CANNON | 80 | Dodge a cannonball at close range, then hit its shooter within 2 s |
| 56 | IRON POGO | 100 | Pogo off a falling cannonball and hit an enemy before landing |
| 57 | WRECKING BALL | 100 | Use a cannonball to break a hidden passage while enemies are active |
| 58 | CANNONBALL BULLSEYE | 80 | Hit an enemy with a cannonball that has not touched terrain |
| 59 | SHOT THROUGH THE DECK | 120 | Kill an enemy with a cannonball while airborne |
| 60 | FIVE-BELL BARRAGE | 200 | Evade five cannonballs, then hit the boss before its next volley |
