// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
using Grimveil;
using System.Numerics;
void Check(bool ok) { if(!ok) throw new Exception("Test failed"); }
Battle Start()=>new(42){Phase=Phase.Fight};
var b0=Start();
b0.Step(.2f);
Check(b0.Resolve==0);
b0.Enemies.Add(new(new(60,240),false));
b0.Step(.05f);
Check(b0.Resolve>0);
b0.Hit(15);
Check(b0.Resolve>12 && b0.Damage>15 && b0.Incoming(20)<20);
b0.Health=1; b0.Resolve=99;
b0.Hit(20);
Check(b0.Phase==Phase.Defeat && !b0.Active);
var lava=Start();
Vector2 Center(Battle.Tile t)=>new(t.X+t.W/2,t.Y+t.H/2);
lava.Hero=Center(lava.Tiles.First(t=>t.Kind=='L'));
lava.Step(.01f);
Check(lava.Health==92 && lava.Resolve==0);
Check(lava.Blocked(Center(lava.Tiles.First(t=>t.Kind=='B')),true));
Check(lava.Blocked(Center(lava.Tiles.First(t=>t.Kind=='P'))) && !lava.Blocked(Center(lava.Tiles.First(t=>t.Kind=='P')),true));
foreach(bool rescue in new[]{true,false})
{
    var g=Start();
    g.Enemies.Add(new(new(50,250),false));
    g.Resolve=99;
    g.Hit(20);
    Check(g.Active && g.Incoming(20)==2 && g.Damage==30);
    g.Recall(); Check(g.Active);
    g.Hit(2000);
    g.Enemies.Clear();
    g.Kills=g.Goal;
    g.Recall(); Check(g.Active && !g.ExitOpen);
    if(rescue){g.Potion=g.Hero;g.Step(.01f);Check(g.Returning>0);}
    for(int j=0;j<690;j++)g.Step(1f/60);
    Check(rescue ? g.ExitOpen && g.Hero==g.Body : g.Phase==Phase.Defeat);
}
var sim=Start();
int choices=0;
for(int i=0;i<12000 && sim.Phase is Phase.Fight or Phase.Choice;i++)
{
    if(sim.Phase==Phase.Choice)
    {
        choices++;
        if(choices==1)Check(sim.Room==1 && sim.Kills==3);
        Check(sim.Choose(0));
    }
    var mage=sim.Enemies.Find(e=>e.Caster);
    if(mage!=null)
    {
        Vector2 goal=mage.Pos;
        if(sim.Room==2 && sim.Hero.Y>360 && sim.Hero.X<221 && mage.Pos.Y<250)goal=new(180,350);
        else if(sim.Room==2 && sim.Hero.Y>250 && sim.Hero.X<226 && mage.Pos.Y<250)goal=new(185,225);
        var v=goal-sim.Hero;
        sim.Direction=v.Length()>(goal==mage.Pos?42:3)?Vector2.Normalize(v):Vector2.Zero;
    }
    else sim.Direction=Vector2.Zero;
    if(sim.Room==3 && sim.Enemies.Count>0 && sim.Enemies[0].Enraged)
    {
        var dest=sim.Hero.Y>418?new Vector2(130,412):
                 sim.Hero.Y>331?new Vector2(130,325):new Vector2(180,263);
        var delta=dest-sim.Hero;
        sim.Direction=delta.Length()>2?Vector2.Normalize(delta):Vector2.Zero;
    }
    sim.Step(1f/60);
    if(sim.ExitOpen)
    {
        float kept=sim.Resolve;
        int hp=sim.Health;
        Console.WriteLine($"Room {sim.Room} clear {hp} {kept}");
        Check(sim.NextRoom() && sim.Phase==Phase.Fight && sim.Resolve==kept && sim.Health==hp);
    }
}
Console.WriteLine($"End {sim.Room} {sim.Phase} {sim.Health} {sim.Time} {sim.Kills} {sim.Resolve}");
foreach(var e in sim.Enemies)Console.WriteLine(e.Pos);
Check(sim.Phase==Phase.Victory);
foreach(bool elite in new[]{false,true})
foreach(bool dodge in new[]{false,true})
foreach(int fps in new[]{30,60,120})
{
    var b=new Battle(42){Phase=Phase.Fight};
    var foe=new Enemy(b.Hero+new Vector2(45,0),elite);
    b.Enemies.Add(foe);
    for(int i=0;i<1.2f*fps;i++)
    {
        if(dodge && i>=fps*.5f) b.Direction=Vector2.UnitY;
        b.Step(1f/fps);
    }
    Check((b.Health==100)==dodge);
}
Console.WriteLine("Dodge checks passed");



