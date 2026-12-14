using System;
using System.IO;
using System.Linq;
using DotyArcade.Games.PizzaPier;
using DotyArcade.Sdk;
using static DotyArcade.Games.PizzaPier.PierState;

internal static partial class Program
{
    static void ServiceRoutes()
    {
        // A new source of pizza should never send a server on a longer trip.
        // On narrow piers the brick oven is already next door to two patios.
        for (int j=0;j<4;j++)
        for (int staff=1;staff<=3;staff++)
        for (int patio=1;patio<=3;patio++)
        {
            int lastSales=0;
            float lastRoute=float.PositiveInfinity;
            for (int cart=0;cart<=3;cart++)
            {
                var owner=new Seat();
                var game=OpenPier(owner, t=>{
                    ArrangeDocks(t,1<<(2*j));
                    t.Rank[(int)Plan.SurfDining+j]=patio;
                    t.Rank[(int)Plan.SurfTeam+j]=staff;
                    t.Rank[(int)Plan.BakeCart]=cart;
                    t.Order(Stop.SurfDining+j).Open(2*patio);
                    t.Runners[j].Position=t.Pantry(j);
                });
                var s=game.S;
                float route=(s.Pantry(j)-s.Site(Stop.SurfDining+j)).Length;
                Wait(game,300*Hz);
                int perPizza=12+22+8*patio;
                Check(route<=lastRoute && s.Cash>=lastSales && s.Cash==perPizza*s.StaffPies,
                    $"cart {cart} slowed patio {j} (level {patio}, staff {staff}) from {lastSales} to {s.Cash}");
                var saved=PierSave.Read(owner.Latest);
                Check(saved.StaffPies>0 && s.StaffPies-saved.StaffPies<24 && saved.Cash==perPizza*saved.StaffPies &&
                      owner.Writes==1+s.StaffPies/24, "idle staff did not checkpoint earnings");
                lastSales=s.Cash;
                lastRoute=route;
                game.Exit();
            }
        }

        // With Sky toss active both tables are in reach. Stay at the patio for
        // this test, then step onto the picnic for the inverse case.
        foreach (var table in new[] { Stop.PalmDining, Stop.Picnic })
        {
            var game=OpenPier(new Seat { IsGuest=true }, t=>{
                ArrangeDocks(t,16);
                t.Rank[(int)Plan.Picnic]=t.Rank[(int)Plan.PalmDining]=1;
                t.Order(Stop.Picnic).Open(3);
                t.Order(Stop.PalmDining).Open(2);
                t.Lead.Position=t.Site(table);
                t.Lead.Hand=2;
                t.Power[(int)Boost.Toss]=300;
            });
            game.Tick(new InputFrame { MoveX=.25f },Dt);
            var order=game.S.Order(table);
            Check(order.Remaining==order.Size-2 && game.S.Served==2,"Sky toss missed nearest table "+table);
            game.Exit();
        }
    }

    // Spend only on destinations, seating and hires. The original oven and two-pizza
    // tray must be enough to grow a crew, whichever side of the pier opens first.
    static void EarlyHires()
    {
        var sides = Enumerable.Range(0,4);
        var routes = from a in sides from b in sides from c in sides from d in sides
                     let order = new[] {a,b,c,d}
                     where order.Distinct().Count()==4 select order;
        int runs=0, resumes=0, earliest=int.MaxValue, latest=0;
        foreach (bool pair in new[] {false,true})
        foreach (var route in routes)
        {
            var owner = new Seat();
            var book = new PairBook();
            PizzaPierGame Open() => pair ? OpenPair(owner,book) : OpenPier(owner);
            var game = Open();
            int spent=0;
            foreach (int side in route)
            {
                foreach (var firstPlan in new[] {Plan.Surf,Plan.SurfDining,Plan.SurfTeam})
                {
                    int id=(int)firstPlan+side;
                    int cost=game.Price(id);
                    Check(game.Requirement(id)=="","blocked early purchase "+(Plan)id);
                    int trips=0;
                    while (game.S.Cash<cost && ++trips<=500) GuidedTrip(game);
                    int cash=game.S.Cash;
                    Select(game,id);
                    Check(game.S.Rank[id]==1 && game.S.Cash==cash-cost,"failed early sale "+(Plan)id);
                    spent+=cost;
                    var expected=game.CaptureCheckpoint();
                    game.Exit();
                    game=Open();
                    int reports=book.Reports, writes=owner.Writes;
                    game.Restore(owner.Latest);
                    Check(reports==book.Reports && writes==owner.Writes &&
                          expected.SequenceEqual(game.CaptureCheckpoint()),"cold purchase restore "+(Plan)id);
                    resumes++;
                    ClosePlans(game);
                }
                if (game.S.Hired==1)
                {
                    int seconds=(int)(game.S.Ticks/Hz);
                    earliest=Math.Min(earliest,seconds);
                    latest=Math.Max(latest,seconds);
                }
            }
            var s=game.S;
            Check(s.Hired==4 && s.Seating==8 && s.Built==12 && spent==11670 && !s.Won && s.Capacity==2,
                  "early hires depended on other upgrades");
            int startingCash=s.Cash, startingSales=s.StaffPies;
            var parties=s.Orders.Skip(8).Select(t=>t.Number).ToArray();
            Wait(game,90*Hz);
            Check(s.Cash>startingCash && s.StaffPies>startingSales &&
                  s.Orders.Skip(8).Select((t,i)=>t.Number>parties[i]).All(served=>served),
                  "an early server did not complete a party");
            Check(PizzaPierGame.Preview(owner.Latest)=="8 patio seats · 4 servers","early crew recap");
            game.Exit();
            runs++;
        }
        Check(runs==48 && resumes==576,"incomplete opening routes");
        Console.WriteLine($"PASS All 24 patio sequences solo and paired, {resumes} cold restores after shopping and four active servers with starter gear. First hire at {earliest}-{latest}s.");
    }

