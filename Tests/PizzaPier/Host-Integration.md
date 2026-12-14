# Integrating Pizza Pier 1.2.0

The game ID remains `pizza-pier`. This version targets the family and controller interfaces in Ayers Arcade 0.6.0, SDK 1. The reference host revision is `44d56e8`. Use a separate Arcade checkout. Copy the [game](../../Assets/DotyArcade/Games/PizzaPier/), [Unity metadata](../../Assets/DotyArcade/Games/PizzaPier.meta) and [tests](./). Keep the host's current files for other games and regenerate the registry and scenes with `python3 Scripts/arcade.py generate`.

## Two updates for the Arcade test owner

The following changes belong to the shared test harness. They were tried in a disposable copy and are documented here so that the Arcade window can apply them when integrating the game.

### Vault recovery

In `Tests/Vault/Program.cs`, the recovery test opens a newly created save at the old schema number. Read the number from the catalog so the test continues to enforce `CanResume` for the version it wrote.

```diff
-        Need(store.Read(new SaveKey(family.Profiles[1].Id, "pizza-pier"), 2).CanResume);
+        var pier = Catalog.Games.Single(g => g.Id == "pizza-pier");
+        Need(store.Read(new SaveKey(family.Profiles[1].Id, pier.Id), pier.Schema).CanResume);
```

### Controller walkthrough

In `Assets/DotyArcade/Runtime/Trials/PierTrial.cs`, the tray stays selected after the first purchase. Press B to return before pressing A to collect the next pizzas. Keep the price, award and power-up assertions.

```diff
             Require(hub.Record(index).Awards.Any(a=>a.Id=="first-build"),"Missing upgrade award.");
-            yield return Tap(South);
+            yield return Tap(East,South);
             float deadline=Time.realtimeSinceStartup+24;
```

## Compatibility checks

- The [manifest](../../Assets/DotyArcade/Games/PizzaPier/module.json) keeps the original award IDs. The 15 earlier awards still work without buying any new upgrade. The six additions track expansions, seating, staffing, fireworks and completion.
- [PPR3](../../Assets/DotyArcade/Games/PizzaPier/Core/PierSave.cs) stores 668 bytes. [Tests with original saves](Legacy.cs) cover direct migrations from the 320-byte PPR1 and 412-byte PPR2 formats, pending passes, old menu cursors, active races, celebrations and the earlier 48 upgrades. Use the newer build to continue a migrated save. Earlier game versions cannot read PPR3.
- Arcade owns profiles, activity, reminders, settings, controller assignment and pause. Player 1 owns the save. Starting a solo session keeps the partner's station for later. The second player's own solo save stays separate.
- View opens Plans for the owner or shows the current race task. LB and RB cycle through nine tabs. B returns or cancels. Start pauses. The HUD reads `GameContext.ShowButtonHints` and leaves the live objective, stock, orders, active powers and necessary choices visible after the host hides reminders.

Run the [game and host checks](Evidence/Expansion/README.md) on the assembled checkout. Verify the controller guide, a second purchase on the same row, returning via B, a saved menu during construction, Guest, reconnect and a cold solo resume of a two-chef business. Use disposable profiles for testing.
