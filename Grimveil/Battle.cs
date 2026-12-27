// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
using System.Numerics;
namespace Grimveil;

public enum Phase { Menu, Fight, Victory, Defeat, Choice }
public enum Role { Knight, Hunter }
public enum Relic { None, Judas, Clock, Fang, Crown, Coal }
public partial class Enemy(Vector2 position, bool elite)
{
    public Vector2 Pos = position;
    public bool Elite = elite, Boss, Enraged;
    public int Cycle;
    public bool Ram => Elite && !Boss;
    public bool Rush => Ram && Cycle%2==0;
    public bool LastRush;
    public float Dash;
    public Vector2 DashStart, DashEnd;
    public bool Cross => Boss && !Executioner && !Special && Cycle%2==1;
    public int MaxLife=elite?480:45;
    public bool Wounded;
    public int Health = elite ? 480 : 45;
    public bool LastCross, Mage, Necro, Raised, Spent, Reviving;
    public bool Retreating;
    public string Voice=>Executioner?"ram":Boss?"king":Elite?"ram":Necro?"grave":Mage?"mage":"monk";
    public bool Caster=>Mage || Necro;
    public bool CastingBeam=>Caster && !Reviving;
    public float Recovery,Rooted;
    public float Cooldown, Flash, Windup, Swing;
    public Vector2 Aim, BeamStart, BeamEnd;
    public const float ChargeTime=1.12f;
    public const float LockedTime=.5f, BeamRadius=15;
    public void BeginBeam(Vector2 target)
    {
        Windup=ChargeTime;
        AimBeam(target);
    }
    public void AimBeam(Vector2 target)
    {
        Aim=target;
        float reach=Math.Clamp((Vector2.Distance(target,Pos)-12)/42,0,1);
        BeamStart=Pos+new Vector2(target.X>=Pos.X?26:-26,-14)*reach;
        var delta=target-BeamStart;
        if(delta.LengthSquared()<1)delta=target-Pos;
        if(delta.LengthSquared()<1)delta=Vector2.UnitY;
        var dir=Vector2.Normalize(delta);
        float length=800;
        if(Math.Abs(dir.X)>.0001f)length=Math.Min(length,((dir.X>0?360:0)-BeamStart.X)/dir.X);
        if(Math.Abs(dir.Y)>.0001f)length=Math.Min(length,((dir.Y>0?Bottom:Top)-BeamStart.Y)/dir.Y);
        BeamEnd=BeamStart+dir*length;
    }
    public bool InBeam(Vector2 point)
    {
        var line=BeamEnd-BeamStart;
        float u=Vector2.Dot(point-BeamStart,line)/Math.Max(.001f,line.LengthSquared());
        return u>=0 && u<=1 && Vector2.DistanceSquared(BeamStart+u*line,point)<=BeamRadius*BeamRadius;
    }
    public float Warning => Cross ? 1.35f : Elite ? 1.1f : .9f;
    public const float Width=19, Top=110, Bottom=780, Safe=5;
    public bool InCross(Vector2 point)
    {
        var d=Vector2.Abs(point-Aim);
        return (point.Y>Top+Safe && point.Y<Bottom-Safe && d.X<Width-Safe)
            || (point.X>Safe && point.X<360-Safe && d.Y<Width-Safe);
    }
    public float Radius => Elite ? 40 : 31;
}
public partial class Battle
{
    public Phase Phase;
    public record struct Tile(int X,int Y,int W,int H,char Kind)
    {
        public bool Burns(Vector2 foot)=>Kind=='L' && Contains(foot-new Vector2(0,30));
        public bool Contains(Vector2 p,float margin=0) =>
            p.X>X-margin && p.X<X+W+margin && p.Y>Y-margin && p.Y<Y+H+margin;
    }
    // Aynı sınırlar şövalye, büyücü ve diğer düşmanlar için geçerli.
    public float Bottom=600;
    public const float Left=22, Right=338, North=110;
    public bool Inside(Vector2 p)=>p.X>=Left && p.X<=Right && p.Y>=North && p.Y<=Bottom;
    readonly Tile[][] maps;
    readonly Random random;
    public readonly Role Role;
    public readonly Relic Relic;
    public bool Hunter=>Role==Role.Hunter;
    public Battle(int? seed=null, Role role=Role.Knight, Relic relic=Relic.None, bool campaign=false)
    {
        Campaign=campaign;
        maps=new Tile[FloorCount][];
        Role=role;
        Relic=relic;
        Health=MaxHealth;
        random=seed.HasValue?new Random(seed.Value):Random.Shared;
        for(int room=0;room<FloorCount;room++)maps[room]=Layout(random,room,campaign);
    }
    static Tile[] Layout(Random rng,int room,bool campaign)
    {
        if(campaign)return Lines(room+1);
        // Prova da aynı taş sıralarını kullanır. Kuzey yolu her dizilimde açıktır.
        char[] banks=room switch {0=>['B','P','L'],1=>['P','B','B'],_=>['L','P','B']};
        rng.Shuffle(banks);
        Tile[] layout=new Tile[3];
        for(int i=0;i<3;i++)
        {
            int length=rng.Next(3,7)*24;
            int y=i switch{0=>rng.Next(255,282),1=>rng.Next(384,427),_=>rng.Next(536,557)};
            layout[i]=new(rng.Next(2)==0?0:360-length,y,length,24,banks[i]);
        }
        return layout;
    }
    public Tile[] Tiles=>maps[Room-1];
    float lava;

