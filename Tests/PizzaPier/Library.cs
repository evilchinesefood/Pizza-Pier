using System;
using System.IO;
using System.Linq;
using DotyArcade;
using DotyArcade.Games.PizzaPier;
using DotyArcade.Saves;
using DotyArcade.Sdk;
using DotyArcade.Shell;

internal static partial class Program
{
    const string Scope = "pizza-pier-synthetic";
    static readonly int PierIndex = Array.FindIndex(Catalog.Games, g => g.Id == "pizza-pier");

    static ArcadeShell Enter(string folder, int player)
    {
        var shell = new ArcadeShell(new Seat(), new SaveStore(folder, Scope));
        shell.Assign(-2);
        shell.Press(Command.A);
        for (int i = 0; i < player; i++) shell.Press(Command.Right);
        shell.Press(Command.A);
        for (int i = 0; shell.Selected != PierIndex && i < Catalog.Games.Length; i++) shell.Press(Command.Right);
        Check(shell.Screen == DotyArcade.Shell.Page.Library && shell.Selected == PierIndex, "could not select Pizza Pier");
        return shell;
    }
    static PizzaPierGame Mount(ArcadeShell shell)
    {
        shell.Press(Command.A); shell.Press(Command.A);
        Check(shell.Screen == DotyArcade.Shell.Page.Loading, "enter game");
        shell.Mounted(shell.PlayGeneration);
        var g = (PizzaPierGame)shell.Active;
        Check(g.Keyboard && shell.Screen == DotyArcade.Shell.Page.Playing, "keyboard prompts");
        return g;
    }
    static void Leave(ArcadeShell shell)
    {
        shell.Press(Command.Menu); shell.Press(Command.Up); shell.Press(Command.A);
        if (shell.Guest)
        {
            Check(shell.Question == Decision.LeaveGuest && shell.Focus == 0, "Guest confirmation");
            shell.Press(Command.Right); shell.Press(Command.A);
        }
        Check(shell.Screen == DotyArcade.Shell.Page.Library && shell.Active == null && shell.Selected == PierIndex, "save and return");
    }
    static void LibraryChecks()
    {
        Check(PierIndex >= 0 && Catalog.Games[PierIndex].Schema == 3 && Catalog.Games[PierIndex].SupportsPair, "catalog registration");
        int currentSchema = Catalog.Games[PierIndex].Schema;
        string folder = Path.Combine(AppContext.BaseDirectory, "pier-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            var digests = new string[4];
            var ids = new string[4];
            for (int player = 0; player < 4; player++)
            {
                using var shell = Enter(folder, player);
                ids[player] = shell.Player.Id;
                Check(!shell.Guest && !shell.HasSave, "new player inherits progress");
                var game = Mount(shell);
                Check(!shell.HasSave, "new game published a default");
                for (int i = 0; i <= player; i++) { Visit(game); Visit(game); }
                Check(shell.Slot(PierIndex).CanResume, "not checkpointed");
                shell.Step(Dt, A);
                shell.Interrupt(true);
                byte[] snapshot = game.CaptureCheckpoint();
                Check(game.Paused && shell.Slot(PierIndex).Current.Payload.SequenceEqual(snapshot), "suspend checkpoint");
                shell.Interrupt(false); shell.Step(.064f, X);
                Check(game.Paused && game.CaptureCheckpoint().SequenceEqual(snapshot), "advanced while waiting for reconnect");
                shell.Press(Command.A); shell.Press(Command.A);
                shell.Disconnect(); shell.Assign(4); shell.Press(Command.A); shell.Press(Command.A);
                Check(!game.Paused && !game.Keyboard, "controller rebind");
                Leave(shell);
                var point = shell.Slot(PierIndex).Current;
                digests[player] = point.Digest;
                Check(game.S == null && point.Payload.SequenceEqual(snapshot), "changed during handoff");
                Check(shell.Describe(PierIndex, point) == PizzaPierGame.Preview(snapshot), "continue preview");
            }
            using (var guest = Enter(folder, 4))
            {
                var game = Mount(guest);
                guest.Step(179, default);
                guest.Press(Command.Menu);
                guest.Step(30, default);
                Check(game.Paused && game.ShowButtonHints, "paused time hid the controller hints");
                guest.Press(Command.A);
                guest.Step(1, default);
                Check(!game.ShowButtonHints && game.Hud.Prompt == "", "controller hints remained after three minutes");
                guest.Press(Command.Back);
                Check(!game.Paused && guest.Screen == DotyArcade.Shell.Page.Playing, "Back became pause");
                Visit(game); Visit(game); Select(game, (int)Plan.Tray);
                var purchase = game.CaptureCheckpoint();
                guest.Interrupt(true); guest.Interrupt(false); guest.Press(Command.A); guest.Press(Command.A);
                Check(!game.Paused && purchase.SequenceEqual(game.CaptureCheckpoint()), "guest shopping changed on resume");
                ClosePlans(game);
                Leave(guest);
                Check(guest.Guest && !guest.HasSave && guest.Latest < 0, "guest wrote data");
            }
            for (int player = 0; player < 4; player++)
            {
                using var shell = Enter(folder, player);
                var point = shell.Slot(PierIndex).Current;
                Check(shell.ContinueFocused && point.Digest == digests[player], "changed family member");
                shell.Press(Command.A); shell.Press(Command.Down); shell.Press(Command.A);
                Check(shell.Question == Decision.Restart && shell.Focus == 0, "overwrite confirmation");
                shell.Press(Command.A); shell.Press(Command.Back);
                var game = Mount(shell);
                Check(game.CaptureCheckpoint().SequenceEqual(point.Payload), "cold resume");
                Leave(shell);
            }
            // Put incompatible bytes in one synthetic, normally framed slot. A failed launch
            // must release the half-started module without publishing defaults.
            var key = new SaveKey(ids[3], "pizza-pier");
            string broken;
            using (var store = new SaveStore(folder, Scope))
                broken = store.Write(key, currentSchema, new byte[] { 1, 2, 3 }).Current.Digest;
            using (var shell = Enter(folder, 3))
            {
                bool invalid = false;
                shell.Fault += error => invalid = error is InvalidDataException;
                shell.Press(Command.A); shell.Press(Command.A);
                Check(invalid && shell.Active == null && shell.Screen == DotyArcade.Shell.Page.Problem, "reject corrupt save");
                shell.BeforeQuit();
            }
            using (var store = new SaveStore(folder, Scope))
            {
                var read = store.Read(key, currentSchema);
                Check(read.Current.Digest == broken && read.Previous.Digest == digests[3], "preserve failed resume");
                Check(store.Migrate(key, currentSchema + 1, (schema, copy) => new byte[] { 99 }).Success, "newer version setup");
            }
            using (var shell = Enter(folder, 3))
            {
                Check(shell.Slot(PierIndex).State == SaveState.NewerSchema && !shell.HasSave, "newer save guard");
                shell.Press(Command.A); shell.Press(Command.A);
                Check(shell.Active == null, "loaded a newer save");
            }
            using (var first = Enter(folder, 0))
                Check(first.Slot(PierIndex).Current.Digest == digests[0], "separate player affected by rejected saves");
            Console.WriteLine("PASS Four real shell seats, Guest, cold local resume, reconnect, cancel, invalid and newer payloads.");
        }
        finally { Directory.Delete(folder, true); }
    }
}
