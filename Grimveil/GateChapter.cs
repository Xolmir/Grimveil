// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
using System.Numerics;
namespace Grimveil;

public enum GateMove { None, Hook, Cleave, Quake }

public partial class Enemy
{
    public const int GateHealth=820;
    public bool Executioner, Jailer;
    public GateMove Move;
    public float Preparation;
    public Vector2 HookEnd;
    public bool Missed, HookShown;
    public float HookRadius=>Jailer?13:17;
    public float AxeRadius=>Jailer?47:76;
    public const float Inner=70, Outer=154;
    public bool InGateAttack(Vector2 p)
    {
        if(Move==GateMove.Hook)
        {
            var ray=HookEnd-Pos;
            float u=Math.Clamp(Vector2.Dot(ray,p-Pos)/Math.Max(.01f,ray.LengthSquared()),0,1);
            return Vector2.DistanceSquared(Pos+u*ray,p)<HookRadius*HookRadius;
        }
        float d=Vector2.Distance(p,Aim);
        return Move==GateMove.Quake ? d>Inner && d<Outer : Move==GateMove.Cleave && d<AxeRadius;
    }
}

public partial class Battle
{
    public readonly bool Campaign;
    public int FloorCount=>Campaign?20:3;
    public float Arrival=1.8f;
    static readonly string[] Gates=["Yıkılmış Avlu","Su Kemeri","Zincir Nöbeti","Kızgın Dökümhane","Cellat Meydanı",
        "İlk Kar","Donmuş Hendek","Buz Surları","Ay Mezarlığı","Buz Bekçisi",
        "Kül Ovası","Yarık","Köz Köprüsü","Kara Ocak","Kül Dokumacısı",
        "Sessiz Zirve","Terk Edilmiş Yol","Kırık Yemin","Son Eşik","Son Çan"];
    static readonly string[] Practice=["Kül Geçidi","Ay Mezarlığı","Kızıl Zirve"];
    public string FloorName(int room)=>(Campaign?Gates:Practice)[room-1];
    enum Foe { Monk, Mage, Necro, Jailer, Executioner, Ram, Weaver, King }
    static readonly Foe[][] Waves=[
        [Foe.Monk,Foe.Monk,Foe.Monk,Foe.Monk],
        [Foe.Monk,Foe.Mage,Foe.Monk,Foe.Monk],
        [Foe.Monk,Foe.Monk,Foe.Jailer],
        [Foe.Monk,Foe.Necro,Foe.Mage,Foe.Monk],
        [Foe.Executioner],
        [Foe.Mage,Foe.Monk,Foe.Monk],
        [Foe.Monk,Foe.Mage,Foe.Mage,Foe.Monk],
        [Foe.Monk,Foe.Necro,Foe.Jailer],
        [Foe.Mage,Foe.Monk,Foe.Necro,Foe.Monk],
        [Foe.Ram],
        [Foe.Monk,Foe.Mage,Foe.Monk,Foe.Mage],
        [Foe.Necro,Foe.Monk,Foe.Monk,Foe.Mage],
        [Foe.Monk,Foe.Mage,Foe.Jailer],
        [Foe.Mage,Foe.Monk,Foe.Mage,Foe.Necro],
        [Foe.Weaver],
        [Foe.Monk,Foe.Mage,Foe.Necro,Foe.Monk],
        [Foe.Mage,Foe.Monk,Foe.Monk,Foe.Mage],
        [Foe.Mage,Foe.Necro,Foe.Monk,Foe.Jailer],
        [Foe.Monk,Foe.Mage,Foe.Necro,Foe.Jailer],
        [Foe.King]];
    static readonly Vector2[] Entrances=[new(45,225),new(310,215),new(48,535),new(310,535)];
    public float PullTime;
    Vector2 pullStart,pullEnd;
    public bool TrialClaimed;
    // Mühür güvenli bir taş sahanlıktadır.
    public Vector2? TrialShard=>Campaign && !TrialClaimed && Room%5==4?new(290,350):null;