var cross=new Enemy(new(180,235),true){Aim=new(180,340)};
Check(cross.InCross(new(180,550)) && cross.InCross(new(90,340)));
Check(!cross.InCross(new(200,360)) && !cross.InCross(new(196,356)) && cross.InCross(new(180,160)) && !cross.InCross(new(180,100)));
var gate=Start();
gate.Kills=4;
gate.Direction=-Vector2.UnitY;
for(int i=0;i<100;i++)gate.Step(1f/60);
Check(gate.Phase==Phase.Fight && gate.Room==2 && !gate.Choose(0));
foreach(Gift gift in Enum.GetValues<Gift>())
{
    var test=Start();
    test.GainXP(105);
    Check(test.Phase==Phase.Choice && test.Level==2 && test.XP==5 && test.Offers.Distinct().Count()==3);
    Check(!test.Choose(-1) && !test.Choose(3));
    test.Offers[0]=gift;
    Check(test.Choose(0) && test.Room==1 && !test.Choose(0));
    if(gift==Gift.Fury)test.Health=30;
    Check(gift switch {
        Gift.Blade=>test.Damage==20,
        Gift.Haste=>test.Delay<.55f,
        Gift.Heart=>test.Health==125 && test.MaxHealth==125,
        Gift.Armor=>test.Incoming(20)==15,
        Gift.Hourglass=>test.Duration==13,
        Gift.Boots=>test.Speed==170,
        Gift.Reach=>test.Reach==90,
        Gift.Fury=>test.Damage==22,
        Gift.Ember=>test.ChargeRate>1.3f,
        _=>test.Has(gift)
    });
    test.GainXP(95);
    Check(test.Phase==Phase.Choice && !test.Offers.Contains(gift));
    Check(test.Choose(2) && test.Gifts.Count==2);
}
Check(Start().Gifts.Count==0);
Console.WriteLine("Upgrade tests passed");
lava.Step(.02f);
Check(lava.Health==92);
for(int i=0;i<55;i++)lava.Step(1f/60);
Check(lava.Health<92);
Console.WriteLine("Foot contact, repeat damage, cross, walk-through passed");
foreach(bool crossAttack in new[]{false,true})
{
    var fight=Start();
    var boss=new Enemy(new(225,330),true){Boss=true,Cycle=crossAttack?1:0,Health=365,Windup=.21f,Aim=fight.Hero};
    fight.Enemies.Add(boss);
    for(int k=0;k<18;k++)fight.Step(1f/60);
    Check(boss.Health<360 && !boss.Enraged && boss.Swing>0 && boss.LastCross==crossAttack && fight.Health<100);
    int then=boss.Health;
    var locked=boss.Pos;
    for(int k=0;k<40;k++)fight.Step(1f/60);
    Check(!boss.Enraged && boss.Pos==locked && boss.Health<then);
    for(int k=0;k<30;k++)fight.Step(1f/60);
    Check(boss.Enraged);
}
Console.WriteLine("Phase change, impact and counter window passed");
Check(sim.Level==4 && sim.XP==0 && choices==3);
var grave=Start();
grave.Room=2;
grave.Kills=1;
grave.XP=25;
grave.Grave=new(75,350);
var caster=new Enemy(new(290,245),false){Necro=true};
grave.Enemies.Add(caster);
for(int t=0;t<95;t++)grave.Step(1f/60);
Check(caster.Spent && grave.Enemies.Count(e=>e.Raised)==1 && grave.Kills==0);
var raised=grave.Enemies.Single(e=>e.Raised);
grave.Hero=raised.Pos;
raised.Health=1;
grave.Step(.01f);
Check(grave.XP==25 && !grave.Enemies.Contains(raised));
var ranged=Start();
ranged.Enemies.Add(new Enemy(new(300,225),false){Mage=true});
for(int t=0;t<72;t++)ranged.Step(1f/60);
Check(ranged.Health<100);
Console.WriteLine("Ranged attack, revival, XP and level tests passed");
foreach(int fps in new[]{30,60,120})
foreach(bool green in new[]{false,true})
foreach(bool side in new[]{false,true})
{
    var arena=Start();
    var wizard=new Enemy(new(56,344),false){Mage=!green,Necro=green};
    arena.Enemies.Add(wizard);
    int pulses=0;
    arena.Sound=s=>{if(s=="pulse")pulses++;};
    arena.Step(1f/fps);
    Vector2 end=wizard.BeamEnd;
    Check(wizard.InBeam(arena.Hero) && wizard.InBeam(new(310,330)));
    Check(!wizard.InBeam(new(50,330)) && !wizard.InBeam(new(195,349)));
    arena.Hero+=new Vector2(0,45);
    for(int i=0;i<fps*.7f;i++)arena.Step(1f/fps);
    Check(wizard.BeamEnd!=end && wizard.InBeam(arena.Hero) && wizard.Windup<Enemy.LockedTime);
    end=wizard.BeamEnd;
    if(side)arena.Hero-=new Vector2(0,45);
    for(int i=0;i<fps*.3f;i++)arena.Step(1f/fps);
    Check(pulses==0 && arena.Health==100);
    for(int i=0;i<fps/2;i++)arena.Step(1f/fps);
    Check(arena.GreenBeam==green && end==wizard.BeamEnd && arena.ShotEnd==end && pulses==1);
    Check(side?arena.Health==100:arena.Health<100);
}
Console.WriteLine("Early tracking, late lock, one hit and sidestep passed");

