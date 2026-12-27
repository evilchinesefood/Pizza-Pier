# Pizza Pier

Run a seaside pizzeria with Miso the cat. Deliver the first order, build a bigger tray and hire a crew. You can finish the carnival on the original pier or grow in four directions, seat more guests and stage a fireworks show over the bay.

**Ayers Arcade** · **1–2 local players** · **Offline** · **No ads or in-app purchases**

[Player guide](Tests/PizzaPier/README.md) · [Screenshots and checks](Tests/PizzaPier/Evidence/Expansion/README.md) · [Artwork and sound](Tests/PizzaPier/Art.md) · [Integration notes](Tests/PizzaPier/Host-Integration.md)

| The first power-up | The expanded business |
| --- | --- |
| ![A Hot wheels pickup appears on the way back to the oven](Tests/PizzaPier/Evidence/Expansion/First-sale.png) | ![Two chefs on the expanded pier with all of the upgrades](Tests/PizzaPier/Evidence/Expansion/Night-shift.png) |

## Play

Choose **Pizza Pier** in Ayers Arcade. Press **A** for solo or **Y** to invite a second player. Tap **A** to collect two pizzas and **A** again to deliver them. Open **Pier plans** and spend the first 24 coins on **Bigger tray**. The purchase animates on the display stand and keeps the current row selected. Press **B** to return to the pier.

| Action | Xbox controller | Keyboard |
| --- | --- | --- |
| Move or browse plans | Left stick or D-pad | WASD or arrows |
| Take a guided trip, buy or retry | A | Space or Enter |
| Dash | X | X |
| Open plans or show a race goal | View or Y | Tab or Y |
| Switch tabs | LB / RB | Q / E |
| Back or cancel | B | Escape or Backspace |
| Pause | Menu | P |

In co-op, Mochi has a separate tray. Player 2 can press **Y** to pass loaded pizzas to Player 1 for eight extra coins per pizza on delivery. Player 1 buys upgrades and owns the shared pier. Player 2 keeps their own solo save.

## Grow the business

- **32 projects, 112 upgrades.** Build up both ovens, skate up to level eight and carry ten pizzas per chef.
- **Four ways to grow.** The surf shop, submarine, palm cafe and seal pool open new delivery stops. Their 12 expansion levels give the chefs over five times the starting floor area.
- **24 new seats.** Open a patio for each destination, then grow from two to six seats per patio. Serve guests yourself for bigger tips or hire Bean, Coco, Bao and Rusty to work alongside Pip.
- **Business upgrades.** Use the catering cart for bigger batches, add a tip jar, attract customers with a billboard and launch fireworks.
- **Six power-ups, four races.** Try combining Endless pies with Double coins. Find 20 discoveries and earn 21 Passport awards, including a two-chef pass.

| Pier expansion | A new server |
| --- | --- |
| ![Buying two surf shop levels without leaving Plans](Tests/PizzaPier/Evidence/Expansion/Surf-upgrade.png) | ![Bean the bunny joins the serving crew](Tests/PizzaPier/Evidence/Expansion/Bean.png) |

## Use the source

This repository contains the **Pizza Pier game module** for Ayers Arcade. Playing or building the game requires the separate, private Ayers Arcade Unity project. It supplies the SDK, menus, player profiles, controllers and storage. You can explore the source, view the screenshots and verify the audio from this checkout alone.

| Component | Location |
| --- | --- |
| Game ID `pizza-pier` · content 1.2.0 · SDK 1 | [Manifest](Assets/DotyArcade/Games/PizzaPier/module.json) |
| 60 Hz simulation and 668-byte schema 3 saves | [Rules](Assets/DotyArcade/Games/PizzaPier/Core/) · [Schema 1 and 2 migrations](Tests/PizzaPier/Legacy.cs) |
| Scene, models, lighting and interface | [Scene](Assets/DotyArcade/Games/PizzaPier/PizzaPier.unity) · [Unity code](Assets/DotyArcade/Games/PizzaPier/Unity/) |
| Cover, shaders, score and sound effects | [Resources](Assets/DotyArcade/Games/PizzaPier/Resources/PizzaPier/) · [Audio source](Tests/PizzaPier/Audio/) |
| Automated gameplay and save tests | [Test project](Tests/PizzaPier/PizzaPier.csproj) · [Recorded results](Tests/PizzaPier/Evidence/Expansion/rules.txt) |

### Check a fresh clone

Python 3.9 or later can verify the original score and nine sound effects directly from this repository.

```sh
python3 Tests/PizzaPier/Audio/verify.py
```

The gameplay tests require Git, Python, the .NET 11 SDK and a local Ayers Arcade checkout with the 0.6 controller and family APIs. From this repository's root, run the following in a new Bash or Zsh session. Set `arcade` to the host checkout. The commands combine committed files in a new temporary directory, excluding any older copy of Pizza Pier. Both working trees stay unchanged.

```sh
set -eo pipefail
arcade="../Doty-Arcade"
work="$(mktemp -d "${TMPDIR:-/tmp}/pizza-pier.XXXXXXXX")"
git -C "$arcade" archive 44d56e8 -- . \
  ':(exclude)Assets/DotyArcade/Games/PizzaPier' \
  ':(exclude)Assets/DotyArcade/Games/PizzaPier.meta' \
  ':(exclude)Tests/PizzaPier' | tar -xf - -C "$work"
git archive HEAD -- Assets Tests | tar -xf - -C "$work"
cd "$work"
python3 Scripts/arcade.py generate
python3 Scripts/arcade.py check
dotnet run --project Tests/PizzaPier --configuration Release --disable-build-servers --property:UseSharedCompilation=false
```

The clean assembly passed **115,374 checks**. New solo and paired games earned all 112 upgrades, completed every race and resumed after saving. Other checks cover the original 48 upgrades, all 24 orders for opening the patios, staff earnings, the 256 possible pier shapes, 12 original save fixtures and controller loss. For the full host suite, see the [two updates to shared tests](Tests/PizzaPier/Host-Integration.md).

### Build in Ayers Arcade

Use the assembled directory above with Unity **6000.3.30f1**. For ongoing integration, bring over the [game folder](Assets/DotyArcade/Games/PizzaPier/), its [Unity metadata](Assets/DotyArcade/Games/PizzaPier.meta) and [tests](Tests/PizzaPier/). Regenerate the Arcade catalogs and scene list from all installed game manifests.

```sh
python3 Scripts/arcade.py validate
python3 Scripts/arcade.py mac
python3 Scripts/arcade.py player module --id pizza-pier
python3 Scripts/arcade.py player smoke
python3 Scripts/arcade.py player family --id pizza-pier
python3 Scripts/arcade.py player couch --id pizza-pier
```

Use `windows` in place of `mac` on Windows. See the [1.2.0 verification notes](Tests/PizzaPier/Evidence/Expansion/README.md) for Mac development runs and Windows package checks. [Earlier runs](Tests/PizzaPier/Evidence/README.md) cover the prior game version. No TV hardware or live account is needed for the desktop checks.