    void SpawnGateWave(float dt)
    {
        if(Clear || spawned>=Goal || (spawn-=dt)>0)return;
        var kind=Waves[Room-1][spawned];
        if(kind==Foe.Jailer && Enemies.Count>0)return;
        var pos=Entrances[spawned];
        if(Vector2.Distance(pos,Hero)<104)pos=new(360-pos.X,pos.Y);
        Enemy enemy=kind switch
        {
            Foe.Mage=>new(pos,false){Mage=true,Health=55},
            Foe.Necro=>new(pos,false){Necro=true,Health=78},
            Foe.Jailer=>new(new(180,205),false){Jailer=true,Health=180,Cooldown=.55f},
            Foe.Ram=>new(new(180,204),true){Health=1650,Cooldown=.7f},
            Foe.Weaver=>new(new(180,208),true){Boss=true,Weaver=true,Health=2650,Cooldown=.9f},
            Foe.King=>new(new(180,214),true){Boss=true,King=true,Health=4200,Cooldown=.95f},
            Foe.Executioner=>new(new(180,224),true){Boss=true,Executioner=true,Health=Enemy.GateHealth,Cooldown=.75f},
            _=>new(pos,false){Health=40+Room*6}
        };
        if(!enemy.Elite && Room>5)
        {
            enemy.Health+=enemy.Jailer?Room*20:enemy.Caster?Room*7:Room*3;
        }
        enemy.MaxLife=enemy.Health;
        if(enemy.Elite || enemy.Jailer)Sound?.Invoke("roar");
        Enemies.Add(enemy);
        spawned++;
        spawn=Room switch{1=>1.85f,2=>2,3=>1.5f,_=>1.65f};
    }

    Vector2 PullPosition(float dt)
    {
        PullTime=Math.Max(0,PullTime-dt);
        float t=1-PullTime/.34f;
        return Vector2.Lerp(pullStart,pullEnd,t*(2-t));
    }

    void StartGateAttack(Enemy e,GateMove move)
    {
        e.Move=move;
        e.Missed=false;
        e.Aim=e.Pos;
        e.Windup=e.Preparation=move switch
        {
            GateMove.Hook=>e.Jailer?1.28f:1.02f,
            GateMove.Cleave=>e.Jailer?1.15f:1.12f,
            _=>1.24f
        };
        if(move==GateMove.Hook)
        {
            e.HookShown=true;
            var v=Hero-e.Pos;
            var dir=v.LengthSquared()<.01f?Vector2.UnitY:Vector2.Normalize(v);
            float max=e.Jailer?235:720;
            e.HookEnd=e.Pos;
            for(int i=2;i<=max;i+=2)
            {
                var point=e.Pos+dir*i;
                if(!Inside(point) || Blocked(point))break;
                e.HookEnd=point;
            }
        }
        Sound?.Invoke(move==GateMove.Hook?"chain":move==GateMove.Quake?"edict":"scrape");
    }

    void GateCombat(Enemy e,float dt)
    {
        if(e.Windup>0)
        {
            e.Windup=Math.Max(0,e.Windup-dt);
            if(e.Windup>0)return;
            bool hit=e.InGateAttack(Hero);
            e.Swing=.32f;
            if(e.Move==GateMove.Hook)
            {
                Sound?.Invoke("chain");
                e.Missed=!hit;
                e.Recovery=hit?.44f:1.7f;
                if(hit)
                {
                    var v=Hero-e.Pos;
                    pullStart=Hero;
                    pullEnd=e.Pos+v*(Math.Min(1,38/Math.Max(.01f,v.Length())));
                    if(Visible(e.Pos,Hero))PullTime=.34f;
                    e.Cycle=1;
                }
                else e.Cycle=0;
            }
            else
            {
                Sound?.Invoke(e.Move==GateMove.Quake?"fall":"ram_strike");
                if(hit)Hit(e.Jailer?11:e.Move==GateMove.Quake?17:24,e.Move==GateMove.Quake?"Artçı halka":"Balta");
                e.Recovery=e.Move==GateMove.Cleave && e.Enraged?.44f:1.28f;
                e.Cycle=e.Move==GateMove.Cleave && e.Enraged?2:0;
            }
            return;
        }
        if(e.Recovery>0 || (e.Rooted>0 && e.HookShown))return;
        if(e.Executioner && !e.Enraged && e.Health<=Enemy.GateHealth/2)
        {
            e.Enraged=true;
            Sound?.Invoke("roar");
            e.Cooldown=.52f;
        }
        if(e.Cooldown>0)return;
        if(e.Cycle==2){StartGateAttack(e,GateMove.Quake);return;}
        var dist=Vector2.Distance(e.Pos,Hero);
        if(!e.HookShown && dist<=(e.Jailer?218:375) && Visible(e.Pos,Hero))
        {
            StartGateAttack(e,GateMove.Hook);
            return;
        }
        if(e.Cycle==1 || dist<=e.AxeRadius-4)
        {
            StartGateAttack(e,GateMove.Cleave);
            return;
        }
        if(dist<=(e.Jailer?218:375) && Visible(e.Pos,Hero))
        {
            StartGateAttack(e,GateMove.Hook);
            return;
        }
        var delta=Route(e.Pos)-e.Pos;
        float d=delta.Length();
        var next=e.Pos+delta/Math.Max(.01f,d)*Math.Min(d,dt*(e.Jailer?66:83));
        if(Inside(next) && !Blocked(next))e.Pos=next;
    }
}