var near=new Enemy(new(180,300),false){Mage=true};
near.BeginBeam(new(190,300));
Check(near.BeamEnd.X>200 && near.InBeam(new(190,300)));
var ritual=Start();
ritual.Room=2;
ritual.Kills=1;
ritual.Grave=ritual.Hero;
var priest=new Enemy(new(288,229),false){Necro=true};
ritual.Enemies.Add(priest);
int shots=0;
ritual.Sound=s=>{if(s=="pulse")shots++;};
for(int i=0;i<91;i++)ritual.Step(1f/60);
Check(priest.Spent && shots==0 && ritual.Health==100);
Console.WriteLine("Close aim and harmless revival passed");

foreach(bool necro in new[]{true,false})
foreach(int fps in new[]{30,60,120})
{
    var world=Start();
    var caster2=new Enemy(new(270,330),false){Mage=!necro,Necro=necro,Cycle=4,Health=500};
    world.Enemies.Add(caster2);
    for(int i=0;i<fps/2;i++)world.Step(1f/fps);
    Check(caster2.Pos.X>290 && caster2.Windup==0 && !world.Blocked(caster2.Pos));
    var corner=Start();
    corner.Hero=new(240,330);
    var wall=new Enemy(new(338,330),false){Mage=!necro,Necro=necro,Cycle=2};
    corner.Enemies.Add(wall);
    for(int i=0;i<fps/4;i++)corner.Step(1f/fps);
    Check(Math.Abs(wall.Pos.Y-330)>8 && wall.Windup==0);
    var stay=Start();
    var far=new Enemy(new(300,220),false){Mage=!necro,Necro=necro,Cycle=2};
    stay.Enemies.Add(far);
    for(int i=0;i<fps*3;i++)stay.Step(1f/fps);
    Check(far.Cycle==3 && far.Pos==new Vector2(300,220) && far.Windup<=0);
}
Console.WriteLine("Both casters: retreat, lateral escape, no chase after two shots, cooldown passed");


var layouts=new HashSet<string>();
for(int seed=0;seed<250;seed++)
{
    var world=new Battle(seed);
    for(int room=1;room<=3;room++)
    {
        world.Room=room;
        layouts.Add(string.Join(";",world.Tiles.Select(t=>t.ToString())));
        bool Solid(Vector2 pos)=>world.Blocked(pos) || world.Tiles.Any(t=>t.Kind=='L' &&
            t.Burns(pos+new Vector2(0,30)));
        // Orta koridor ve doğuş noktaları hasarsız geçilebilir.
        for(int y=155;y<600;y+=5)
            Check(!Solid(new(180,y)));
        foreach(var point in new Vector2[]{new(180,330),new(180,490),new(180,216),new(42,225),new(307,228),new(295,215),new(48,510),new(310,505)})
            Check(!Solid(point));
        for(int i=0;i<world.Tiles.Length;i++)
        for(int j=i+1;j<world.Tiles.Length;j++)
        {
            var a=world.Tiles[i];var b=world.Tiles[j];
            Check(a.X+a.W+40<b.X || b.X+b.W+40<a.X || a.Y+a.H+40<b.Y || b.Y+b.H+40<a.Y);
        }
    }
}
Check(layouts.Count==750);
var limits=Start();
limits.Bottom=682;
limits.Direction=Vector2.UnitY;
for(int i=0;i<150;i++)limits.Step(1f/60);
Check(limits.Hero.Y==682);
var beamTest=new Enemy(new(56,344),false){Mage=true};
beamTest.BeginBeam(new(180,330));
Check(beamTest.InBeam(new(180,344)) && !beamTest.InBeam(new(180,346)));
Console.WriteLine("750 layouts, corridors, spawn points, extended area and beam width passed");

