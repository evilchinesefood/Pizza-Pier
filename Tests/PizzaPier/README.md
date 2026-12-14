# Pizza Pier

Run a seaside pizza shop solo or with a second chef. Start with one oven, hire a crew and earn enough tips to put on a carnival. Everything plays offline. All coins, power-ups and buildings come from play. There are no ads or in-app purchases.

[Play Pizza Pier on Mac](../../Builds/PizzaPier-Preview/Play%20Pizza%20Pier.command) · [Mac app](../../Builds/PizzaPier-Preview/Ayers%20Arcade.app/) · [Watch the local gameplay reel](../../Artifacts/PizzaPier/Pizza-Pier.mp4) · [Screenshots and verification](Evidence/README.md) · [Game source](../../Assets/DotyArcade/Games/PizzaPier/)

![Pizza Pier cover](../../Assets/DotyArcade/Games/PizzaPier/Resources/PizzaPier/Cover.png)

## Your first order

1. Double-click **Play Pizza Pier.command** in the [Mac preview folder](../../Builds/PizzaPier-Preview/). In Ayers Arcade, choose a profile, move right to **Pizza Pier** and choose **Play**. A named profile saves here. Guest is for a quick try.
2. Tap **A** to collect two pizzas. Tap **A** again to bring them across to Poppy. The first order earns 24 coins.
3. Press **Y** and buy **Bigger tray** with **A**. Follow the dotted path back to the oven to pick up Hot wheels. The gold banner shows when the next suggested build is affordable.
4. Steer off the path whenever you like. Stop at the soda fountain or gelato cart with a loaded tray for extra tips. Keep deliveries close together to build a streak.

| Action | Xbox | Mac or Windows keyboard |
| --- | --- | --- |
| Walk or choose a plan | Left stick or D-pad | Arrows or WASD |
| Take one guided trip, buy or retry | A | Enter or Space |
| Dash | X | X |
| Open plans, go back or show a race goal | Y | Y |
| Pause in Arcade | B or Menu | Escape or P |

Use left and right to change plan tabs, up and down to pick a row. Choose **X** on the game card or pause screen for the illustrated controls. **Y** on the pause screen opens **Save & switch player**. **Save and return** keeps the kitchen, even during a delivery or race.

## Cook together

Choose **Y** on the Pizza Pier game card with a named profile. On a second controller, press **A**, choose a different player and confirm. Miso, the orange chef, steers the first tray and buys the buildings. Mochi, the purple chef, has a separate tray and can take orders, dash and collect power-ups at the same time. Try sending one chef to the dock while the other runs the counter.

**Y on controller two** tosses pizzas and any drinks or gelato to Miso if there is room. Each passed pizza earns 8 extra coins when sold. Either player can pause. The pier belongs to Player 1. Player 2 keeps their own Passport and activity, and can go back to their own kitchen unchanged.

## Build the pier

Each of the 16 plans has three levels. The new features open on the first purchase, with further upgrades to speed, capacity, tips or rewards.

| Tab | What to build |
| --- | --- |
| Kitchen | Brick oven, twin oven, basil garden, soda bar |
| Crew | Bigger tray, roller skates, Pip the waiter, gull buddy |
| Pier | Picnic deck, boat dock, bandstand, lighthouse |
| Boardwalk | Gelato cart, balloon post, prize machine, Ferris wheel |

**Light the lighthouse** by serving 120 pizzas, finishing five picnics, sending three boats and spending 4,200 coins. That opens the pizza festival and Boardwalk. Pip's sales pay coins while the chefs earn the delivery milestones.

**Open the carnival** by serving 12 gelatos, sending four balloons, building the prize machine and earning all four race medals. The wheel costs 5,800 coins. Each wheel level adds 25% to sales. Keep serving after the parade to finish all 48 upgrades or improve your race times.

| Race | Goal | Clock | Coins |
| --- | --- | ---: | ---: |
| Lunch rush | Deliver 12 pizzas | 45 s | 180 |
| Soda sprint | Serve 12 drinks with pizza | 45 s | 290 |
| Picnic party | Finish four picnic orders | 50 s | 425 |
| Regatta | Launch four pizza boats | 65 s | 700 |

