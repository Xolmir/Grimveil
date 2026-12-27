// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
using System.Numerics;
namespace Grimveil;

public partial class ArenaView
{
    readonly G.Rect[] landscapes=[new(1,0,511,1024),new(513,0,1023,1024),new(1025,0,1535,1024)];
    G.Bitmap? ground;
    Battle.Tile[]? cachedTiles;
    int cachedRoom;
    readonly G.Rect molten=new();
    void BakeGround()
    {
        var g=game;
        var screen=c;
        ground?.Dispose();
        // Sabit zemin yalnız oda veya çözünürlük değiştiğinde hazırlanır.
        ground=G.Bitmap.CreateBitmap(Width,Height,G.Bitmap.Config.Argb8888!)!;
        using var canvas=new G.Canvas(ground);
        c=canvas;
        c.Translate(left,top);
        c.Scale(scale,scale);
        box.Set(0,-edge,360,640+edge);
        var (key,index)=!g.Campaign?("passes",g.Room-1):g.Room switch
        {
            1=>("passes",0),2=>("gates",0),3=>("passes",1),4=>("gates",1),5=>("gates",2),
            6 or 8 or 10=>("peaks",0),7 or 9=>("passes",1),
            12 or 14=>("gates",1),11 or 13 or 15=>("peaks",1),
            16 or 18=>("passes",2),17 or 19=>("peaks",0),_=>("peaks",2)
        };
        cachedRoom=g.Room;
        c.DrawBitmap(art[key],landscapes[index],box,null);
        foreach(var t in g.Tiles)
        {
            Masonry(t);
        }
        cachedTiles=g.Tiles;
        c=screen;
    }
    readonly float[] flakes=new float[168];
    void Floor()
    {
        var g=game;
        if(ground==null || ground.Width!=Width || ground.Height!=Height || cachedTiles!=g.Tiles || cachedRoom!=g.Room)BakeGround();
        box.Set(-left/scale,-edge,360+left/scale,640+edge);
        c.DrawBitmap(ground!,null,box,null);
        foreach(var t in g.Tiles)
            if(t.Kind=='L')for(int i=0;i<4;i++)
                Bar(t.X+(i+.5f)*t.W/4,t.Y+42-(g.Time*16+i*7)%22,1,2,"#ffc679");
        bool snow=g.Campaign?g.Room is >=6 and <=10 || g.Room is 17 or 19:g.Room==2;
        for(int j=0;j<(snow?84:26);j++)
        {
            float depth=1+j%4*.4f;
            float px=(j*113+g.Time*depth*6+12*MathF.Sin(g.Time+j)+360)%360;
            float py=(j*53+g.Time*depth*(snow?19:9))%(640+2*edge)-edge;
            flakes[j*2]=px;
            flakes[j*2+1]=snow?py:640-py;
        }
        ink.Color=G.Color.ParseColor(snow?"#99e4f7ff":"#bdffad59");
        ink.StrokeWidth=1.35f;
        c.DrawPoints(flakes,0,snow?168:52,ink);
        ink.StrokeWidth=1;
        if(g.ExitOpen)
        {
            for(int i=0;i<3;i++)
            {
                float py=132-(g.Time*28+18*i)%54;
                RayLine(new(171,py),new(180,py-5),2,jade);
                RayLine(new(189,py),new(180,py-5),2,jade);
            }
            Text(g.FloorName(g.Room+1),70,13,bone);
        }
    }