foreach(int fps in new[]{30,60,120})
{
    var g=Start();
    var vent=g.Tiles.First(t=>t.Kind=='L');
    var contact=Center(vent);
    g.Hero=contact-new Vector2(0,30);
    g.Step(1f/fps);
    Check(g.Health==100 && !g.OnLava(vent));
    g.Hero=contact;
    g.Step(1f/fps);
    Check(g.Health==92 && g.LastLoss==8 && g.DamageTaken==8 && g.Source=="Lav");
    g.Remaining=2;
    g.Body=new(180,330);
    g.Kills=g.Goal;
    for(int i=0;i<fps*3;i++)g.Step(1f/fps);
    Check(g.Health==92 && !g.Active && g.Hero==g.Body);
    var ram=Start();
    var foe=new Enemy(new(180,210),true);
    ram.Enemies.Add(foe);
    ram.Step(1f/fps);
    Check(foe.Rush && foe.Windup>0 && foe.DashEnd.Y>330);
    for(int i=0;i<fps*1.4;i++)ram.Step(1f/fps);
    Check(foe.Pos==foe.DashEnd && ram.DamageTaken>0 && foe.Recovery>0);
    var soul=Start();
    soul.Enemies.Add(new(new(40,200),false));
    soul.Resolve=99;
    soul.Hit(14);
    soul.Hit(2000);
    soul.Step(.1f);
    soul.Potion=soul.Hero;
    soul.Step(.1f);
    Check(soul.DamageTaken==100 && soul.Souls==1 && soul.Rescues==1 && soul.Healing==30 && soul.ZeroTime>=.19f);
}
Console.WriteLine("Lava edge, flight, landing, ram, counters passed");

var mid=Start();
mid.Remaining=4;
mid.Direction=Vector2.UnitX;
var attacking=new Enemy(new(220,330),false){Windup=.64f};
mid.Enemies.Add(attacking);
mid.Enemies.Add(new(new(180,335),false){Health=1});
mid.XP=80;
mid.Step(.02f);
Check(mid.Phase==Phase.Choice && mid.Level==2 && mid.XP==20 && mid.Enemies.Count==1);
var snapshot=(mid.Hero,mid.Time,mid.Remaining,attacking.Windup,mid.Health,mid.Slash);
mid.Step(20);
Check(snapshot==(mid.Hero,mid.Time,mid.Remaining,attacking.Windup,mid.Health,mid.Slash));
Check(mid.Choose(1) && mid.Room==1 && mid.Direction==Vector2.Zero);
mid.Step(.02f);
Check(mid.Time>snapshot.Time && attacking.Windup<snapshot.Windup);
Console.WriteLine("Midfight level freezes spirit and pending attacks, resumes same room");
foreach(var role in Enum.GetValues<Role>())
foreach(var relic in Enum.GetValues<Relic>())
{
    var g=new Battle(42,role,relic){Phase=Phase.Fight};
    Check(g.Health==g.MaxHealth && g.MaxHealth==(g.Hunter?70:100)-(relic==Relic.Fang?20:0));
    Check(g.Damage==(g.Hunter?11:15) && g.Gifts.Count==0);
    Check(g.Incoming(20)==(relic==Relic.Coal?24:20));
    Check(g.ChargeRate==(relic==Relic.Coal?1.5f:1));
    var enemy=new Enemy(new(180,222),false);
    Check((g.Against(enemy)<g.Damage)==(relic==Relic.Crown));
    Check((g.Against(new Enemy(new(180,220),true))>g.Damage)==(relic==Relic.Crown));
    g.Enemies.Add(enemy);
    g.Step(.01f);
    Check((enemy.Health<45)==g.Hunter);
    g.Remaining=3;
    g.Health=0;
    g.Direction=Vector2.UnitY;
    g.Step(.01f);
    Check((g.Surge>0)==g.Hunter);
    Check(g.Damage==(g.Hunter?22:30)*(relic==Relic.Judas?3:1));
    g.Potion=g.Hero;
    g.Step(.01f);
    Check(g.Health==(relic==Relic.Judas?15:30));
    var kill=new Battle(1,role,relic){Phase=Phase.Fight,Remaining=3,Health=20};
    kill.Enemies.Add(new(new(180,355),false){Health=1});
    kill.Step(.01f);
    Check(kill.Health==(relic==Relic.Fang?25:20));
    Check((kill.Remaining>4)==(relic==Relic.Clock));
}
Console.WriteLine("12 loadouts and all relic effects passed");
var drops=new HashSet<bool>();
for(int seed=0;seed<50;seed++)
{
    var g=new Battle(seed){Room=2,Phase=Phase.Fight,Kills=2,Remaining=4,Health=0};
    g.Enemies.Add(new(new(180,380),true){Health=1});
    g.Step(.01f);
    Check(g.Active && g.Health==0 && g.Clear && (g.Potion.HasValue!=g.Shard.HasValue));
    drops.Add(g.Potion.HasValue);
    g.Hero=new(180,380);
    g.Step(.01f);
    Check(g.Health==30 || (g.Health==0 && g.Shards==1 && !g.CanReturn));
}
Check(drops.Count==2);
var audio=new HashSet<string>();
foreach(var foe in new Enemy[]{new(new(180,365),false),new(new(180,365),false){Mage=true},new(new(180,365),false){Necro=true},new(new(180,365),true),new(new(180,365),true){Boss=true,Enraged=true}})
{
    var g=Start();
    g.Sound=name=>audio.Add(name);
    foe.Cycle=1; // Bekçinin yakın vuruşu
    foe.Health=20;
    foe.Windup=.01f;
    g.Enemies.Add(foe);
    for(int i=0;i<54;i++)
    {
        if(foe.Caster)g.Hero=foe.Pos-new Vector2(0,32);
        g.Step(1f/60);
    }
    foreach(var suffix in new[]{"_strike","_hit","_down"})Check(audio.Contains(foe.Voice+suffix));
}
Console.WriteLine("Both boss rewards, spirit recovery and all 15 enemy audio events passed");

