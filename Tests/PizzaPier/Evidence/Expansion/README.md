# Pizza Pier 1.2.0

[How to play](../../README.md) · [Game and save code](../../../../Assets/DotyArcade/Games/PizzaPier/) · [Arcade integration](../../Host-Integration.md) · [Previous verification](../README.md)

The expansion targets **Ayers Arcade 0.6.0** with Unity **6000.3.30f1**. These checks used local development builds, disposable profiles and virtual controllers. The Windows package was inspected offline. No physical controllers, TV hardware, simulator, live backups or family save slots were used for this version.

## At the pier

| First sale | Two consecutive purchases |
| --- | --- |
| ![A Hot wheels pickup after Poppy buys two pizzas](First-sale.png) | ![The second Surf shop upgrade with the same row still selected](Surf-upgrade.png) |
| **A patio for two** | **Bean starts work** |
| ![Poppy and a rabbit at the Surf patio](First-patio.jpg) | ![Bean hired at level one, with a running total of patio parties](Bean.png) |
| **Ten pizzas per chef** | **Skates at level eight** |
| ![A stack of ten pizzas on the fully upgraded tray](Ten-pizzas.png) | ![Max skates on the Crew tab](Skates.png) |
| **30 parties at Coco’s patio** | **834 pizzas sold by the crew** |
| ![Coco's table count and six pizzas per trip on the Staff tab](Staff-parties.png) | ![The Tip jar shows 834 staff pizzas and 45 extra coins per order](Staff-sales.png) |
| **Four directions open, button reminders hidden** | **All 112 upgrades in two-player free play** |
| ![The extended deck with goals, stock and active deliveries visible](Quiet-HUD.png) | ![Both chefs on the fully expanded pier](Night-shift.png) |

These are game frames from the [first expansions](expansion.txt) and the [full business run](boardwalk.txt). Each run used a new profile. The first patio image is a frame from the in-game recording. The Arcade displays stickers briefly over the stand when a player earns them.

The full run earned all **112 upgrades** and **four medals** from the starter kitchen. At the last purchase the chef had served **2,078 pizzas** and **824 gelatos**, collected **79 power-ups** and sent **47 balloon deliveries**. Staff had sold **834 more pizzas**. The four patios had served **134 parties**. The game reopened with **24 seats and five servers**. A second chef joined, settings changed during play and the owner resumed alone.

## Game and save checks

The [game suite](rules.txt) passed **115,374 checks**. The same results came from combining the independent game repository with a clean archive of the Arcade host. The [source and build comparison](builds.txt) covers the game folder, both generated catalogs, the scene list and the Mac preview. The [original soundtrack and effects](audio.txt) passed their audio checks.

- **Campaigns.** From an empty kitchen the [solo and paired runs](../../Expansion.cs) both bought all 112 upgrades with their earnings. Each completed the four races on the largest floor, earned 20 distinct awards, found all 20 discoveries and resumed in solo. A [separate pass between chefs](../../PairRules.cs) awarded Perfect pass to both. The [original carnival route](../../Boardwalk.cs) remains playable without any new purchase.
- **Floor and movement.** The suite exercised all 256 combinations of west, east, back and front rails. It checked corners, station spacing, power-up locations and saves. A side-by-side dash beat skating at each of the nine speeds from the starting shoes to level eight, with and without Hot wheels.
- **Hiring before the carnival.** The [early hiring test](../../Dining.cs) ran all 24 orders for opening the four patios in solo and again with a second chef. It used the original oven and two-pizza trays with no free money. The first server started after 77 to 175 simulated seconds of guided trips. The test closed the game and restored the save after every purchase, 576 times in all. All four servers finished a party each during a 90-second stretch without chef input.
- **Service.** The [dining checks](../../Dining.cs) cover 144 simulated five-minute shifts across four locations, three seating levels, three server levels and four cart states. Each cart level maintained or increased staff sales in those cases. Servers use separate supplies, preserve a chef's finished sale and checkpoint the first staff sale and each 24-pizza milestone. Sky toss picks the closest available table.
- **Migration.** The [12 fixtures](../../Fixtures/) come from the original PPR1 and PPR2 writers. [Tests](../../Legacy.cs) cover active trips, a pizza pass, old race menu rows, rewards, the 48-level pier, malformed payloads and rollback. PPR3 adds the new sites, staff and tickets. Its 668 bytes include both cooks and all 32 project levels.

## Mac and Arcade checks

| Test | What it verified |
| --- | --- |
| [Mac shortcut](shortcut.txt) | The packaged preview opened the correct game version, handled suspension and restored a saved order. |
| [Module](mac-module.txt) and [smoke](mac-smoke.txt) | Menu entry, assigned input, interrupted play, Guest, profile isolation, resume and cleanup. |
| [Family](mac-family.txt) | Controller guide, Save and switch player in both directions, Passport, favorites, activity and simulated parent reminders. |
| [Couch](mac-couch.txt) | Two virtual controllers, partner pause, loss, replacement, shared activity and a host-owned checkpoint. |
| [Pier](mac-pier.txt) | View and bumper controls, B to return after the first purchase, expired hints, Hot wheels and exact pause and resume. This used the updated shared walkthrough in a disposable copy. |
| [Full business run](boardwalk.txt) | First delivery through the lighthouse, all four race wins, the carnival, four expansions, all dining and business upgrades, the fireworks show and a return to free play. Verified the saved totals, party counts and solo to shared to solo transition. |
| [Expansion](expansion.txt) | Earned coins from a new save, bought two surf shop levels on the same row, expanded in all four directions, paused while shopping and reopened the saved menu after restarting the game. |
| [Two chefs](coop.txt) | Independent analog input, a pizza pass, controller replacement in each seat, a suspended shared game, separate Passport credit and a byte-identical helper save. |
| [Races](races.txt) | Let the timer run out, kept the earnings, retried, won all four medals and saved them. The medals remained after reopening the game. |
| [Player handoff](handoff.txt) | Ten round trips to another title and back with two independent saves and Guest. Checked cameras, audio, memory, controls and a delivery interrupted by suspension. |
| [Family game](family.txt) | A simulated parent reminder stopped the race and activity clocks. It resumed with the same goal. |
| [Layout gallery](gallery.txt) | Synthetic fixtures for all 36 menu choices, eight asymmetric layouts and every project's purchase with Reduced Motion off and on. Each pass bought 32 upgrades in one menu session with the clock frozen. |

| Xbox controls in Arcade | Dock timers at maximum size |
| --- | --- |
| ![The Arcade guide shows View, B, Start and both bumpers](Xbox.png) | ![Synthetic maximum-size pier with separate boat, flight and gelato labels](Dock-labels.png) |

The Arcade test suite on the reference host still assumes schema 2 in one Vault assertion. Its dedicated Pier walkthrough also expects an automatic return from the shop. The ordinary module, smoke, family and couch checks passed with the original host tests. The [complete suite](host.txt) and dedicated Pier walkthrough passed in a disposable copy with the [two test changes](../../Host-Integration.md). The shared host sources are outside this game handoff.

## Mac performance

The [focused comparison](profile.txt) alternated two synthetic saves in the same 1440 × 810 Mac development player with one virtual controller. Each interval ran guided orders for at least 21 seconds. Clip recording was off. The player stayed focused and used the shortcut’s App Nap option.

| Solo layout | Run 1 | Run 2 | Run 3 |
| --- | ---: | ---: | ---: |
| Starting deck | 59.8 fps | 59.8 fps | 59.5 fps |
| 112 upgrades, 24 patio seats, five servers | 59.5 fps | 59.5 fps | 59.7 fps |

In the separate [recorded campaign](boardwalk.txt) the carnival phase averaged 57.6 fps solo and the brief two-chef sample averaged 41.9 fps. The frame probe sampled active gameplay with capture enabled. Most of the recording ran in the background. These measurements concern the Mac development build. Performance on a physical TV or Windows PC remains unmeasured.

## Reproduce the checks

Use an isolated Arcade project with the game and its tests. Start with the checks below. Apply the [host test updates](../../Host-Integration.md) in a disposable checkout to run the entire host suite and `player pier` against this game version.

```sh
python3 Scripts/arcade.py generate
python3 Scripts/arcade.py check
dotnet run --project Tests/PizzaPier --configuration Release --disable-build-servers --property:UseSharedCompilation=false
python3 Tests/PizzaPier/Audio/verify.py
python3 Scripts/arcade.py validate
python3 Scripts/arcade.py mac
python3 Scripts/arcade.py player module --id pizza-pier
python3 Scripts/arcade.py player smoke
python3 Scripts/arcade.py player family --id pizza-pier
python3 Scripts/arcade.py player couch --id pizza-pier
```

The [preview runner](../../preview.py) makes a second Unity project with its own desktop identity. It verifies the game files before starting. The optional walkthroughs and clip recorder live in this test project. The playable Mac preview was built from the clean assembly with the separate desktop identity and without those extra scripts.

### Record a local Mac walkthrough

Run the preview commands one at a time. Each starts with disposable players and prints the location of its trial results. The Mac option disables App Nap for that process only. Allow time for the boardwalk run to earn the upgrades in real time.

```sh
python3 Tests/PizzaPier/preview.py build
python3 Tests/PizzaPier/preview.py expansion --clips --no-app-nap
python3 Tests/PizzaPier/preview.py boardwalk --timing --clips --no-app-nap
python3 Tests/PizzaPier/preview.py coop --timing --clips --no-app-nap
python3 Tests/PizzaPier/preview.py family --no-app-nap
python3 Tests/PizzaPier/preview.py handoff --no-app-nap
python3 Tests/PizzaPier/preview.py races --no-app-nap
python3 Tests/PizzaPier/preview.py gallery --no-app-nap
python3 Tests/PizzaPier/preview.py profile --no-app-nap
```

The [reel editor](../../reel.py) reads the recorded game frames, frame times and sound events. With FFmpeg on the path, pass the two completed trial directories in this order and choose new MP4 filenames.

```sh
python3 Tests/PizzaPier/reel.py --growth "$boardwalk" "$expansion" Artifacts/PizzaPier/Pizza-Pier-Expansion.mp4
python3 Tests/PizzaPier/reel.py --service "$boardwalk" "$expansion" Artifacts/PizzaPier/Pizza-Pier-Service.mp4
```

The 28.8-second reel cuts between the two runs. It follows the first delivery, two consecutive upgrades to the Surf shop, the Seal pool, a pickup, new seating, the first patio hire, both level-eight player upgrades and two-chef service on the completed pier. The 19.2-second service cut focuses on deliveries, power-ups and the two chefs on the finished pier. Both edits show only the game view and use the original Quayside music and game effects synchronized to the recorded actions. Both H.264 videos are 1280 × 720 at 30 fps with AAC sound. FFmpeg decoded each through the last frame. Repeating the growth edit produced an identical file. Video, builds, player data and trial working directories stay local.
