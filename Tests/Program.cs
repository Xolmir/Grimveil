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
    if(rescue){g.Potion=g.Hero;g.Step(.01f);g.Recall();}
    for(int j=0;j<690;j++)g.Step(1f/60);
    Check(rescue ? g.ExitOpen && g.Hero==g.Body : g.Phase==Phase.Defeat);
}
var sim=Start();
for(int i=0;i<12000 && sim.Phase==Phase.Fight;i++)
{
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
        Check(sim.NextRoom() && sim.Choose(0) && sim.Resolve==kept && sim.Health==hp);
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
Check(gate.Phase==Phase.Choice && gate.Room==1);
var time=gate.Time;
gate.Step(1);
Check(gate.Time==time && !gate.Choose(-1) && !gate.Choose(3));
Check(gate.Choose(1) && gate.Room==2 && !gate.Choose(0));
foreach(Gift gift in Enum.GetValues<Gift>())
{
    var test=Start();
    test.Kills=test.Goal;
    Check(test.NextRoom() && test.Offers.Distinct().Count()==3);
    test.Offers[0]=gift;
    Check(test.Choose(0));
    Check(gift switch {
        Gift.Blade=>test.Damage==19,
        Gift.Haste=>test.Delay<.55f,
        Gift.Heart=>test.Health==125 && test.MaxHealth==125,
        Gift.Armor=>test.Incoming(20)==15,
        Gift.Hourglass=>test.Duration==13,
        _=>test.Gifts.Contains(Gift.Ember)
    });
    test.Enemies.Add(new(new(60,250),false));
    test.Step(.05f);
    if(gift==Gift.Ember)Check(test.Resolve>.2f);
    test.Enemies.Clear();
    test.Kills=test.Goal;
    Check(test.NextRoom() && !test.Offers.Contains(gift));
    Check(test.Choose(2) && test.Gifts.Count==2 && test.Room==3);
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
Check(sim.Level==3 && sim.XP==0);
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
        // Her iki yan yol, orta koridor ve doğuş noktaları hasarsız geçilebilir.
        for(int y=155;y<600;y+=5)
            foreach(int x in new[]{30,180,330})Check(!Solid(new(x,y)));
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