var chainLevels=Start();
chainLevels.GainXP(1020);
for(int i=0;i<10;i++)
{
    Check(chainLevels.Phase==Phase.Choice && chainLevels.Offers.Distinct().Count()==3);
    Check(chainLevels.Choose(1));
}
Check(chainLevels.XP==20 && chainLevels.Level==11 && chainLevels.Phase==Phase.Fight);
var bind=Start();
bind.Remaining=5;
var pinned=new Enemy(new(270,330),false){Mage=true};
bind.Enemies.Add(pinned);
bind.Step(.01f);
var held=pinned.Pos;
bind.Step(.1f);
Check(held==pinned.Pos);
Console.WriteLine("Consecutive levels and soul tether passed");

// B2: boss sınırları, hareketli hedef ve kilitli zincir.
Battle Gate(int fps)
{
    var arena=new Battle(42,campaign:true){Phase=Phase.Fight,Room=5,Hero=new(180,490)};
    for(int i=0;i<fps*1.55f;i++)arena.Step(1f/fps);
    Check(arena.Tiles.Length==0 && arena.Enemies.Single().Executioner);
    return arena;
}
foreach(int fps in new[]{30,60,120})
{
    var arena=Gate(fps);
    var boss=arena.Enemies.Single();
    Check(boss.Move==GateMove.Hook && boss.Windup>0 && boss.InGateAttack(arena.Hero));
    var pin=boss.HookEnd;
    arena.Direction=Vector2.UnitX;
    while(boss.Windup>0)arena.Step(1f/fps);
    Check(boss.HookEnd==pin && arena.Health==100 && boss.Recovery>=1.69f && boss.Missed);
    Check(arena.PullTime==0);
    arena=Gate(fps);
    boss=arena.Enemies.Single();
    while(boss.Windup>0)arena.Step(1f/fps);
    Check(arena.PullTime>0 && !boss.Missed && arena.Health==100);
    while(arena.PullTime>0)arena.Step(1f/fps);
    Check(Math.Abs(Vector2.Distance(arena.Hero,boss.Pos)-38)<.2f);
    for(int j=0;j<fps/4;j++)arena.Step(1f/fps);
    Check(boss.Move==GateMove.Cleave && boss.Windup>0);
    boss.Health=Enemy.GateHealth/2;
    while(boss.Windup>0)arena.Step(1f/fps);
    Check(arena.Health<100 && arena.Source=="Balta" && !boss.Enraged);
    for(int j=0;j<fps*5 && boss.Move!=GateMove.Quake;j++)arena.Step(1f/fps);
    Check(boss.Enraged && boss.Move==GateMove.Quake);
    Check(!boss.InGateAttack(boss.Pos) && boss.InGateAttack(boss.Pos+new Vector2(100,0)));
    Check(!boss.InGateAttack(boss.Pos+new Vector2(155,0)));
    var hp=arena.Health;
    while(boss.Windup>0)arena.Step(1f/fps);
    Check(arena.Health==hp);
}
Console.WriteLine("Hook, miss recovery, pull, axe, enrage and quake passed");
for(int seed=0;seed<250;seed++)
{
    var g=new Battle(seed,campaign:true);
    for(int r=1;r<=20;r++)
    {
        g.Room=r;
        Check(g.Tiles.Any(t=>t.Kind=='L')==(r is 4 or 11 or 12 or 13 or 14));
        if(g.TrialShard is Vector2 q)Check(!g.Blocked(q) && !g.Tiles.Any(t=>t.Burns(q+new Vector2(0,30))));
        if(r%5==0)Check(g.Tiles.Length==0);
        foreach(var t in g.Tiles.Where(t=>t.Kind=='L'))
        {
            var drop=g.DropPoint(Center(t));
            var visible=g.DropPoint(Center(t)+new Vector2(0,30));
            Check(!g.Tiles.Any(x=>x.Kind=='L' && x.Contains(visible-new Vector2(0,30),18)));
            Check(!g.Blocked(drop) && !g.Tiles.Any(x=>x.Burns(drop+new Vector2(0,30))));
        }
        foreach(var point in new Vector2[]{new(45,225),new(310,215),new(48,535),new(310,535),new(180,205)})
            Check(!g.Blocked(point) && !g.Tiles.Any(t=>t.Burns(point+new Vector2(0,30))));
        for(int y=110;y<=600;y+=4)
            Check(!g.Blocked(new(180,y)) && !g.Tiles.Any(t=>t.Burns(new(180,y+30))));
    }
}
Console.WriteLine("20 floor geometries verified with 250 seeds");
foreach(Role role in Enum.GetValues<Role>())
foreach(int runSeed in new[]{42,91,3,69,178})
{
    var g=new Battle(runSeed,role,campaign:true){Phase=Phase.Fight};
    int levels=0, floors=1;
    bool sawHook=false;
    for(int step=0;step<60*900;step++)
    {
        if(g.Phase==Phase.Choice)
        {
            levels++;
            Check(g.Mark(runSeed%3) && g.Confirm());
        }
        if(g.Phase!=Phase.Fight)break;
        sawHook|=g.Enemies.Any(e=>e.Jailer && e.Move==GateMove.Hook);
        var chase=g.Enemies.FirstOrDefault(e=>e.Caster)??g.Enemies.FirstOrDefault();
        Vector2 goal=g.Hero;
        if(g.Clear)
        {
            if(g.Potion is Vector2 v)goal=v;
            else if(g.Shard is Vector2 fragment)goal=fragment;
            else if(g.ExitOpen)goal=new(180,110);
        }
        else if(chase!=null && Vector2.Distance(chase.Pos,g.Hero)>40)goal=chase.Pos;
        var dir=g.RouteTo(g.Hero,goal)-g.Hero;
        g.Direction=dir/Math.Max(4,dir.Length());
        g.Step(1f/60);
        if(g.Room>floors)
        {
            if(runSeed==42)Console.WriteLine($"{role} cleared {floors} at {g.Time:0.0}s with {g.Health} HP");
            floors++;
        }
    }
    Console.WriteLine($"{role} {g.Phase} room={g.Room}, lvl={g.Level}, kills={g.Defeated}, HP={g.Health}, time={g.Time:0.0}s at {g.Hero}");
    foreach(var e in g.Enemies)Console.WriteLine($"remaining {e.Voice} {e.Pos}");
    Check(g.Phase==Phase.Defeat || (g.Phase==Phase.Victory && floors==20 && g.Bosses==4 && levels>=20));
    if(runSeed==42)Check(g.Phase==Phase.Victory && sawHook);
}
foreach(int fps in new[]{30,60,120})
{
    var duel=Gate(fps);
    var e=duel.Enemies.Single();
    while(e.Move!=GateMove.Cleave && duel.Time<5)duel.Step(1f/fps);
    Check(e.Move==GateMove.Cleave);
    for(int j=0;j<fps/2;j++)duel.Step(1f/fps);
    duel.Direction=Vector2.UnitX;
    while(e.Windup>0)duel.Step(1f/fps);
    Check(duel.Health==100);
    duel.Direction=Vector2.Zero;
    duel.Hero=e.Pos+new Vector2(110,0);
    e.Recovery=0;
    e.Enraged=true;
    e.Cycle=2;
    duel.Step(1f/fps);
    Check(e.Move==GateMove.Quake);
    while(e.Windup>0)duel.Step(1f/fps);
    Check(duel.Source=="Artçı halka" && duel.Health<100);
}
foreach(bool active in new[]{true,false})
{
    var g=new Battle(50,campaign:true){Room=4,Phase=Phase.Fight,Remaining=active?4:0};
    g.Hero=g.TrialShard!.Value;
    g.Step(.01f);
    Check(g.TrialClaimed && !g.TrialShard.HasValue && g.Shards==1);
    Check(g.Health==100 && !g.Tiles.Any(t=>t.Burns(g.Feet)));
    g.Step(.01f);
    Check(g.Shards==1);
}
foreach(bool heal in new[]{true,false})
{
    var g=Gate(60);
    var foe=g.Enemies.Single();
    g.Hero=foe.Pos+new Vector2(0,50);
    g.Remaining=.5f;
    g.Health=0;
    g.Body=new(180,390);
    foe.Health=1;
    g.Step(.01f);
    Check(g.Clear && g.Active && g.Phase==Phase.Fight && !g.ExitOpen);
    if(heal)g.Potion=g.Hero;
    for(int k=0;k<80;k++)g.Step(1f/60);
    Check(heal?g.ExitOpen:g.Phase==Phase.Defeat);
}
Console.WriteLine("Late axe dodge, shockwave hit, forge reward and final soul outcomes passed");