A missed race keeps your earnings and upgrades. Press **A** to retry or **Y** to return to the pier.

## Catch a power-up

The first delivery puts a pickup on the way back. The next ones appear at different spots around the pier and last 15 seconds on the ground. The gull extends your reach and brings drops closer together. The prize machine lengthens active powers and increases the treasure payout.

| Pickup | What it does |
| --- | --- |
| Hot wheels | Faster chefs and faster ovens |
| Double coins | Doubles sale income |
| Endless pies | The pizza stack refills as you serve |
| Soda splash | Adds drinks to deliveries automatically |
| Sky toss | Sends pizzas from farther away |
| Treasure | Gives coins immediately |

## Arcade Passport

The [manifest](../../Assets/DotyArcade/Games/PizzaPier/module.json) lists the exact triggers for nine stickers and six trophies. Earn First slice, Catch of the day, Under construction, Perfect pass, Picnic party, All aboard, Welcome to the crew, Sweet tooth and Air mail as stickers. Trophies are Five in a row, Race day, Beacon of the bay, Grand tour, Carnival night and Pier of the year. Perfect pass is the co-op sticker. All other awards can be earned solo.

Discover six visitors at the counter — Poppy, Bean, Coco, Bao, Rusty and Sunny — and the six power-ups. The chef who serves or collects gets that discovery. Both chefs share the pass, race wins, lighthouse, carnival and fully upgraded pier awards. Arcade manages its own additional awards, favorites, timers and play history.

## Development and handoff

- The stable ID is `pizza-pier`. [Content 1.1.0](../../Assets/DotyArcade/Games/PizzaPier/module.json) uses the optional family APIs in SDK 1 and supports one or two players.
- [Rules](../../Assets/DotyArcade/Games/PizzaPier/Core/) run deterministic 60 Hz steps. [Unity](../../Assets/DotyArcade/Games/PizzaPier/Unity/) owns the models, shaders, HUD, effects and score references. The Arcade owns devices, accounts, profile selection, sound playback, pause, storage and reminders.
- [Art and sound provenance](Art.md) includes the original cover prompt, procedural models, [music source and reproduction instructions](Audio/README.md).
- [Save schema](../../Assets/DotyArcade/Games/PizzaPier/Core/PierSave.cs) 2 uses a 412-byte PPR2 payload. It captures both chefs, active routes, trays, pass credit, visitors, oven cycles, levels, timers, drop state, random seed, race records, purchases and the current menu. It contains no profile or controller IDs. In solo, the helper's last state stays parked for a later shared game.
- Restore checks length, header, checksum, bounds and relationships on a copy. The [six PPR1 fixtures](Fixtures/) come from the original solo implementation at `6fc962a`. [Migration checks](Legacy.cs) exercise a live dash, festival, race selection, active race, timeout and victory. Migration maps the old race menu over the new tab and supplies empty helper and boardwalk state. Loading produces no awards or default save. The host preserves the previous revision and refuses newer formats.
- Integrate from `codex/pizza-pier` using the [module](../../Assets/DotyArcade/Games/PizzaPier/), its sibling `PizzaPier.meta` and [this test folder](./). Regenerate [Catalog.g.cs](../../Assets/DotyArcade/Core/Catalog/Catalog.g.cs), [ViewCatalog.g.cs](../../Assets/DotyArcade/Runtime/ViewCatalog.g.cs) and [EditorBuildSettings.asset](../../ProjectSettings/EditorBuildSettings.asset) together with the destination's live manifests. No shared SDK or runtime changes are required beyond the Arcade family update.
- The local preview and reel links point to ignored outputs in this checkout. The preview's desktop bundle identifier is `com.dotyfamily.arcade.pizzapierpreview` and its company folder is `Ayers Family Pizza Pier Preview`. Its saves stay separate. Both the app and the shortcut open the Arcade player picker.
- With the preview closed, the [Mac shortcut](Play%20Pizza%20Pier.command) starts it with `-NSAppSleepDisabled YES` for that launch only. The shortcut gave more consistent timing in our [Mac runs](Evidence/README.md#mac-timing). It leaves system preferences alone.

See [verification and reproduction](Evidence/README.md) for the test commands, platform limits and screenshots.
