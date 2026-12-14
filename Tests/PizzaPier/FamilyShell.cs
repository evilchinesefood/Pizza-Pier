using System;
using System.IO;
using System.Linq;
using DotyArcade.Games.PizzaPier;
using DotyArcade.Saves;
using DotyArcade.Sdk;
using DotyArcade.Shell;
using Screen = DotyArcade.Shell.Page;
using PierPage = DotyArcade.Games.PizzaPier.Page;

internal static partial class Program
{
    static void FamilyShell()
    {
        string folder = Path.Combine(AppContext.BaseDirectory, "team-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            byte[] helperBytes;
            string helperDigest;
            using (var solo = Enter(folder, 1))
            {
                var game = Mount(solo);
                Visit(game); Visit(game); Select(game, (int)Plan.Tray);
                var shopping = game.CaptureCheckpoint();
                Leave(solo);
                var point = solo.Slot(PierIndex).Current;
                Check(shopping.SequenceEqual(point.Payload), "save and return changed the selected purchase");
                helperDigest = point.Digest;
                helperBytes = point.Payload;
            }
            byte[] shared;
            using (var hub = Enter(folder, 0))
            {
                void Keys(params Command[] commands) { foreach (var c in commands) hub.Press(c); }
                void Join()
                {
                    Keys(Command.A,Command.Y);
                    Check(hub.Screen == Screen.Join && hub.CanInvite && !hub.JoinSecond(hub.ControllerId), "invalid join");
                    Check(hub.JoinSecond(72), "join second controller");
                    hub.SecondPress(Command.A);
                    Check(hub.Paired && hub.Partner.Id == hub.Profiles[1].Id && hub.Screen == Screen.Loading, "wrong partner");
                    hub.Mounted(hub.PlayGeneration);
                }
                Keys(Command.A,Command.X);
                Check(hub.Screen == Screen.Guide && hub.Game.Controls.Y.Contains("pass"), "missing guide");
                Keys(Command.Back,Command.Y);
                Check(hub.JoinSecond(71), "first invited seat");
                hub.SecondPress(Command.Back);
                Check(!hub.SecondJoined && hub.Screen == Screen.Join, "cancel helper");
                Keys(Command.Back,Command.Back);
                Check(hub.Screen == Screen.Library && !hub.Paired && !hub.HasSave, "cancelled lobby wrote a save");
                Join();
                var g = (PizzaPierGame)hub.Active;
                Check(g.Paired && g.S.Capacity == 2 && g.S.Served == 0, "helper save leaked");
                var view = new InputFrame { Select = true };
                var back = new InputFrame { B = true };
                hub.Step(0,default,second:view);
                Check(g.S.Page == PierPage.Deck && !g.Paused, "partner opened plans");
                hub.Step(Dt,view);
                Check(g.S.Page == PierPage.Plans && hub.Screen == Screen.Playing, "owner View did not reach plans");
                var plans = g.CaptureCheckpoint();
                hub.Step(Dt,default,second:back);
                hub.Step(Dt,default,second:view);
                hub.Step(Dt,default,second:new InputFrame { RightBumper = true });
                Check(plans.SequenceEqual(g.CaptureCheckpoint()), "partner moved or closed owner plans");
                Keys(Command.Menu);
                Check(hub.Screen == Screen.Pause && g.Paused, "Menu did not pause from plans");
                Keys(Command.Back);
                Check(hub.Screen == Screen.Playing && !g.Paused && plans.SequenceEqual(g.CaptureCheckpoint()),
                      "resuming dismissed owner plans");
                hub.Step(Dt,back);
                Check(g.S.Page == PierPage.Deck && !g.Paused, "owner B did not return to the pier");
                hub.Step(Dt,A,second:A);
                for(int i=0;i<40;i++) hub.Step(Dt,default);
                Check(g.S.Lead.Hand == 1 && g.S.Mate.Hand == 1 && g.S.Ticks == 41, "simultaneous orders");
                hub.Step(Dt,default,second:Y);
                Check(g.S.Relayed == 1 && g.S.Lead.Hand == 2, "pair pass");
                hub.Step(Dt,A,second:new InputFrame { MoveY = -1, X=true });
                hub.Interrupt(true);
                var held = g.CaptureCheckpoint();
                Check(hub.Slot(PierIndex).Current.Payload.SequenceEqual(held), "held pair checkpoint");
                var clock = hub.ActiveSeconds;
                hub.Interrupt(false);
                hub.Step(7,X,second:Y);
                Check(g.Paused && hub.ActiveSeconds == clock && held.SequenceEqual(g.CaptureCheckpoint()), "suspend advanced");
                Keys(Command.A,Command.A);
                hub.DisconnectSecond(); hub.Disconnect();
                Check(hub.ControllerLost && hub.NeedsSecondController && g.Paused, "both disconnected");
                hub.Assign(83);
                Check(!hub.JoinSecond(83) && hub.JoinSecond(84), "reclaim split pads");
                Keys(Command.A,Command.A);
                Check(!g.Paused && hub.ControllerId == 83 && hub.SecondControllerId == 84, "independent replacement");
                for(int i=0;i<180;i++) hub.Step(Dt,default);
                Check(g.S.Served == 2 && g.S.Cash == 32 && g.S.Relayed == 0, "resume a paid pass");
                Keys(Command.Menu,Command.Y);
                Check(hub.Screen == Screen.Handoff && hub.GamePaused, "switch mid pair");
                Keys(Command.Back,Command.A);
                Check(!g.Paused && g.Paired && hub.Screen == Screen.Playing, "keep pair after cancel");
                // Disconnect the partner with a real order on the tray, then take the supported
                // save-and-return path without a replacement pad.
                hub.Step(Dt,default,second:A);
                for (int i=0;i<180;i++) hub.Step(Dt,default);
                Check(g.S.Mate.Hand > 0, "empty helper on exit");
                shared = g.CaptureCheckpoint();
                hub.DisconnectSecond();
                Check(hub.CanEndPair, "missing save-out");
                for (int i=0;i<160 && hub.CanEndPair;i++) hub.Step(Dt,default,true);
                Check(hub.Screen == Screen.Library && g.S == null && !hub.Paired &&
                      hub.Slot(PierIndex).Current.Payload.SequenceEqual(shared), "shared exit save");
                Keys(Command.X);
                Check(hub.Screen == Screen.Passport && hub.Earned("perfect-pass")!=null &&
                      hub.Earned("first-slice")!=null && hub.Earned("first-build")==null, "owner rewards");
                Check(hub.Record(PierIndex).Sessions == 1 && hub.Record(PierIndex).Seconds > 0, "owner time");
            }
            using (var helper = Enter(folder, 1))
            {
                var current = helper.Slot(PierIndex).Current;
                Check(current.Digest == helperDigest && current.Payload.SequenceEqual(helperBytes), "partner journal overwritten");
                var history = helper.Record(PierIndex);
                Check(history.Sessions == 2 && history.Seconds > 0 && history.Awards.Count(x => x.Id == "perfect-pass") == 1 &&
                      history.Awards.Count(x => x.Id == "first-build") == 1, "helper activity or award attribution");
                var solo = Mount(helper);
                Check(!solo.Paired && solo.S.Capacity == 3 && solo.S.Mate.Hand == 0, "partner solo mismatch");
                Check(solo.S.Page == PierPage.Plans && solo.S.Chosen == (int)Plan.Tray &&
                      helperBytes.SequenceEqual(solo.CaptureCheckpoint()), "partner solo lost its shopping session");
                ClosePlans(solo);
                Leave(helper);
            }
            using (var solo = Enter(folder, 0))
            {
                var alone = Mount(solo);
                Check(!alone.Paired && alone.CaptureCheckpoint().SequenceEqual(shared), "duo to solo");
                int hand = alone.S.Mate.Hand;
                Visit(alone); Visit(alone);
                Check(alone.S.Mate.Hand == hand && alone.S.Served > 2, "phantom chef on a solo save");
                Leave(solo);
            }
            Console.WriteLine("PASS Family SDK cold pair, cancellation, two missing pads, paid relay, save-out, Passport and helper journal.");
        }
        finally { Directory.Delete(folder, true); }
    }
}
