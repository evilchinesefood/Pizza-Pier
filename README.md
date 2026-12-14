# Pizza Pier

Run a seaside pizzeria with Miso the cat. Start with one brick oven, deliver hot pizzas to hungry visitors, then use the tips to hire a waiter, launch pizza boats and light the lighthouse. Win four races to bring a carnival to the pier.

**Ayers Arcade** · **1–2 local players** · **Offline** · **No ads or purchases**

[Player guide](Tests/PizzaPier/README.md) · [Screenshots and test results](Tests/PizzaPier/Evidence/README.md) · [Artwork and sound](Tests/PizzaPier/Art.md)

| First sale | Two chefs at the carnival |
| --- | --- |
| ![A Hot wheels pickup appears between Miso and the oven](Tests/PizzaPier/Evidence/Hot-wheels.png) | ![Miso and Mochi serving at the fully upgraded pier](Tests/PizzaPier/Evidence/Night-shift.png) |

## Play

Choose **Pizza Pier** in Ayers Arcade. Press **A** for solo or **Y** to invite a second player. On your first shift, tap **A** to collect two pizzas and **A** again to deliver them. Press **Y**, then **A** to spend the first 24 coins on a bigger tray.

| Action | Controller | Keyboard |
| --- | --- | --- |
| Move or browse plans | Left stick or D-pad | WASD or arrows |
| Take a guided trip, buy or retry | A | Space or Enter |
| Dash | X | X |
| Open plans or go back | Y | Y |
| Pause | B or Menu | Escape or P |

In co-op, Mochi has a separate tray. Player 2 can press **Y** to pass loaded pizzas to Player 1 for an extra eight coins per pizza on delivery. Player 1 owns the shared pier. Player 2 keeps their own solo save.

- Build **16 plans** with three levels each. Grow basil, add a gelato cart and send deliveries by balloon.
- Catch **six power-ups** as they spawn. Try combining Endless pies with Double coins.
- Earn **15 Passport awards** and discover six regulars and all six power-ups. Beat your race times in free play.

## Use the source

This repository contains the **Pizza Pier game module** for Ayers Arcade. The separate Arcade Unity project supplies the SDK, menus, player profiles, controllers and storage. Executable builds and family saves stay outside this repository.

| Component | Location |
| --- | --- |
| Game ID `pizza-pier` · content 1.1.0 · SDK 1 | [Manifest](Assets/DotyArcade/Games/PizzaPier/module.json) |
| 60 Hz simulation and 412-byte schema 2 saves | [Rules](Assets/DotyArcade/Games/PizzaPier/Core/) · [Schema 1 migration tests](Tests/PizzaPier/Legacy.cs) |
| Scene, models, lighting and interface | [Scene](Assets/DotyArcade/Games/PizzaPier/PizzaPier.unity) · [Unity code](Assets/DotyArcade/Games/PizzaPier/Unity/) |
| Cover, shaders, score and sound effects | [Resources](Assets/DotyArcade/Games/PizzaPier/Resources/PizzaPier/) · [Audio source](Tests/PizzaPier/Audio/) |
| Automated gameplay and save tests | [Test project](Tests/PizzaPier/PizzaPier.csproj) · [Recorded results](Tests/PizzaPier/Evidence/rules.txt) |

### Check a fresh clone

Python 3.9 or later can verify the original score and nine sound effects directly from this repository.

```sh
python3 Tests/PizzaPier/Audio/verify.py
```

The gameplay tests require Git, Python, the .NET 11 SDK and a local Ayers Arcade checkout with the family SDK. From this repository's root, run the following in a new Bash or Zsh session. Set `arcade` to the host checkout. The commands combine committed files in a new temporary directory, excluding any older copy of Pizza Pier. Both working trees stay unchanged.

```sh
set -eo pipefail
arcade="../Doty-Arcade"
work="$(mktemp -d "${TMPDIR:-/tmp}/pizza-pier.XXXXXXXX")"
git -C "$arcade" archive HEAD -- . \
  ':(exclude)Assets/DotyArcade/Games/PizzaPier' \
  ':(exclude)Assets/DotyArcade/Games/PizzaPier.meta' \
  ':(exclude)Tests/PizzaPier' | tar -xf - -C "$work"
git archive HEAD -- Assets Tests | tar -xf - -C "$work"
cd "$work"
python3 Scripts/arcade.py generate
python3 Scripts/arcade.py check
dotnet run --project Tests/PizzaPier --configuration Release --disable-build-servers --property:UseSharedCompilation=false
```

The tested 1.1.0 run passed **29,942 checks** including a fresh start through all 48 upgrades, solo and paired campaigns, retries, controller loss and save migration.

### Build in Ayers Arcade

Use the assembled directory above with Unity **6000.3.30f1**. For ongoing integration, bring over the [game folder](Assets/DotyArcade/Games/PizzaPier/), its [Unity metadata](Assets/DotyArcade/Games/PizzaPier.meta) and [tests](Tests/PizzaPier/). Regenerate the Arcade catalogs and scene list from all installed game manifests.

```sh
python3 Scripts/arcade.py validate
python3 Scripts/arcade.py mac
python3 Scripts/arcade.py player module --id pizza-pier
python3 Scripts/arcade.py player family --id pizza-pier
python3 Scripts/arcade.py player couch --id pizza-pier
```

Use `windows` in place of `mac` on Windows. The [verification notes](Tests/PizzaPier/Evidence/README.md) distinguish Mac gameplay, the Windows package inspection and Apple TV Simulator runs. Physical TV performance remains unmeasured.
