// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
using System.Numerics;
namespace Grimveil;

public enum Pattern { Web, Meteors, Bells, Slash, Pulse }

public partial class Enemy
{
    public bool Weaver,King;
    public bool Special=>Weaver || King;
    public Pattern Pattern;
    public Vector2 Husk;
    public readonly Vector2[] Runes=new Vector2[5];
    public int RuneCount;
    public bool InPattern(Vector2 point)
    {
        var d=point-Aim;
        switch(Pattern)
        {
            case Pattern.Web:return Math.Abs(d.X)<16 || Math.Abs(d.X-108)<16 || Math.Abs(d.X+108)<16;
            case Pattern.Slash:return Math.Abs(d.X+d.Y)<24 || Math.Abs(d.X-d.Y)<24;
            case Pattern.Pulse:return d.Length() is >62 and <156;
            default:
                for(int i=0;i<RuneCount;i++)if(Vector2.Distance(point,Runes[i])<44)return true;
                return false;
        }
    }
}
public partial class Battle
{
    public Vector2 FrostFrom,FrostTo;
    public float FrostTime;
    public bool OnIce
    {
        get
        {
            if(FrostTime<=0 || Active)return false;
            var d=FrostTo-FrostFrom;
            float u=Math.Clamp(Vector2.Dot(Hero-FrostFrom,d)/Math.Max(1,d.LengthSquared()),0,1);
            return Vector2.Distance(Hero,FrostFrom+u*d)<16;
        }
    }
    public Vector2 DropPoint(Vector2 pos)
    {
        // The visible lava surface is 30 units below its hero-centre collision box.
        bool Safe(Vector2 p)=>Inside(p) && !Blocked(p) && !Tiles.Any(t=>t.Kind=='L' &&
            (t.Contains(p,12) || t.Contains(p-new Vector2(0,30),18)));
        if(Safe(pos))return pos;
        for(int r=14;r<320;r+=10)
            for(int i=0;i<12;i++)
            {
                var p=pos+new Vector2(MathF.Cos(i*MathF.PI/6),MathF.Sin(i*MathF.PI/6))*r;
                if(Safe(p))return p;
            }
        return new(180,320);
    }

    // Taş sıraları ve hendekler ekran kenarlarından başlar. Arada açık bir geçit kalır.
    static Tile[] Lines(int room)
    {
        if(room%5==0)return [];
        var tiles=new List<Tile>();
        void Bank(bool right,int y,int length,char material,int bend=0)
        {
            int x=right?360-length:0;
            tiles.Add(new(x,y,length,24,material));
            if(bend!=0)tiles.Add(new(right?x:length-24,bend<0?y+bend:y+24,24,Math.Abs(bend),material));
        }
        switch(room)
        {
            case 1:Bank(false,274,96,'B',48);Bank(true,416,120,'B',-48);break;
            case 2:Bank(false,300,144,'P');Bank(true,300,144,'P');Bank(false,448,72,'B');break;
            case 3:Bank(true,260,96,'B',48);Bank(false,420,96,'B',-48);break;
            case 4:Bank(false,276,144,'L',48);Bank(true,276,96,'L');Bank(true,416,120,'B',48);break;
            case 6:Bank(false,288,120,'P',48);Bank(true,408,144,'P',-48);break;
            case 7:Bank(true,264,144,'B');Bank(false,360,144,'P');Bank(true,456,96,'B');break;
            case 8:Bank(true,288,120,'B',72);Bank(false,288,120,'B',72);break;
            case 9:Bank(false,288,144,'P');Bank(true,288,144,'P');Bank(false,432,120,'B');Bank(true,432,120,'B');break;
            case 11:Bank(true,288,144,'L',48);Bank(false,408,120,'L',-48);break;
            case 12:Bank(false,264,96,'B');Bank(false,384,144,'L');Bank(true,336,120,'P',72);break;
            case 13:Bank(false,312,144,'L',96);Bank(true,312,144,'L',96);break;
            case 14:Bank(false,264,144,'L');Bank(true,264,120,'B');Bank(true,408,144,'L');Bank(false,408,120,'B');break;
            case 16:Bank(false,288,144,'B',72);Bank(true,432,144,'P');break;
            case 17:Bank(true,264,144,'P');Bank(false,360,144,'B',48);Bank(true,456,120,'P',-48);break;
            case 18:Bank(false,288,96,'P',96);Bank(true,288,96,'P',96);break;
            case 19:Bank(false,264,120,'B',48);Bank(true,264,120,'B',48);Bank(true,432,144,'P');Bank(false,432,144,'P');break;
        }
        return tiles.ToArray();
    }
    void SummitCombat(Enemy e,float dt)
    {
        if(e.Windup>0)
        {
            e.Windup=Math.Max(0,e.Windup-dt);
            if(e.Windup>0)return;
            e.Swing=.36f;
            e.Recovery=e.Enraged?.8f:1.12f;
            Sound?.Invoke(e.King?"king_strike":"fall");
            if(e.InPattern(Hero))Hit(e.King?40:34,e.King?"Son Çan":"Kül ağı");
            e.Cycle++;
            return;
        }
        if(e.Recovery>0 || e.Cooldown>0)return;
        if(!e.Enraged && e.Health<=e.MaxLife/2)
        {
            e.Enraged=true;
            e.Husk=e.Pos;
            e.Pos=new(180,Math.Clamp(Bottom-70,400,540));
            e.Cooldown=.78f;
            e.Cycle=0;
            Sound?.Invoke("rise");
            return;
        }
        var d=Hero-e.Pos;
        if(d.Length()>70 && e.Recovery>-.65f)
        {
            e.Pos+=Vector2.Normalize(d)*dt*(e.Enraged?116:78);
            return;
        }
        e.Aim=Hero;
        e.Pattern=e.Weaver?(e.Cycle%2==0?Pattern.Web:Pattern.Meteors):
            (e.Cycle%3==0?Pattern.Bells:e.Cycle%3==1?Pattern.Slash:Pattern.Pulse);
        e.RuneCount=e.Enraged?5:3;
        e.Runes[0]=Hero;
        for(int i=1;i<e.RuneCount;i++)
        {
            float a=(i-1)*MathF.PI/2+e.Cycle*.78f;
            e.Runes[i]=Hero+new Vector2(MathF.Cos(a),MathF.Sin(a))*134;
        }
        if(e.Pattern==Pattern.Pulse)e.Aim=e.Pos;
        e.Windup=e.Preparation=e.Enraged?1.02f:1.25f;
        Sound?.Invoke(e.King?"edict":"scrape");
    }
}
