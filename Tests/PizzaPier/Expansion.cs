using System;
using System.IO;
using System.Linq;
using DotyArcade;
using DotyArcade.Games.PizzaPier;
using DotyArcade.Sdk;
using static DotyArcade.Games.PizzaPier.PierState;

internal static partial class Program
{
    static void ExpansionChecks()
    {
        SkateChecks();
        Layouts();
        GrowingKitchen();
        HarborOrders();
        DiningChecks();
        NewHarbor(false);
        NewHarbor(true);
    }

    static void SkateChecks()
    {
        // The original fixed dash is slower than a level-eight skater with Hot wheels.
        // Compare actual travel over precisely one dash, clear of all deck edges.
        foreach (bool turbo in new[] { false, true })
        for (int level=0; level<=8; level++)
        {
            var team=OpenPair(new Seat(),new PairBook(),s=>{
                s.Rank[(int)Plan.Wheels]=level;
                if (turbo) s.Power[(int)Boost.Turbo]=300;
                s.Lead.Position = s.Mate.Position = default;
            });
            for (int i=0; i<DashTime; i++)
                team.TickLocal(new InputFrame { MoveX=1, X=i==0 },new InputFrame { MoveX=1 },Dt);
            Check(team.S.Lead.Position.X >= 1.249f*team.S.Mate.Position.X && team.S.Lead.DashLeft==0,
                  $"dash failed to beat skating at level {level} with Hot wheels {turbo}");
            team.Exit();
        }
        Console.WriteLine("PASS Dash beats full-speed skating at levels 0 through 8, with and without Hot wheels.");
    }

    static void ArrangeDocks(PierState s, int layout)
    {
        for (int j=0;j<4;j++)
        {
            int rank = (layout>>(2*j)) & 3;
            var stop = Stop.Surf+j;
            s.Rank[(int)HarborPlan(stop)] = rank;
            if (rank>0) s.Order(stop).Open(s.PartySize(stop));
        }
    }

    static void Layouts()
    {
        var seat = new Seat { IsGuest = true };
        var game = OpenPier(seat);
        for (int mask=0;mask<256;mask++)
        {
            var s = new PierState();
            ArrangeDocks(s,mask);
            for (int j=0;j<4;j++)
            {
                if (!s.Has(Plan.Surf+j)) continue;
                s.Rank[(int)Plan.SurfDining+j]=3;
                s.Order(Stop.SurfDining+j).Open(6);
            }
            game.Restore(PierSave.Write(s));
            s = game.S;
            var low = s.OnDeck(new Spot(-99,-99));
            var high = s.OnDeck(new Spot(99,99));
            Check(Math.Abs(high.X-low.X-s.Width)<.0001f && Math.Abs(high.Z-low.Z-s.Depth)<.0001f &&
                ((high+low)*.5f-s.Center).Length<.0001f, "playable bounds drift "+mask);
            if (mask==255) Check(s.Width*s.Depth>5*4*EdgeX*EdgeZ, "fully expanded floor");
            for (var stop=Stop.Oven;stop<=Stop.SealDining;stop++)
            {
                if (stop>=Stop.Surf && !s.Has(HarborPlan(stop))) continue;
                Check(s.Contains(s.Site(stop)), "station beyond railing "+stop+" / "+mask);
                if (stop<Stop.Surf) continue;
                for (var other=Stop.Oven;other<stop;other++)
                {
                    if (other>=Stop.Surf && !s.Has(HarborPlan(other))) continue;
                    Check((s.Site(stop)-s.Site(other)).Length>2.12f,"overlapping stations "+stop+" and "+other);
                }
            }
            // Move along the actual controller path, including a dash into each new corner.
            foreach (int sign in new[] { -1, 1 })
            {
                for (int i=0;i<398;i++) game.Tick(new InputFrame { MoveX=sign,MoveY=sign,X=i%120==0 },Dt);
                Check((s.Lead.Position-(sign<0?low:high)).Length<.001f, "walkable corner "+mask+" / "+sign);
                var copy = game.CaptureCheckpoint();
                Check(PierSave.Write(PierSave.Read(copy)).SequenceEqual(copy), "corner restore");
            }
            // All six power-ups and every possible landing point must stay on the current board.
            s.Served = Math.Max(s.Served,1);
            for (int i=0;i<36;i++)
            {
                s.Drop = Boost.None; s.DropLife = s.NextDrop = 0;
                Wait(game,1);
                Check(s.Contains(s.DropAt), "floating pickup "+mask);
            }
        }
        Check(seat.Writes==0,"expanded Guest wrote a checkpoint");
        game.Exit();
        Console.WriteLine("PASS All 256 pier layouts, station spacing, manual dash bounds, pickups and corner saves.");
    }

