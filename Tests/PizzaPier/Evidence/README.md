# Pizza Pier 1.1.0 verification

[See the expansion screenshots and results for Pizza Pier 1.2.0](Expansion/README.md).

[How to play](../README.md) · [Game files](../../../Assets/DotyArcade/Games/PizzaPier/) · [Cover and sound sources](../Art.md)

These results are for **Pizza Pier 1.1.0** on **Ayers Arcade 0.3.0**, Unity 6000.3.30f1. All users in the test captures were generated in disposable local storage. All gameplay on this page came from the controller walkthroughs. The synthetic layout gallery is excluded.

## From oven to carnival

| First sale and Hot wheels | First build |
| --- | --- |
| ![Poppy's order and the first spawned power-up](Hot-wheels.png) | ![Bigger tray selected with 24 coins](Plans.png) |
| **A delivery boat** | **Lighthouse festival** |
| ![Boat taking pizzas out to sea](Boat.png) | ![The bay is glowing](Festival.png) |
| **Balloon post** | **Fully upgraded pier** |
| ![Balloon delivery and the Air mail sticker](Balloon.png) | ![Ferris wheel, lighthouse and all 48 upgrades](Complete.png) |

| Keep your coins on timeout | Win the fourth medal |
| --- | --- |
| ![Timeout offers retry or return](Timeout.png) | ![Fourth race won](Regatta.png) |

## Playing together

| Illustrated controller guide | Tossing a pizza to the other chef |
| --- | --- |
| ![Pizza Pier controller guide](Xbox-guide.png) | ![Player 2 passes the order to Player 1](Pass.png) |
| **Second player joins the carnival** | **Earned trophies** |
| ![Two chefs at a completed pier](Night-shift.png) | ![Completed pier in the host Passport](Passport.png) |

## Results

- **Rules and saves** passed [29,942 checks](rules.txt). The suite buys all 48 levels and wins all four medals from an empty kitchen in solo and paired games. Co-op runs use 30, 59 and 120 input frames per simulated second. Those are logic tests. The suite also checks the four player seats, Guest, rejected and newer saves, all six earlier-format fixtures, fast taps, bad input, interruptions, active routes and achievement attribution.
- **Game and host integration** passed the normal Arcade suite. A second, clean assembly used only the game folder, its .meta file and the tests on top of Arcade `fc19805`. Both rebuilt catalogs and the scene list matched byte for byte. [The clean assembly](integration.txt) passed the rules again, plus 30 save scenarios, 290 family feature checks, 149 seat and input checks and the rest of the host suite.
- **Mac development player** passed [module](mac-module.txt), [smoke](mac-smoke.txt), [family](mac-family.txt) and [couch](mac-couch.txt). Both [the exact preview copy](preview.txt) and [the Mac shortcut](shortcut.txt) passed the standard module run. The normal and preview builds both reported zero Unity warnings. The handoff app was rebuilt from the clean host snapshot with just the preview desktop identity and the generated game registration. The additional walkthrough scripts are absent from that binary.
- **Private Mac preview** passed [two active chefs](two-chefs.txt), [a reminder during a race](family-race.txt), [ten round trips between games](handoff.txt) and [timeout, retry and all four medals](races.txt). Tests used virtual gamepads. They compare the original helper payload byte for byte, replace either controller, verify separate activity and Passport records, check the audio listener and camera, and look for retained game objects.
- **Full Mac playthrough** [started from an empty profile](boardwalk.txt). The first victory came after 161 chef deliveries, 14 picnics and four boats. The same pier reopened and reached all 48 upgrades and four medals, with 1,064 pizzas, 287 gelatos, 21 balloon flights and 43 collected boosts. A second chef joined the completed pier. Changing music and motion in pause left the kitchen intact. The final solo resume retained all 48 levels. The first late-join test attempted a button press before the new controller was seen at rest. Waiting for neutral input in the test fixed that step without changes to the game or input router.
- **Mac performance** on the 1,440 × 810 development player, without video capture, averaged 59.2 fps on the first 7,563 frames and 32.9 fps on the next 15,959 frames. The expanded pier had a 75.3 ms 95th-percentile interval and 4,828 frames over 33 ms. Both sections include screenshots and gameplay menus. The later average conceals slower periods. See the [frame summaries and milestones](boardwalk.txt).
- **Windows** built the 64-bit development player with zero Unity warnings. Package inspection found the expected game and view pairs and scenes. All eight Windows icon sizes passed. No Windows machine was used for gameplay.
- **Apple TV Simulator** passed [solo](sim-module.txt) and [couch](sim-couch.txt) on a private 1080p Apple TV 4K second-generation simulator running tvOS 27.2. The arm64 simulator export was build 13, with cloud disabled and no personal signing. Unity emitted two early launch PNG notices. Pixel verification passed both launch images, all three icon stacks and four shelf images. Xcode compiled the project and the installed simulator player passed the walkthroughs. The first simulator set under Documents failed to boot, so the successful set used a fresh private local temporary folder. Both sets were left shut down.
- **Original audio** passed the [source and repeat render checks](audio.txt) for the complete 32-bar loop and nine effects. The game relies on Arcade for volume and pause.

No physical Apple TV, real controllers, timed TV acceptance run, live cloud, account data, signed distribution or household install was used. Desktop performance does not establish Apple TV performance.

| Simulator resume | Simulator shared kitchen |
| --- | --- |
| ![Simulated Apple TV showing the original tray after resume](Sim-resume.png) | ![Two chefs in the 1080p Apple TV simulator](Sim-pair.png) |

## Mac timing

A six-pass [windowed layout comparison](profile-window.txt) alternated the opening kitchen and the carnival within one process. These were synthetic fixtures, separate from the earned campaign. Both layouts began to slow, including the nearly empty pier. The [preview timing probe](../PizzaFrameProbe.cs.txt) found that 95% of the measured intervals from early Update to Unity's end-of-frame callback took at most 3 ms on the new pier and 4 ms at the carnival. Most long intervals were between the callback and the next Update. These are wall-clock measurements, including host work. They do not measure GPU time or TV performance.

With `-NSAppSleepDisabled YES` on the launch command for [another six-pass comparison](profile-active.txt), the same two layouts ran at 59.6–59.7 fps. Both passes used a normal Mac player window. Those results describe the tested runs. They do not isolate the operating system's exact scheduling policy. An experimental headless run could not capture a Unity screenshot and is excluded from the results.

The [second windowed comparison](profile-repeat.txt) ran at 59.6–59.8 fps even without the launch option. The [repeat with the launch option](profile-active-repeat.txt) measured 59.6–59.7 fps. The earlier slowdown was intermittent. The test ran each layout for at least 21 seconds at a time while the window stayed focused.

A [second full playthrough using the launch option](boardwalk-active.txt) reached the lighthouse in 2 minutes 8 seconds at 58.9 fps and completed the Boardwalk section in 6 minutes 57 seconds at 59.0 fps. Both sections had a 17.5 ms 95th-percentile frame interval. The kitchen finished with 1,046 chef pizzas, 45 boosts, 299 gelatos, 18 balloon flights, four medals and 48 upgrades. It then reopened with two chefs, returned to solo and kept the completed pier. The short two-chef segment with recording averaged 46.7 fps. A [separate co-op run](coop-active.txt) with the launch option and no clip recording averaged 58.2 fps over 589 paired frames. The two runs used different kitchens.

## Reproduce from the game checkout

Use a dedicated checkout with its own Library, Logs, Builds and temporary profiles. Run the commands below from the assembled Arcade project. Its `docs/NEW-GAME-WINDOW.md` covers host integration and device restrictions.

```sh
python3 Scripts/arcade.py generate
python3 Scripts/arcade.py check
dotnet run --disable-build-servers --property:UseSharedCompilation=false --project Tests/PizzaPier --configuration Release
python3 Tests/PizzaPier/Audio/verify.py --rerender
python3 Scripts/arcade.py test
python3 Scripts/arcade.py validate
python3 Scripts/arcade.py mac
python3 Scripts/arcade.py player module --id pizza-pier
python3 Scripts/arcade.py player smoke
python3 Scripts/arcade.py player family --id pizza-pier
python3 Scripts/arcade.py player couch --id pizza-pier
```

[The preview builder](../preview.py) uses a second, ignored Unity project with a distinct desktop storage identity. It verifies all 73 module files byte for byte. [The progression walkthrough](../Walkthrough.cs.txt) and [the two-controller walkthrough](../FamilyWalk.cs.txt) are attached to the disposable module trial in that second copy only. They never enter the game assembly in the standard Arcade checkout.

```sh
python3 Tests/PizzaPier/preview.py build
python3 Tests/PizzaPier/preview.py module
python3 Tests/PizzaPier/preview.py handoff
python3 Tests/PizzaPier/preview.py family
python3 Tests/PizzaPier/preview.py coop --clips
python3 Tests/PizzaPier/preview.py races
python3 Tests/PizzaPier/preview.py boardwalk
python3 Tests/PizzaPier/preview.py profile
python3 Tests/PizzaPier/preview.py profile --no-app-nap
python3 Tests/PizzaPier/preview.py coop --timing --no-app-nap
python3 Tests/PizzaPier/preview.py boardwalk --clips --timing --no-app-nap
```

On the original development Mac with the isolated handoff build installed, run `"Builds/PizzaPier-Preview/Play Pizza Pier.command" --check` to verify the separate handoff app with disposable players. The shortcut verifies the bundle identifier before launching it. That build includes the standard Arcade development checks only.

The boardwalk run uses the normal player checks with a longer timeout. The optional clips capture only the game framebuffer, never the desktop or microphone. [The reel editor](../reel.py) takes a passed boardwalk clip folder, a passed co-op clip folder and a new MP4 path. It uses FFmpeg to cut recorded frames against their presentation times, hold the first upgrade menu for one extra bar of music, and mix Quayside with the original effects at the corresponding gameplay events. No staged layouts enter the reel.

The gameplay video stayed on the development Mac. The local export decoded fully. It has 1,152 frames at 1280 × 720 and 30 fps in H.264 with BT.709 color. The picture and the 24 kHz AAC audio both run 38.4 seconds. The decoded audio peaked at −3.1 dBFS. It is an edited preview of the passed runs, with a 2.4-second hold on the first purchase.

```sh
python3 Scripts/arcade.py windows
python3 Scripts/player_check.py "Builds/Windows/Ayers Arcade_Data" --development
swift Scripts/Brand/Verify.swift "Builds/Windows/Ayers Arcade.exe"
python3 Scripts/arcade.py sim --number 13
python3 Scripts/apple.py compile --sim
```

The simulator runs used a separate CoreSimulator device set. Only that private device received the offline simulator product and the module and couch test arguments. Keep the default device set and other development windows' simulators separate.