    static void DiningChecks()
    {
        EarlyHires();
        ServiceRoutes();
        Console.WriteLine("PASS Staff routes and autosaves over 144 five-minute shifts, and nearest delivery with Sky toss.");
        // No simulated player actions are needed for staff service. All stock for the
        // four new runners is separate, even when four parties order at the same time.
        var owner=new Seat();
        var book=new PairBook();
        var g=OpenPair(owner,book,s=>s.Cash=Ceiling/2);
        for (int j=0;j<4;j++)
        {
            Select(g,(int)Plan.Surf+j);
            for (int rank=1;rank<=3;rank++)
            {
                Select(g,(int)Plan.SurfDining+j);
                Check(g.S.Seating==6*j+2*rank && g.S.Order(Stop.SurfDining+j).Size==2*rank,"wrong seats");
                Select(g,(int)Plan.SurfTeam+j);
                Check(g.S.Hired==j+1 && g.S.Batch(j)==rank,"server missing");
                string servers=j==0 ? "1 server" : (j+1)+" servers";
                Check(PizzaPierGame.Preview(owner.Latest)==$"{6*j+2*rank} patio seats · {servers}",
                      "saved business preview does not match the tables and crew");
            }
        }
        for (int j=1;j<=3;j++)
        {
            Select(g,(int)Plan.BakeCart);
            Select(g,(int)Plan.Tips);
            Select(g,(int)Plan.Ads);
            Check(g.S.Batch(3)==3+j && g.S.HarborWait(Stop.Sub)==MaxWait(Stop.Sub)*(10-j)/10,"service upgrade");
        }
        Check(g.S.Orders.Skip(8).All(x=>x.Ready) && g.S.Seating==24 && g.S.StaffPies==0,"orders moved in shop");
        ClosePlans(g);
        var s=g.S;
        int before=s.Cash;
        Wait(g,3*Hz);
        var mid=g.CaptureCheckpoint();
        int reports=book.Reports;
        var mirror=OpenPair(new Seat(),new PairBook());
        mirror.Restore(mid);
        g.Pause();
        Wait(g,5*Hz);
        Check(mid.SequenceEqual(g.CaptureCheckpoint()),"staff worked during pause");
        g.Resume();
        Wait(g,27*Hz); Wait(mirror,27*Hz);
        Check(mirror.CaptureCheckpoint().SequenceEqual(g.CaptureCheckpoint()),"nondeterministic service after loading");
        Check(s.Orders.Skip(8).All(o=>o.Number>=2) && s.Served==0 && s.StaffPies>=48 && s.Stock[0]==2 &&
              s.Cash>before && reports==book.Reports,"missing independent workers or unearned human credit");
        int parties=s.Orders.Skip(8).Sum(o=>o.Number);
        Check(s.Cash-before==s.StaffPies*(s.CoinValue+46)+parties*45,"wrong staff sale or completed order tip");
        foreach (var t in s.Runners) Check(s.Contains(t.Position),"runner overboard");
        mirror.Exit();
        var good=g.CaptureCheckpoint();
        void Invalid(Action<PierState> edit)
        {
            var bad=PierSave.Read(good);
            edit(bad);
            try { g.Restore(PierSave.Write(bad)); throw new Exception("invalid staff state"); }
            catch (InvalidDataException) { }
            Check(good.SequenceEqual(g.CaptureCheckpoint()),"invalid staff state changed save");
        }
        Invalid(t=>t.Runners[0].Delay=91);
        Invalid(t=>t.Runners[1].Hand=7);
        Invalid(t=>t.Runners[2].Position=new Spot(t.Width,0));
        Invalid(t=>t.Order(Stop.PalmDining).Open(3));
        Invalid(t=>t.Rank[(int)Plan.Fireworks]=1);
        Invalid(t=> { t.Rank[(int)Plan.Sub]=0; t.Orders[5]=new Ticket(); });
        Invalid(t=> { t.Rank[(int)Plan.SealDining]=0; t.Orders[11]=new Ticket(); });
        g.Exit();

        // Last plate belongs to the chef who actually filled it. A server carrying
        // another pie must wait for a new party even if all three arrive together.
        book=new PairBook();
        g=OpenPair(new Seat(),book,t=>{
            ArrangeDocks(t,1);
            t.Rank[(int)Plan.SurfDining]=t.Rank[(int)Plan.SurfTeam]=t.Rank[(int)Plan.Tips]=1;
            t.Order(Stop.SurfDining).Open(2);
            t.Order(Stop.SurfDining).Remaining=1;
            t.Runners[0].Hand=t.Lead.Hand=t.Mate.Hand=1;
            t.Runners[0].Position=t.Lead.Position=t.Mate.Position=t.Site(Stop.SurfDining);
        });
        var manual=new InputFrame { MoveX=.25f };
        g.TickLocal(manual,manual,Dt);
        Check(g.S.Served==1 && g.S.StaffPies==0 && g.S.Cash==57 && g.S.Order(Stop.SurfDining).Number==1 &&
              g.S.Mate.Hand==1 && g.S.Runners[0].Hand==1 && book.Finds.SequenceEqual(new[]{(0,"patio-1")}),
              "final plate duplicated by chef or server");
        Wait(g,g.S.Order(Stop.SurfDining).Cooldown);
        Check(g.S.StaffPies==1 && g.S.Order(Stop.SurfDining).Remaining==1 && g.S.Runners[0].Hand==0,"lost carried meal");
        g.Exit();
        Console.WriteLine("PASS 24 seats, four independent servers, order tips, custom batches, hired saves, pauses and a three-way final plate.");
    }
}