    static void GrowingKitchen()
    {
        var seat = new Seat();
        var book = new PairBook();
        var g = OpenPair(seat,book,s => {
            s.Cash = 48000;
            s.Lead.Position = s.Site(Stop.Counter);
            s.Mate.Position = s.Site(Stop.Oven);
            s.Lead.RunTo = Stop.Oven;
            s.Mate.RunTo = Stop.Counter; s.Mate.Hand = 1;
            s.SpawnCount = 4; s.NextDrop = 80;
        });
        var s = g.S;
        var from = s.Lead.Position;
        int buys = 0;
        g.Changed += e => {
            if (e.Kind!=ActionKind.Buy) return;
            ++buys;
            Check(e.Count==s.Chosen && s.Page==Page.Plans,"lost display target");
        };
        for (int i=StandardPlans;i<StandardPlans+4;i++)
        {
            for (int level=1;level<=3;level++)
            {
                float area = s.Width*s.Depth;
                int cash = s.Cash, cost = g.Price(i);
                Select(g,i);
                Check(s.Rank[i]==level && s.Cash==cash-cost && s.Width*s.Depth>area && s.Ticks==0 &&
                      seat.Writes==buys && s.NextDrop==80 && seat.Latest.SequenceEqual(g.CaptureCheckpoint()), "upgrade during route");
                var frozen = g.CaptureCheckpoint();
                g.TickLocal(default,new InputFrame { B=true,Y=true,A=true,Select=true,RightBumper=true },Dt);
                Wait(g,180);
                Check(frozen.SequenceEqual(g.CaptureCheckpoint()), "helper or timer affected owner menu");
                Check(s.Order(Stop.Surf+(i-StandardPlans)).Size==s.PartySize(Stop.Surf+(i-StandardPlans)), "fresh group too small");
            }
            int before = s.Cash;
            Select(g,i);
            Check(before==s.Cash && buys==s.ExpansionLevels && seat.Writes==buys && s.Hint==1, "overbought a finished expansion");
        }
        Check((s.Lead.Position-from).Length==0 && s.Lead.RunTo==Stop.Oven && s.Mate.RunTo==Stop.Counter && buys==12,
              "construction interrupted an order");
        foreach (var id in new[] { "landmark", "harbor-master" })
            for (int i=0;i<2;i++) Check(book.Awards.Count(x=>x==(i,id))==1,"shared build credit "+id);
        Check(!book.Awards.Any(x=>x.id=="full-pier") && book.Finds.Count==0,"unearned award");
        var solo = OpenPier(new Seat());
        solo.Restore(seat.Latest);
        Check(solo.S.Page==Page.Plans && solo.S.Chosen==(int)Plan.Seal && solo.S.ExpansionLevels==12 &&
              PizzaPierGame.Preview(seat.Latest).Contains("12/12"), "saved Plans owner");
        ClosePlans(solo);
        ClosePlans(g);
        Wait(g,340);
        Check(s.Lead.Hand>0 && s.Mate.Hand==0 && s.Lead.Position.X<-EdgeX && s.Mate.Position.X>EdgeX,"routes did not follow moving stations");
        var good = solo.CaptureCheckpoint();
        void Reject(Action<PierState> edit)
        {
            var bad = PierSave.Read(good);
            edit(bad);
            try { solo.Restore(PierSave.Write(bad)); throw new Exception("bad expansion checkpoint accepted"); }
            catch (InvalidDataException) { }
            Check(good.SequenceEqual(solo.CaptureCheckpoint()),"bad expansion restore replaced game");
        }
        Reject(t=>t.Rank[(int)Plan.Sub]=0);
        Reject(t=>t.Rank[(int)Plan.Seal]=4);
        Reject(t=>t.Lead.Position=new Spot(-EdgeX-t.West-.01f,0));
        Reject(t=>t.Mate.Position=new Spot(0,EdgeZ+t.North+.01f));
        Reject(t=>t.DropAt=new Spot(EdgeX+t.East+.1f,0));
        Reject(t=>t.Porter=new Spot(0,-EdgeZ-t.South-.01f));
        Reject(t=>t.Order(Stop.Palms).Open(5));
        Reject(t=>t.Order(Stop.Surf).Cooldown=1);
        Reject(t=>t.Lead.RunTo=(Stop)13);
        Reject(t=>t.Lead.RunTo=Stop.Sub);
        solo.Exit(); g.Exit();
        Console.WriteLine("PASS 12 consecutive expansions in one shopping session, owner pause, team awards, routes and malformed saves.");
    }

