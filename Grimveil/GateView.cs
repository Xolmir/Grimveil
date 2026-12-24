// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
using System.Numerics;

namespace Grimveil;
public partial class ArenaView
{
    bool practice;
    void GateTelegraph(Enemy e)
    {
        bool charging=e.Windup>0;
        if(!charging && e.Swing<=0)return;
        var p=e.Pos;
        float fraction=charging?Math.Clamp(e.Windup/e.Preparation,0,1):Math.Clamp(e.Swing/.32f,0,1);
        if(e.Move==GateMove.Hook)
        {
            var end=e.HookEnd;
            if(charging)
            {
                RayLine(p,end,2*e.HookRadius,"#95ad3821");
                ink.Color=Tint("#95ad3821");
                c.DrawCircle(end.X,end.Y,e.HookRadius,ink);
                c.DrawCircle(p.X,p.Y,e.HookRadius,ink);
                RayLine(p,Vector2.Lerp(p,end,1-fraction),3,"#ffca77");
            }
            else
            {
                var tip=e.Missed?Vector2.Lerp(p,end,Math.Min(1,fraction*1.6f)):game.Hero;
                RayLine(p,tip,4,"#211b1c");
                int n=Math.Max(1,(int)(Vector2.Distance(p,tip)/8));
                ink.Color=Tint("#eab466");
                ink.StrokeWidth=1.5f;
                ink.SetStyle(G.Paint.Style.Stroke!);
                for(int i=1;i<=n;i++)
                {
                    var q=Vector2.Lerp(p,tip,i/(float)n);
                    c.DrawCircle(q.X,q.Y,i==n?6:3.3f,ink);
                }
                ink.SetStyle(G.Paint.Style.Fill!);
            }
            return;
        }
        bool ring=e.Move==GateMove.Quake;
        float outer=ring?Enemy.Outer:e.AxeRadius,inner=ring?Enemy.Inner:0;
        ink.SetStyle(G.Paint.Style.Stroke!);
        ink.StrokeWidth=outer-inner;
        ink.Color=charging?Tint("#77cc3419"):G.Color.Argb((int)(145*fraction),255,128,49);
        c.DrawCircle(p.X,p.Y,(inner+outer)/2,ink);
        ink.Color=Tint("#ff9758");
        ink.StrokeWidth=1.6f;
        c.DrawCircle(p.X,p.Y,outer,ink);
        if(ring)c.DrawCircle(p.X,p.Y,inner,ink);
        ink.Color=Tint(bone);
        ink.StrokeWidth=charging?2:4*fraction;
        c.DrawCircle(p.X,p.Y,inner+(outer-inner)*(charging?fraction:1-fraction),ink);
        ink.SetStyle(G.Paint.Style.Fill!);
    }

    void GateHeading()
    {
        var e=game.Enemies.Find(x=>x.Elite||x.Jailer);
        if(e==null)
        {
            if(game.Arrival>0 && game.Campaign && !game.Clear)
            {
                Bar(64,54-edge,232,30,"#ac10121b");
                Text(game.Room+"   /   "+T(game.FloorName(game.Room)),74-edge,14,bone);
            }
            return;
        }
        float y=48-edge;
        Bar(45,y,270,39,"#e50f1018");
        Text(e.Jailer?"Zincir Nöbetçisi":e.Executioner?"Kapı Celladı":e.King?"Kızıl Hükümdar":game.FloorName(game.Room),y+16,13,bone);
        float fill=Math.Clamp((float)e.Health/e.MaxLife,0,1);
        Bar(56,y+23,248,6,"#513231");
        Bar(56,y+23,248*fill,6,e.Enraged?"#ff902c":"#c94b37");
        if(e.Boss)Bar(179,y+22,2,8,gold);
        string caption=e.Windup>0?e.Move switch
        {
            GateMove.Hook=>"ZİNCİR",
            GateMove.Cleave=>"BALTA",
            _=>"ARTÇI HALKA"
        }:e.Missed && e.Recovery>0?"ZİNCİR BOŞTA":"";
        if(e.Ram || e.Special)caption=e.Windup<=0?"":e.Ram?(e.Rush?"BUZ HÜCUMU":"KALKAN"):
            e.Pattern switch{Pattern.Web=>"LAV YOLLARI",Pattern.Meteors=>"KÜL YAĞMURU",Pattern.Pulse=>"ÇAN DALGASI",Pattern.Bells=>"MÜHÜRLER",_=>"ÇAPRAZ KESİK"};
        if(caption.Length>0)
        {
            Text(caption,y+57,12,dark);
            Text(caption,y+56,12,e.Windup>0?"#ffd098":jade);
        }
        if(e.Windup>0 && !e.Ram)
        {
            ink.Color=Tint("#101018");
            c.DrawCircle(game.Hero.X,game.Hero.Y,5,ink);
            ink.Color=Tint((e.Special?e.InPattern(game.Hero):e.InGateAttack(game.Hero))?blood:jade);
            c.DrawCircle(game.Hero.X,game.Hero.Y,3,ink);
        }
    }
}