    public Vector2 Feet=>Hero+new Vector2(0,30);
    public bool OnLava(Tile t)=>!Active && Returning<=0 && t.Burns(Feet);
    // Taşın üst yüzeyi ayak hizasından 18 birim yukarıda. Önden yaklaşınca miğferi de koru.
    static (int Side,int Top,int Bottom) Margin(Tile t)=>t.Kind=='B'?(18,20,54):(9,9,9);
    public bool Blocked(Vector2 pos,bool spirit=false)
    {
        foreach(var t in Tiles)
        {
            if(t.Kind=='L' || (spirit && t.Kind=='P'))continue;
            var (side,top,bottom)=Margin(t);
            if(pos.X>t.X-side && pos.X<t.X+t.W+side && pos.Y>t.Y-top && pos.Y<t.Y+t.H+bottom)return true;
        }
        return false;
    }
    bool Visible(Vector2 a,Vector2 b,bool arrow=false)
    {
        var d=b-a;
        foreach(var t in Tiles)
        {
            if(t.Kind=='L' || (arrow && t.Kind=='P'))continue;
            var (side,top,bottom)=Margin(t);
            float near=0,far=1;
            if(Intersect(a.X,d.X,t.X-side,t.X+t.W+side,ref near,ref far) &&
               Intersect(a.Y,d.Y,t.Y-top,t.Y+t.H+bottom,ref near,ref far))return false;
        }
        return true;
    }
    static bool Intersect(float x,float delta,float lo,float hi,ref float near,ref float far)
    {
        if(Math.Abs(delta)<.0001f)return x>lo && x<hi;
        float u=(lo-x)/delta,v=(hi-x)/delta;
        near=Math.Max(near,Math.Min(u,v));
        far=Math.Min(far,Math.Max(u,v));
        return near<far;
    }