    static void HarborOrders()
    {
        for (int j=0;j<4;j++)
        {
            var stop = Stop.Surf+j;
            var baseSave = PizzaPierGame.Migrate(2,LegacyFixture(2,"complete"));
            var state = PierSave.Read(baseSave);
            state.Page = Page.Deck;
            state.Rank[(int)HarborPlan(stop)] = 1;
            state.Order(stop).Open(state.PartySize(stop));
            state.Cash = 10000; state.Combos = state.ComboLeft = 0;
            state.StaffHand = 0; state.StaffDelay = 24;
            state.Lead.Position = state.Site(stop);
            state.Lead.Hand = state.Lead.Drinks = state.Lead.Scoops = 1;
            state.Lead.RunTo = Stop.None; state.Lead.DashLeft = 0; state.Relayed = 0;
            state.Drop = Boost.None; state.NextDrop = 180; state.DropLife = 0;
            Array.Clear(state.Power,0,state.Power.Length); state.Power[0] = 60;
            var g = OpenPier(new Seat());
            g.Restore(PierSave.Write(state));
            var s = g.S;
            int pay = s.ScoopValue + s.CoinValue + 7+3*s.Level(Plan.Fizz) + 16+4*j + new[] {20,0,25,32}[j];
            pay += pay*s.Level(Plan.Ferris)/4;
            var site = Stop.None;
            g.Changed += e=> { if(e.Kind==ActionKind.Serve) site=e.Destination; };
            g.Tick(new InputFrame { MoveX=.5f },Dt);
            var order = s.Order(stop);
            Check(site==stop && s.Cash==10000+pay && order.Remaining==order.Size-1 && s.Lead.Hand==0,
                  "wrong delivery or specialty bonus "+stop);
            int remaining = order.Remaining;
            Select(g,(int)HarborPlan(stop));
            Check(order.Remaining==remaining && order.Size==remaining+1,"reopening a partial order "+stop);
            ClosePlans(g);
            for (int i=0;i<12 && order.Number==0;i++) Visit(g);
            Check(order.Number==1 && order.Cooldown>0,"could not finish a partial party "+stop);
            int left = order.Cooldown;
            Select(g,(int)HarborPlan(stop));
            Check(order.Cooldown==left && order.Remaining==0,"reopening a delivered order "+stop);
            ClosePlans(g);
            Wait(g,order.Cooldown);
            Check(order.Ready && order.Size==s.PartySize(stop) && order.Size==order.Remaining,"missing return visit "+stop);
            g.Exit();
        }
        Console.WriteLine("PASS Four destination payouts, specialty bonuses, partial orders, departures and larger returning parties.");
    }

    static void GuidedTrip(PizzaPierGame g)
    {
        var s = g.S;
        g.TickLocal(A, g.Paired ? A : default, Dt);
        int left = 22*Hz;
        while (s.Page==Page.Deck && (s.Lead.RunTo!=Stop.None || (g.Paired && s.Mate.RunTo!=Stop.None)) && --left>0)
            g.TickLocal(default,default,Dt);
        Check(left>0,"stalled route "+s.Lead.RunTo+" / "+s.Mate.RunTo);
    }