    void Lord(Enemy e,float fade)
    {
        float progress=Math.Clamp(1-e.Windup/e.Warning,0,1);
        int frame=fade>0 ? 12+Math.Min(3,(int)(fade*5)) :
            e.Dash>0 || e.Swing>0 ? 7 :
            e.Flash>0 ? 8+Math.Clamp((int)((.24f-e.Flash)*16),0,3) :
            e.Windup>0 ? 4+(int)(progress*3) :
            e.Recovery>0 ? 11 : (int)(game.Time*6)%4;
        bool chained=e.Executioner || e.Jailer;
        if(chained && fade==0)
        {
            if(e.Windup>0)frame=e.Move==GateMove.Hook?4:6;
            else if(e.Swing>0)frame=e.Move==GateMove.Hook?5:7;
            else if(e.Missed && e.Recovery>0)frame=10;
        }
        var atlas=art[e.Weaver?"weaver":chained?"warden":e.Boss?"monarch":"frost"];
        int col=frame%4,rowId=frame/4;
        cell.Set(col*atlas.Width/4,rowId*atlas.Height/4,(col+1)*atlas.Width/4,(rowId+1)*atlas.Height/4);
        float h=e.Executioner?108:e.Jailer?72:e.Boss?100:88;
        float bob=fade>0?0:MathF.Sin(game.Time*(e.Boss?3:7))*(e.Boss?4:1.5f);
        float kick=fade==0?Math.Max(0,e.Flash)*25:0;
        c.Save();
        c.Translate(e.Pos.X,e.Pos.Y+35);
        ink.Color=Tint("#81080012");
        c.DrawOval(-29,-6,29,4,ink);
        if((chained?(e.Move==GateMove.Hook && (e.Windup>0 || e.Swing>0)?e.HookEnd.X:game.Hero.X):e.Windup>0 || e.Dash>0?e.Aim.X:game.Hero.X)>e.Pos.X)c.Scale(-1,1);
        c.Translate(kick,0);
        box.Set(-h/2,bob-h,h/2,bob);
        pixels.Alpha=(int)(255*Math.Clamp((1-fade)*4,0,1));
        pixels.FilterBitmap=true;
        pixels.SetColorFilter(null);
        c.DrawBitmap(atlas,cell,box,pixels);
        if(e.King && e.Enraged && fade==0)
        {
            pixels.SetColorFilter(ghost);
            pixels.Alpha=125;
            c.DrawBitmap(atlas,cell,box,pixels);
            pixels.SetColorFilter(null);
            pixels.Alpha=255;
        }
        if(e.Flash>.16f && fade==0)
        {
            pixels.SetColorFilter(ghost);
            pixels.Alpha=110;
            c.DrawBitmap(atlas,cell,box,pixels);
            pixels.SetColorFilter(null);
        }
        pixels.Alpha=255;
        pixels.FilterBitmap=false;
        if(e.Enraged && fade==0)
        {
            float a=game.Time*2;
            for(int i=0;i<6;i++,a+=1.047f)
                Bar(32*MathF.Cos(a),-68+10*MathF.Sin(a),3,3,"#ff953c");
        }
        c.Restore();
        if(fade>.56f)Fragments(e.Pos.X,e.Pos.Y+15,(fade-.56f)/.44f,e.Ram);
        else if(fade==0 && e.Flash>0)Fragments(e.Pos.X,e.Pos.Y-4,(1-e.Flash/.24f)*.5f,e.Ram);
    }

    void Seal(float x,float y,float size)
    {
        c.Save();
        c.Translate(x,y);c.Scale(size,size);
        ink.SetStyle(G.Paint.Style.Stroke!);
        ink.StrokeWidth=1.3f;
        ink.Color=G.Color.ParseColor(game.Active?jade:"#ffba6b");
        box.Set(-7,-7,7,7);
        for(int i=0;i<3;i++)c.DrawArc(box,16+i*120,88,false,ink);
        ink.SetStyle(G.Paint.Style.Fill!);
        RayLine(new(-2,4),new(1,-8),1.7f,bone);
        RayLine(new(2,-3),new(0,9),1.4f,jade);
        RayLine(new(-5,1),new(5,-2),1,bone);
        c.Restore();
    }

    void Wounded(int frame,float x,float y)
    {
        float life=(float)game.Health/game.MaxHealth, power=game.Power;
        int wounds=life<=.15f?3:life<=.4f?2:life<=.7f?1:0;
        float pulse=.5f+.5f*MathF.Sin(game.Time*(5+power*11));
        c.Save();
        c.Translate(x+MathF.Sin(game.Time*40)*power*power*1.6f,y+29);
        if(facingLeft)c.Scale(-1,1);
        c.Rotate(wounds*2.4f-(game.Hurt>0?7:0));
        c.Scale(1,1-wounds*.035f);
        // Hasarlı atkının uçları kademeli olarak yırtılır.
        c.Save();
        if(wounds>0 && frame<12)
        {
            ray.Rewind();
            float tail=-39+wounds*4;
            ray.MoveTo(-46,-86);
            ray.LineTo(46,-86);ray.LineTo(46,18);
            ray.LineTo(-46,18);ray.LineTo(-46,-20);
            ray.LineTo(tail,-23);ray.LineTo(tail+5,-28);
            ray.LineTo(tail-2,-28);ray.LineTo(tail+6,-36);
            ray.LineTo(-46,-41);ray.Close();
            c.ClipPath(ray);
        }
        Knight(frame,0,-29,85,false);
        c.Restore();
        for(int j=0;j<wounds;j++)
        {
            float a=-9+j*7,b=-37+j*4;
            RayLine(new(a,b),new(a+4,b+3),2,dark);
            RayLine(new(a+4,b+3),new(a,b+8),2,dark);
            RayLine(new(a,b+8),new(a+5,b+12),1.4f,"#ce5739");
            float f=(game.Time*14+j*6)%17;
            Bar(-14-j*3,-34+f,2,3,"#b64625");
        }
        if(power>.07f)
        {
            ink.Color=G.Color.Argb((int)(power*(60+70*pulse)),255,114,33);
            c.DrawCircle(0,-28,6+power*(7+4*pulse),ink);
            Seal(0,-28,.45f+power*.42f);
            for(int i=0;i<power*10;i++)
            {
                float f=(game.Time*29+i*15)%39;
                Bar(-15+i*11%32,-23-f,1.5f,2.5f,"#ffc37c");
            }
        }
        c.Restore();
    }
}