    // Düşmanlar engellerin köşelerini dolaşır.
    readonly Vector2[] nodes=new Vector2[64];
    readonly float[] costs=new float[64];
    readonly bool[] used=new bool[64];
    Vector2 Route(Vector2 start)=>RouteTo(start,Hero);
    internal Vector2 RouteTo(Vector2 start, Vector2 goal)
    {
        if(Visible(start,goal))return goal;
        int n=1;
        nodes[0]=goal;
        foreach(var t in Tiles)
        {
            if(t.Kind=='L')continue;
            for(int i=0;i<4;i++)
            {
                var (side,top,bottom)=Margin(t);
                Vector2 node=new(i%2==0?t.X-side-5:t.X+t.W+side+5,i<2?t.Y-top-5:t.Y+t.H+bottom+5);
                if(Inside(node) && !Blocked(node))nodes[n++]=node;
            }
        }
        Array.Fill(costs,float.PositiveInfinity);
        Array.Clear(used);
        costs[0]=0;
        float best=float.PositiveInfinity; Vector2 dest=goal;
        for(int k=0;k<n;k++)
        {
            int j=-1;
            for(int i=0;i<n;i++)if(!used[i] && (j<0 || costs[i]<costs[j]))j=i;
            used[j]=true;
            float d=Vector2.Distance(start,nodes[j]);
            if(d>.05f && costs[j]+d<best && Visible(start,nodes[j])){best=costs[j]+d;dest=nodes[j];}
            for(int i=0;i<n;i++)if(!used[i] && Visible(nodes[j],nodes[i]))
                costs[i]=Math.Min(costs[i],costs[j]+Vector2.Distance(nodes[j],nodes[i]));
        }
        return dest;
    }

    // Şövalye 150 birim/sn hareket eder. Büyücü kaçarken yakalanabilir.
    void Retreat(Enemy e,float dt)
    {
        Vector2 away=e.Pos-Hero;
        if(away.LengthSquared()<.01f)away=Vector2.UnitX;
        away=Vector2.Normalize(away);
        var side=new Vector2(-away.Y,away.X);
        float high=float.NegativeInfinity;
        Vector2 chosen=e.Pos;
        for(int i=0;i<16;i++)
        {
            float angle=i*MathF.PI/8;
            var dir=away*MathF.Cos(angle)+side*MathF.Sin(angle);
            var dest=e.Pos+dir*dt*78;
            if(!Inside(dest) || Blocked(dest))continue;
            float gain=Vector2.Distance(dest,Hero)-Vector2.Distance(e.Pos,Hero);
            if(gain< -dt*60)continue;
            float score=Vector2.Dot(dir,away)*3;
            for(int j=1;j<=4;j++)
            {
                var look=e.Pos+dir*(j*9);
                if(!Inside(look) || Blocked(look))break;
                score+=1;
            }
            if(score>high){high=score;chosen=dest;}
        }
        e.Pos=chosen;
    }