    // Buy the extensions early with actual sales and finish every timed event on the big floor.
    static void NewHarbor(bool paired)
    {
        var owner = new Seat();
        var book = new PairBook();
        var g = new PizzaPierGame();
        g.Start(paired ? TwoSeats(owner,book) : new GameContext(new PlayerSeat("one","Pat",3,17),owner,owner,owner,book));
        Plan[] path = { Plan.Tray,Plan.Oven,Plan.Surf,Plan.Wheels,Plan.Picnic,Plan.Basil,
            Plan.Sub,Plan.Twin,Plan.Fizz,Plan.Palms,Plan.Boat,Plan.Seal,Plan.Porter,Plan.Gull,
            Plan.Tray,Plan.Wheels,Plan.Oven,Plan.Tray,Plan.Wheels,Plan.Oven,
            Plan.Surf,Plan.Palms,Plan.Seal,Plan.Sub,Plan.Palms,Plan.Seal,Plan.Sub,Plan.Surf };
        int purchase = 0;
        for (int trip=0;trip<5500 && g.S.Rank.Sum()<112;trip++)
        {
            var s = g.S;
            int id = purchase<path.Length ? (int)path[purchase] : g.Recommended;
            bool race = id>=PizzaPierGame.Plans.Length;
            if (s.Challenge==Rush.None && (race || (g.Requirement(id)=="" && g.Price(id)<=s.Cash)))
            {
                int before = s.Rank.Sum();
                Select(g,id);
                if (race) Check(s.Challenge!=Rush.None && s.ExpansionLevels==12,"race on wrong floor");
                else
                {
                    Check(s.Rank.Sum()==before+1,"failed to buy "+id);
                    purchase++;
                    ClosePlans(g);
                }
                continue;
            }
            GuidedTrip(g);
            if (s.Page==Page.Won) Tap(g,new InputFrame { B=true });
            Check(s.Page==Page.Deck,$"missed race {s.Challenge}, score {s.Score}, pair {paired}");
        }
        Check(g.S.Boardwalk && purchase==112 && g.S.Medals==4 && g.Goal.Contains("Pier complete"),"could not complete expanded campaign");
        Check(g.S.Hired==4 && g.S.Seating==24 && g.S.Capacity==10 && g.S.Has(Plan.Fireworks),"missing business growth");
        foreach (var id in new[] {"dining-room","dream-team","fireworks","empire"})
            Check(book.Awards.Count(a=>a.id==id)==(paired?2:1),"missing award "+id);
        Check(g.S.Orders.Skip(4).All(t=>t.Number>0),"unreachable destination");
        foreach (string find in new[] { "yellow-sub","surf-shop","palm-cafe","seal-pool","patio-1","patio-2","patio-3","patio-4" })
            Check(book.Finds.Any(x=>x.id==find),"missing discovery "+find);
        var possible=Catalog.Games[PierIndex].Achievements.Select(a=>a.Id).Where(id=>id!="perfect-pass").ToHashSet();
        Check(possible.Count==20 && possible.SetEquals(book.Awards.Select(a=>a.id)), "missing award from expanded campaign");
        Check(book.Finds.Select(a=>a.id).Distinct().Count()==20,"campaign missed a unique discovery");
        Check(book.Awards.Distinct().Count()==book.Awards.Count && book.Finds.Distinct().Count()==book.Finds.Count, "duplicate passport stamp");
        var cold = OpenPier(new Seat());
        cold.Restore(owner.Latest);
        Check(PizzaPierGame.Preview(owner.Latest)=="24 patio seats · 5 servers","full business recap");
        Check(cold.S.Page==Page.Plans && cold.S.Rank.Sum()==112 && cold.S.Medals==4,"solo restore of final purchase");
        ClosePlans(cold);
        Visit(cold);
        Console.WriteLine($"PASS Empty {(paired?"pair":"solo")} kitchen through 112 tiers and four full-size races in {g.S.Ticks/Hz}s. " +
            $"Harbor orders {string.Join("/",g.S.Orders.Skip(4).Select(t=>t.Number))}. 20 awards, 20 discoveries. Cold solo resume.");
        cold.Exit(); g.Exit();
    }
}
