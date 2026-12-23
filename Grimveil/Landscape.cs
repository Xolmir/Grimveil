using G = Android.Graphics;
using System.Numerics;
namespace Grimveil;

public partial class ArenaView
{
    readonly G.Rect[] landscapes=[new(1,0,511,1024),new(513,0,1023,1024),new(1025,0,1535,1024)];
    readonly G.Rect[] rulers=[new(0,0,570,539),new(588,0,1254,539),new(0,544,600,1254),new(605,544,1254,1254)];
    G.Bitmap? ground;
    Battle.Tile[]? cachedTiles;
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
        c.DrawBitmap(art["passes"],landscapes[g.Room-1],box,null);
        foreach(var t in g.Tiles)
        {
            float x=t.X,y=t.Y+30,w=t.W,h=t.H;
            if(t.Kind=='L')
            {
                pixels.FilterBitmap=true;
                pixels.SetColorFilter(null);
                box.Set(x-13,y-6,x+w+13,y+h+6);
                c.DrawBitmap(art["terrain"],terrain[1],box,pixels);
                // Doku şeritleri ayak testindeki kırık kenarlar arasında kalır.
                for(int j=0;j<12;j++)
                {
                    float u=(j+.5f)/12, l=x+j*w/12, a=t.Rim(u,false), b=t.Rim(u,true);
                    molten.Set(640+j*47,691,687+j*47,750);
                    box.Set(l,a,l+w/12+.1f,b);
                    c.DrawBitmap(art["terrain"],molten,box,pixels);
                }
                pixels.FilterBitmap=false;
                continue;
            }
            bool wall=t.Kind=='B';
            if(wall)box.Set(x-3,y-20,x+w+3,y+h+2);
            else box.Set(x-7,y-5,x+w+7,y+h+6);
            pixels.FilterBitmap=true;
            pixels.SetColorFilter(null);
            c.DrawBitmap(art["terrain"],terrain[wall?0:1],box,pixels);
            pixels.FilterBitmap=false;
            for(int j=0;j<10;j++)
            {
                float px=x+(j*31+t.Y)%w,py=y+h+2+j*j%11;
                Bar(px,py,2+j%4,2,"#82090913");
                Bar(px,py-1,2+j%3,1,g.Room==2?"#aa9daaba":"#aa786759");
            }
        }
        cachedTiles=g.Tiles;
        c=screen;
    }
    readonly float[] flakes=new float[168];
    void Floor()
    {
        var g=game;
        if(ground==null || ground.Width!=Width || ground.Height!=Height || cachedTiles!=g.Tiles)BakeGround();
        box.Set(-left/scale,-edge,360+left/scale,640+edge);
        c.DrawBitmap(ground!,null,box,null);
        foreach(var t in g.Tiles)
            if(t.Kind=='L')for(int i=0;i<4;i++)
                Bar(t.X+(i+.5f)*t.W/4,t.Y+42-(g.Time*16+i*7)%22,1,2,"#ffc679");
        bool snow=g.Room==2;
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
            Text(g.Room==1?"Ay Mezarlığı":"Kızıl Zirve",70,13,bone);
        }
    }

    void Lord(Enemy e,float fade)
    {
        var src=rulers[(e.Boss?2:0)+(e.Windup>0 || e.Swing>0?1:0)];
        float h=e.Boss?93:74,w=h*src.Width()/src.Height();
        float bob=MathF.Sin(game.Time*(e.Boss?3:7))*(e.Boss?5:2);
        c.Save();
        c.Translate(e.Pos.X,e.Pos.Y+30);
        ink.Color=G.Color.ParseColor("#81080012");
        c.DrawOval(-29,-6,29,4,ink);
        if((e.Windup>0?e.Aim.X:game.Hero.X)>e.Pos.X)c.Scale(-1,1);
        if(e.Flash>0)c.Rotate(6);
        box.Set(-w/2,bob-h,w/2,bob);
        pixels.Alpha=(int)(255*(1-fade));
        pixels.FilterBitmap=true;
        pixels.SetColorFilter(null);
        c.ClipRect(-w,bob-h*(1-fade),w,10);
        c.DrawBitmap(art["lords"],src,box,pixels);
        pixels.Alpha=255;
        pixels.FilterBitmap=false;
        c.Restore();
        if(fade>0)Fragments(e.Pos.X,e.Pos.Y+30-h*(1-fade),fade,false);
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