    public Vector2 Hero = new(180,330), Direction, Strike;
    public List<Enemy> Enemies = new();
    public Vector2? Potion;
    public float BeamFlash;
    public bool GreenBeam;
    public Vector2 ShotStart, ShotEnd, ShotOrigin;
    public Vector2? Grave;
    public int Level=1, XP;
    public float LevelFlash;
    public Monuments? Journal;
    public int EntryDamage;
    public int DamageTaken, DamageDone, Healing, Souls, Rescues, Defeated, Bosses, LastLoss;
    public float ZeroTime, Feedback;
    public string Source="", Cause="";
    public Vector2? Shard;
    public int Shards;
    public float ShardFlash;
    int Stacks(Gift gift)
    {
        int n=0;
        foreach(var value in Gifts)if(value==gift)n++;
        return n;
    }
    public float Speed=>(Hunter?180:150)+(Active?25:0)+20*Stacks(Gift.Boots)+(Swift>0?40:0);
    public float Reach=>(Hunter?165:65)+(Active?35:0)+(Gifts.Contains(Gift.Reach)?25:0);
    public float Surge, SurgeCooldown;
    public float ChargeRate=>(Gifts.Contains(Gift.Ember)?1.35f:1)*(Relic==Relic.Coal?1.5f:1);
    public float Reduction=>1-(1-.9f*Power)*(Gifts.Contains(Gift.Armor)?.75f:1)*(Relic==Relic.Coal?1.2f:1);
    public int Health=100, Kills, Room=1;
    public float Resolve;
    public float Power=>Active?1:Resolve/100;
    public readonly List<Gift> Gifts=new();
    public readonly Gift[] Offers=new Gift[3];
    public int MaxHealth=>(Hunter?70:100)+25*Stacks(Gift.Heart)-(Relic==Relic.Fang?20:0);
    public float Duration=>(Relic==Relic.Clock?7:10)+(Gifts.Contains(Gift.Hourglass)?3:0);
    public float Delay=>(Active?.38f:Hunter?.54f:.68f)*(Gifts.Contains(Gift.Haste)?.8f:1)*(Active && Has(Gift.Tempest)?.7f:1);
    public int Damage=>(int)MathF.Round(((Hunter?11:15)+4*Stacks(Gift.Blade)+Level-1+Shards*(Has(Gift.Forge)?6:3)+(Has(Gift.Flame)?2:0))
        *(1+Power)*(Anger>0?1.3f:1)*(Active && Has(Gift.SpiritBlade)?1.3f:1)
        *(Health==0 && Has(Gift.Blood)?1.8f:1)*(Relic==Relic.Judas && Health==0 && Active?3:1)
        *(Gifts.Contains(Gift.Fury) && Health*2<MaxHealth?1.4f:1));
    public int Against(Enemy e)=>Relic==Relic.Crown?(int)MathF.Round(Damage*(e.Elite?1.4f:.85f)):Damage;
    public int Incoming(int raw)=>Math.Max(1,(int)MathF.Round(raw*(1-Reduction)));

    public int Goal => Campaign?Waves[Room-1].Length:Room==1?4:Room==2?3:1;
    public bool Clear => Kills==Goal;
    public bool ExitOpen => Clear && !Active && Returning<=0 && Room<FloorCount;
    // Seçim yalnız deneyim eşiğinden açılır. Savaş, ruh ve saldırı süreleri bekler.
    public void GainXP(int amount)
    {
        if(Phase!=Phase.Fight || amount<0)return;
        XP+=amount;
        if(XP<100)return;
        XP-=100;
        Level++;
        LevelFlash=1.5f;
        Direction=Vector2.Zero;
        DealOffers();
        Phase=Phase.Choice;
        Sound?.Invoke("rank");
    }
    public bool Choose(int index)
    {
        if(Phase!=Phase.Choice || index<0 || index>=3)return false;
        Picked=-1;
        float oldDelay=Delay;
        Gifts.Add(Offers[index]);
        if(Offers[index]==Gift.Ward)Protected=true;
        if(Offers[index]==Gift.Heart)Heal(25);
        if(Offers[index]==Gift.Hourglass && Active)Remaining+=3;
        attack*=Delay/oldDelay;
        Phase=Phase.Fight;
        Sound?.Invoke("chime");
        if(XP>=100)GainXP(0);
        if(Phase==Phase.Fight && CanReturn)StartReturn();
        return true;
    }
    public bool NextRoom()
    {
        if(!ExitOpen || Phase!=Phase.Fight) return false;
        Direction=Vector2.Zero;
        Shard=null;
        ShardFlash=Feedback=0;
        Room++;
        EntryDamage=DamageTaken;
        if(Resolve<100 && Has(Gift.Advance))Resolve=Math.Min(99,Resolve+12);
        Protected=Has(Gift.Ward);
        TrialClaimed=false; FrostTime=0;
        Arrival=1.8f; PullTime=0; BeamFlash=0;
        Grave=null;
        lava=0;
        Hero=new(180,490);
        Direction=Vector2.Zero;
        Kills=spawned=0;
        attack=Slash=0;
        spawn=.65f;
        Potion=null;
        Sound?.Invoke("home");
        if(Resolve>=100)ReleaseSoul();
        return true;
    }
    public float Remaining, Time, Slash, Hurt;
    float attack, spawn = .6f;
    int spawned;
    public Vector2 Body, ReturnFrom;
    public float Returning;
    public Action<string>? Sound;
    public Action<Enemy>? Slain;
    public bool CanReturn => Active && Clear && Health>0;
    public void Recall()
    {
        if (!CanReturn) return;
        StartReturn();
    }
    void StartReturn()
    {
        ReturnFrom=Hero;
        PullTime=0; Surge=0; Remaining=0;
        Returning=.58f;
        Sound?.Invoke("home");
    }
    public bool Active => Remaining > 0;