var poolSeen=new HashSet<Gift>();
for(int seed=0;seed<100;seed++)
{
    var g=new Battle(seed,campaign:true){Phase=Phase.Fight};
    for(int n=0;n<25;n++)
    {
        g.GainXP(100);
        Check(!g.Confirm() && !g.Mark(-1) && g.Picked==-1 && g.Offers.Distinct().Count()==3);
        foreach(var talent in g.Offers)
        {
            Check(!g.Has(talent));
            poolSeen.Add(talent);
        }
        if(g.Level%4==0 && n<12)Check(g.Offers.Any(x=>Battle.Library[(int)x].Tier>=2));
        Check(g.Mark(2) && g.Mark(1));
        g.Step(5);
        Check(g.Phase==Phase.Choice && g.Time==0 && g.Gifts.Count==n && g.Picked==1);
        var pick=g.Offers[1];
        Check(g.Confirm() && !g.Confirm() && g.Gifts.Last()==pick);
    }
}
Check(poolSeen.Count==30 && Battle.Library.Length==30 && Battle.Library.Select(t=>t.Tier).Distinct().Count()==5);
Console.WriteLine("2500 two-step choices, rarity guarantee, all 30 talents and 5 tiers passed");
foreach(int level in new[]{15,20})
foreach(int fps in new[]{30,60,120})
{
    var g=new Battle(212,campaign:true){Phase=Phase.Fight,Room=level,Hero=new(180,490)};
    for(int i=0;i<2*fps;i++)g.Step(1f/fps);
    var e=g.Enemies.Single();
    Check(e.Special);
    e.Health=e.MaxLife/2;
    for(int i=0;i<fps*8 && !e.Enraged;i++)g.Step(1f/fps);
    Check(e.Enraged);
    e.Aim=new(180,300);
    e.Pattern=Pattern.Web;
    Check(e.InPattern(e.Aim) && !e.InPattern(new(220,300)));
    e.Pattern=Pattern.Slash;
    Check(e.InPattern(new(200,320)) && !e.InPattern(new(240,300)));
    e.Pattern=Pattern.Pulse;
    Check(!e.InPattern(e.Aim) && e.InPattern(new(280,300)));
    g.Remaining=3;g.Health=0;g.Body=g.Hero;
    g.Hero=e.Pos+new Vector2(0,40);
    e.Health=1;
    for(int i=0;i<fps && !g.Clear;i++)g.Step(1f/fps);
    Check(g.Clear && !g.CanReturn && g.Phase==Phase.Fight);
    g.Potion=g.Hero;
    g.Step(.01f);
    Check(g.Returning>0);
    for(int i=0;i<fps;i++)g.Step(1f/fps);
    Check(level==20?g.Phase==Phase.Victory:g.ExitOpen);
}
Console.WriteLine("Ash and bell bosses, phase changes, final recovery passed");
foreach(int fps in new[]{30,60,120})
{
    foreach(int floor in new[]{1,2})
    {
        var archer=new Battle(42,Role.Hunter,campaign:true){Phase=Phase.Fight,Room=floor,Hero=new(50,240)};
        var mark=new Enemy(new(50,370),false){Rooted=1};
        archer.Enemies.Add(mark);
        archer.Step(1f/fps);
        Check((mark.Health<45)==(floor==2));
        if(floor==1)
        {
            Check(archer.Blocked(new(109,285)) && archer.Blocked(new(38,345)));
            Check(!archer.Blocked(new(120,285)) && !archer.Blocked(new(38,355)));
            archer.Direction=Vector2.UnitY;
            for(int frame=0;frame<fps/2;frame++)archer.Step(1f/fps);
            Check(archer.Hero.Y<=254 && archer.Hero.Y>246);
        }
    }
}
Console.WriteLine("Arrows cross pits only, walls stop the helmet and flanks at 30/60/120 fps");
{
    string saved="";
    var book=new Monuments(){Save=s=>saved=s};
    Check(!book.Open(Relic.Fang) && !book.Open(Relic.Judas) && !book.Open(Relic.Crown));
    Check(book.Open(Relic.Coal) && book.Open(Relic.Clock) && book.Open(Relic.None));
    var g=Start();
    g.Journal=book;
    g.Health=0;g.Remaining=3;g.Potion=g.Hero;
    g.Step(.01f);
    Check(book.Open(Relic.Judas) && book.Notices.Dequeue()==1);
    book.Kill(g,new(g.Hero,false){Raised=true});
    Check(book.Counts[0]==0);
    for(int i=0;i<5;i++)
    {
        var world=Start();
        world.Journal=book;
        world.Enemies.Add(new(world.Hero,false){Necro=true,Reviving=true,Windup=1,Health=1});
        world.Step(.01f);
    }
    Check(book.Done(3) && book.Notices.Dequeue()==3);
    var boss=new Enemy(g.Hero,true);
    g.DamageTaken=6;
    book.Kill(g,boss);
    Check(!book.Done(2));
    g.EntryDamage=6;
    for(int i=0;i<60;i++)book.Kill(g,boss);
    Check(book.Notices.Dequeue()==2 && book.Notices.Dequeue()==0);
    book.Track(g);
    Check(!book.Done(4) && book.Floor==0);
    var win=new Battle(42,campaign:true){Phase=Phase.Victory,Time=245,Room=20};
    book.Track(win);
    win.Time=321;
    book.Track(win);
    Check(book.Notices.Dequeue()==4 && book.Notices.Count==0);
    var restored=new Monuments(saved);
    Check(restored.Notices.Count==0 && restored.Floor==20 && restored.BestSeconds==245);
    Check(Enum.GetValues<Relic>().All(restored.Open) && Enumerable.Range(0,5).All(restored.Done));
    Check(!new Monuments("broken").Open(Relic.Crown));
}
Console.WriteLine("5 monuments, queued notices, relic gates, best time and save reload passed");
foreach(int fps in new[]{30,60,120})
{
    float dt=1f/fps;
    foreach(bool walk in new[]{false,true})
    {
        var g=new Battle(42,campaign:true){Phase=Phase.Fight,Resolve=99.99f,XP=60,Kills=3};
        g.Gifts.Add(Gift.Advance);
        int rises=0;
        g.Sound=s=>{if(s=="rise")rises++;};
        g.Enemies.Add(new(g.Hero+new Vector2(5,0),false){Health=1});
        g.Step(dt);
        Check(g.StoredSoul && g.Phase==Phase.Choice && g.Level==2 && g.XP==0 && rises==0);
        Check(!g.NextRoom() && g.Mark(1) && g.Confirm());
        for(int i=0;i<2*fps;i++)g.Step(dt);
        Check(g.StoredSoul && g.Resolve==100 && !g.Active && rises==0);
        if(walk){g.Hero=new(180,125);g.Direction=-Vector2.UnitY;g.Step(dt);}
        else Check(g.NextRoom());
        Check(g.Room==2 && g.Active && g.Remaining==g.Duration && g.Body==new Vector2(180,490));
        Check(rises==1 && g.Souls==1 && g.Resolve==0 && !g.StoredSoul);
    }
    var lastStanding=new Battle(42,campaign:true){Phase=Phase.Fight,Resolve=99,Kills=3};
    lastStanding.Enemies.Add(new(new(180,210),false){Health=500,Rooted=3});
    lastStanding.Hit(12);
    for(int i=0;i<fps-1;i++)lastStanding.Step(dt);
    Check(!lastStanding.Active && lastStanding.Resolve==100);
    lastStanding.Step(dt);
    Check(lastStanding.Active && lastStanding.Souls==1);
    foreach(int room in new[]{5,10,15,20})
    {
        var fight=new Battle(42,campaign:true){Phase=Phase.Fight,Room=room,Resolve=99};
        fight.Enemies.Add(new(new(180,204),true){Boss=room!=10});
        fight.Hit(12);
        Check(fight.Active && fight.Souls==1);
    }
}
Console.WriteLine("Final hit + level choice + stored soul, both exits, one-second grace and four bosses passed at 30/60/120 fps");

foreach(bool choice in new[]{false,true})
{
    var g=new Battle(42,campaign:true){Phase=Phase.Fight,Remaining=6,Body=new(180,480),Kills=3,XP=choice?60:0};
    g.Enemies.Add(new(g.Hero+new Vector2(0,40),false){Health=1});
    g.Step(.01f);
    if(choice)Check(g.Phase==Phase.Choice && g.Choose(1));
    Check(!g.Active && g.Returning>0 && !g.ExitOpen);
    for(int i=0;i<40;i++)g.Step(1f/60);
    Check(g.Hero==g.Body && g.ExitOpen);
}
Console.WriteLine("Automatic soul return with and without simultaneous choice passed");