    // Önce hasar uygulanır. Ölümcül darbe modu başlatamaz.
    void Heal(int amount)
    {
        if(Health==0 && Active && amount>0){Rescues++;Journal?.Rescue();}
        int gain=Math.Min(MaxHealth-Health,Relic==Relic.Judas?Math.Max(1,amount/2):amount);
        Healing+=gain;
        Health+=gain;
    }
    public void Hit(int damage,string source="Darbe")
    {
        if(Health==0 || Returning>0 || damage<=0 || (Active && source=="Lav"))return;
        if(source=="Lav" && Has(Gift.Forgiveness))return;
        if(Protected){Protected=false;GuardFlash=.9f;GuardText="Siper";Sound?.Invoke("chain");return;}
        int loss=Math.Min(Health,Incoming(damage));
        if(loss==Health && !Active && !Saved && Has(Gift.Last))
        {
            Saved=true;loss--;GuardFlash=1.1f;GuardText="Son Nefes";
            if(loss==0)return;
        }
        if(Has(Gift.Thorn))Anger=3;
        LastLoss=Feedback>.57f?LastLoss+loss:loss;
        Source=source;
        Feedback=.72f;
        DamageTaken+=loss;
        Health-=loss;
        Hurt = .22f;
        Sound?.Invoke(Health==0 && !Active?"hero_down":Active?"soul_hit":"hurt");
        if (Active) return;
        if (Health == 0) { Cause=source; Phase = Phase.Defeat; }
        else
        {
            Charge(damage*.85f);
        }
    }
    void Charge(float amount)
    {
        if(Enemies.Count==0 || Active || Health==0 || Returning>0) return;
        Resolve=Math.Min(100,Resolve+amount*ChargeRate);
        if(Resolve<100 || grace>0)return;
        // Henüz doğmamış düşmanlar da katın hedefine dahildir.
        if(Kills+1==Goal && Enemies.Count==1 && !Enemies[0].Elite && !Enemies[0].Boss)
            grace=1;
        else ReleaseSoul();
    }
    float grace;
    public bool StoredSoul=>Clear && Resolve>=100 && !Active;
    void ReleaseSoul()
    {
        grace=0;
        Surge=SurgeCooldown=0; Souls++; Body=Hero;
        Extension=0; Remaining=Duration;
        Sound?.Invoke("rise");
        Resolve=0;
    }

    public void Step(float dt)
    {
        if (Phase != Phase.Fight) return;
        if(Returning>0)
        {
            Returning=Math.Max(0,Returning-dt);
            Hero=Vector2.Lerp(ReturnFrom,Body,1-MathF.Pow(Returning/.58f,2));
            if(Returning==0 && Has(Gift.Tide))Heal(12);
            if(Returning==0 && Room==FloorCount && Clear) Phase=Phase.Victory;
            return;
        }
        bool waiting=grace>0;
        GuardFlash-=dt;Swift-=dt;Anger-=dt;FrostTime-=dt;Arrival-=dt;
        Feedback-=dt; ShardFlash-=dt;
        if(Active && Health==0)ZeroTime+=Math.Min(dt,Remaining);
        LevelFlash-=dt;
        BeamFlash-=dt;
        Time += dt;
        Slash -= dt;
        Hurt -= dt;
        if (Active && (Remaining -= dt) <= 0)
        {
            if(Health>0) StartReturn();
            else { Cause="Ruh bağı koptu"; Phase = Phase.Defeat; Sound?.Invoke("break"); }
            return;
        }
        SurgeCooldown-=dt;
        Surge-=dt;
        if(Hunter && Active && Direction.LengthSquared()>.4f && SurgeCooldown<=0)
        {
            Surge=.16f;
            SurgeCooldown=2.4f;
            Sound?.Invoke("bow");
        }
        var next=PullTime>0?PullPosition(dt):Vector2.Clamp(Hero+Direction*dt*(Surge>0?Speed+200:Speed)*(OnIce?.62f:1),new(Left,North),new(Right,Bottom));
        if(!Blocked(new(next.X,Hero.Y),Active))Hero.X=next.X;
        if(!Blocked(new(Hero.X,next.Y),Active))Hero.Y=next.Y;
        if(ExitOpen && Hero.Y<=126 && Math.Abs(Hero.X-180)<36 && Direction.Y<0)
        {
            NextRoom();
            return;
        }

        lava-=dt;
        if(!Active && lava<=0)
            foreach(var t in Tiles) if(OnLava(t))
            {
                lava=.9f;

                Hit(8,"Lav");

                if(Phase==Phase.Defeat)return;
                break;
            }
        if(Campaign)SpawnGateWave(dt);
        else if (!Clear && spawned<Goal && (spawn-=dt)<=0 && (Room!=2 || spawned!=2 || Kills==2))
        {
            Vector2[] points = [new(42,225),new(310,505),new(307,228),new(48,510)];
            bool elite=Room==3 || (Room==2 && spawned==2);
            var enemy=new Enemy(elite?new(180,216):points[spawned],elite);
            if(Room==1 && spawned==2){enemy.Mage=true;enemy.Health=42;}
            if(Room==2 && spawned==1){enemy.Necro=true;enemy.Health=65;enemy.Pos=new(295,215);}
            if(Room==2 && elite) enemy.Health=300;
            if(Room==3) { enemy.Boss=true; enemy.Health=720; enemy.Cycle=1; }
            if(Blocked(enemy.Pos))enemy.Pos=DropPoint(enemy.Pos);
            enemy.MaxLife=enemy.Health;
            Enemies.Add(enemy);
            spawned++;
            spawn=Room==2?1.7f:3;
        }
        Charge(dt*3);
        Enemy? revived=null;
        Enemy? target = null;
        float closest = Reach;
        foreach (var e in Enemies)
        {
            if(e.Boss && !e.Executioner && !e.Special && !e.Enraged && e.Health<=360 && e.Windup<=0 && e.Recovery<=0)
            {
                e.Enraged=true;
                e.Pos=new(180,235);
                e.Cycle=1;
                e.Windup=0;
                e.Cooldown=.6f;
                Sound?.Invoke("roar");
            }
            var gap = Hero - e.Pos;
            float dist = gap.Length();
            e.Flash -= dt;
            e.Cooldown -= dt;
            e.Swing-=dt;
            e.Recovery-=dt;
            e.Rooted-=dt;
            if(e.Special)
            {
                SummitCombat(e,dt);
                if(Phase==Phase.Defeat)return;
                dist=Vector2.Distance(e.Pos,Hero);
            }
            else if(e.Executioner || e.Jailer)
            {
                GateCombat(e,dt);
                if(Phase==Phase.Defeat)return;
                dist=Vector2.Distance(e.Pos,Hero);
            }
            else if(e.Dash>0)
            {
                e.Dash=Math.Max(0,e.Dash-dt);
                e.Pos=Vector2.Lerp(e.DashStart,e.DashEnd,1-e.Dash/.2f);
            }
            else if(e.Windup>0)
            {
                // Şarjın son yarım saniyesinde yön değişmez.
                if(e.CastingBeam && e.Windup>Enemy.LockedTime)e.AimBeam(Hero);
                e.Windup-=dt;
                if(e.Windup<=0)
                {
                    e.LastCross=e.Cross;
                    e.LastRush=e.Rush;
                    if(e.Rush){e.Dash=.2f;if(Campaign){FrostFrom=e.DashStart;FrostTo=e.DashEnd;FrostTime=3.8f;}}
                    e.Swing=.28f;
                    e.Recovery=e.Rush?1.38f:e.Boss?1.05f:.78f;
                    if(e.CastingBeam)
                    {
                        GreenBeam=e.Necro;
                        ShotStart=e.BeamStart;
                        ShotEnd=e.BeamEnd;
                        BeamFlash=.22f;
                    }
                    Sound?.Invoke(e.CastingBeam?"pulse":e.Reviving?"revive":e.Voice+"_strike");
                    if(e.CastingBeam)Sound?.Invoke(e.Voice+"_strike");
                    e.Cooldown=e.Caster?2f:e.Elite?1.22f:1.4f;
                    var d=Vector2.Abs(Hero-e.Aim);
                    var lane=e.DashEnd-e.DashStart;
                    float u=Math.Clamp(Vector2.Dot(Hero-e.DashStart,lane)/Math.Max(.001f,lane.LengthSquared()),0,1);
                    bool struck=e.Rush?Vector2.Distance(Hero,e.DashStart+u*lane)<21:e.CastingBeam?e.InBeam(Hero):e.Cross ? e.InCross(Hero) : d.Length()<e.Radius;
                    if(e.Reviving && Grave is Vector2 fallen)
                    {
                        revived=new Enemy(fallen,false){Raised=true,Health=30};
                        e.Spent=true;
                        e.Reviving=false;
                        Grave=null;
                        Kills--;
                    }
                    else if(struck && !e.Reviving) Hit(e.Boss?18:e.Elite?14:e.Caster?9+(Campaign?Room/3:0):5+(Campaign?Room/3:0),
                        e.Cross?"Kızıl haç":e.Rush?"Hücum":e.Boss?"Hükümdar":e.Elite?"Kalkan":e.Necro?"Yeşil ışın":e.Mage?"Mor ışın":"Orak");
                    e.Cycle++;
                    if(Phase==Phase.Defeat) return;
                }
            }
            else if(e.Caster)
            {
                if(dist<124)e.Retreating=true;
                if(dist>=145)e.Retreating=false;
                if(e.Retreating && e.Swing<=0 && e.Rooted<=0) Retreat(e,dt);
                else if(e.Recovery<=0 && !e.Retreating)
                {
                    if(e.Necro && !e.Spent && Grave is Vector2 grave)
                    {
                        e.Reviving=true;
                        e.Aim=grave;
                        e.Windup=1.45f;
                        Sound?.Invoke("ritual");
                    }
                    else if(e.Cooldown<=0)
                    {
                        e.BeginBeam(Hero);
                        Sound?.Invoke("chime");
                    }
                }
            }
            else if(e.Rush && e.Cooldown<=0 && dist<205 && Visible(e.Pos,Hero))
            {
                e.DashStart=e.DashEnd=e.Pos;
                var dir=dist>.01f?gap/dist:Vector2.UnitY;
                for(int i=1;i<=Math.Min(240,dist+48);i++)
                {
                    var point=e.Pos+dir*i;
                    if(!Inside(point) || Blocked(point))break;
                    e.DashEnd=point;
                }
                e.Aim=Hero;
                e.Windup=e.Warning;
                Sound?.Invoke("roar");
            }
            else if(e.Rooted<=0 && e.Recovery<=0 && !e.Enraged && (dist> (e.Elite?59:54) || (!Active && !Visible(e.Pos,Hero))) && !(e.Cross && e.Cooldown<=0))
                {
                    var path=Route(e.Pos)-e.Pos;
                    var nextPos=e.Pos+path/Math.Max(.001f,path.Length())*Math.Min(path.Length(),(e.Elite?68:55)*dt);
                    if(Inside(nextPos) && !Blocked(nextPos))e.Pos=nextPos;
                }
            else if(e.Cooldown<=0 && !e.Rush && (dist<=60 || e.Enraged || e.Cross))
            {
                e.Aim=Hero; e.Windup=e.Warning;
                Sound?.Invoke(e.Boss?"edict":e.Elite?"roar":"hiss");
                Sound?.Invoke("scrape");
            }
            if (e.Dash<=0 && dist < closest && (Hunter ? Visible(e.Pos,Hero,true) : Active || Visible(e.Pos,Hero))) { closest = dist; target = e; }
        }
        if(revived!=null) Enemies.Add(revived);
        attack -= dt;
        if (target != null && attack <= 0)
        {
            ShotOrigin=Hero; Strike = target.Pos - Hero;
            Slash = .26f;
            Sound?.Invoke(Hunter?"bow":"blade");
            attack = Delay;
            target.Flash = target.Elite?.24f:.17f;
            Strikes++;
            int damage=DamageFor(target);
            target.Wounded=true;
            if(Has(Gift.Ice) && !target.Elite)target.Rooted=Math.Max(.2f,target.Rooted);
            DamageDone+=Math.Min(target.Health,damage);
            target.Health -= damage;
            if(Active && !Hunter && !target.Elite && target.Windup<=0)
                target.Rooted=.3f;
            Sound?.Invoke(target.Voice+(target.Health<=0?"_down":"_hit"));
            if (target.Health <= 0)
            {

                Journal?.Kill(this,target);
                Slain?.Invoke(target);
                Enemies.Remove(target);
                Defeated++;
                if(target.Elite)Bosses++;
                Kills++;
                if(!target.Raised && !target.Boss && !(Campaign && target.Elite))
                {
                    if((Campaign || Room==2) && !target.Caster && !target.Elite) Grave=target.Pos;
                    GainXP(target.Elite?60:40);
                }
                RewardKill(target);
                if(!target.Raised && Relic==Relic.Fang)Heal(5);
                if(Active && Relic==Relic.Clock)Remaining=Math.Min(Duration+Extension,Remaining+2);
                if(target.Executioner || target.Jailer)PullTime=0;
                if(target.Elite && random.Next(2)==0)Shard=DropPoint(target.Pos);
                else if(target.Elite || Clear)Potion=DropPoint(target.Pos);
                if(Phase==Phase.Choice)return;
            }
        }
        // Aynı karedeki son darbe, sürenin bitmesinden önce değerlendirilir.
        if(waiting && grace>0 && !Clear && (grace-=dt)<=.00001f)ReleaseSoul();
        if(TrialShard is Vector2 trial && Vector2.Distance(Hero,trial)<19)
        {
            TrialClaimed=true;
            Shards++;
            ShardFlash=1.6f;
            Sound?.Invoke("chime");
        }
        if(Shard is Vector2 shard && Vector2.Distance(Hero,shard)<32)
        {
            Shards++;
            ShardFlash=1.6f;
            Shard=null;
            Sound?.Invoke("chime");
        }
        // Şişe yerde kalır. Sıfır candayken bile toplanabilir.
        if (Potion is Vector2 p && Vector2.Distance(Hero,p) < 32)
        {
            Heal(Has(Gift.Reprieve)?45:30);
            Potion = null;
            Sound?.Invoke("heal");
        }
        // Sıfır candaki ruhun şişeye ulaşmasına izin ver.
        if(CanReturn){StartReturn();return;}
        if(Room==FloorCount && Clear && !Active && Health>0)
        {
            if(!Campaign && Potion.HasValue)Heal(Has(Gift.Reprieve)?45:30);
            if(!Campaign && Shard.HasValue)Shards++;
            Potion=Shard=null;
            Phase=Phase.Victory;
        }
    }
}
