// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
using System.Numerics;
namespace Grimveil;

public partial class ArenaView
{
    bool finished;
    void PatternView(Enemy e)
    {
        if(e.King && e.Enraged)
        {
            Tether(e.Husk,e.Pos);
            var body=art["monarch"];
            cell.Set(3*body.Width/4,3*body.Height/4,body.Width,body.Height);
            box.Set(e.Husk.X-43,e.Husk.Y-46,e.Husk.X+43,e.Husk.Y+40);
            pixels.SetColorFilter(null);
            c.DrawBitmap(body,cell,box,pixels);
            Seal(e.Husk.X,e.Husk.Y,1.2f);
        }
        if(e.Windup<=0 && e.Swing<=0)return;
        bool warn=e.Windup>0;
        float q=warn?e.Windup/e.Preparation:0;
        var p=e.Aim;
        string color=warn?"#91c1352c":"#dcffac52";
        void Lane(Vector2 a,Vector2 b,float radius)
        {
            RayLine(a,b,radius*2,color);
            var side=Vector2.Normalize(new Vector2(a.Y-b.Y,b.X-a.X))*q*radius;
            RayLine(a+side,b+side,1.4f,bone);
            RayLine(a-side,b-side,1.4f,bone);
        }
        if(e.Pattern==Pattern.Web)
        {
            for(int j=-1;j<=1;j++)Lane(new(p.X+108*j,Enemy.Top),new(p.X+108*j,Enemy.Bottom),16);
            return;
        }
        if(e.Pattern==Pattern.Slash)
        {
            foreach(int sign in new[]{-1,1})
            {
                Vector2 d=new(450,450*sign);
                Lane(p-d,p+d,17);
            }
            return;
        }
        ink.SetStyle(G.Paint.Style.Stroke!);
        if(e.Pattern==Pattern.Pulse)
        {
            ink.StrokeWidth=94;ink.Color=Tint(color);
            c.DrawCircle(p.X,p.Y,109,ink);
            ink.StrokeWidth=2;ink.Color=Tint(bone);
            c.DrawCircle(p.X,p.Y,62+94*q,ink);
        }
        else for(int i=0;i<e.RuneCount;i++)
        {
            var r=e.Runes[i];
            ink.StrokeWidth=44;ink.Color=Tint(color);
            c.DrawCircle(r.X,r.Y,22,ink);
            ink.StrokeWidth=2;ink.Color=Tint(bone);
            c.DrawCircle(r.X,r.Y,44*q,ink);
        }
        ink.SetStyle(G.Paint.Style.Fill!);
    }

    // Her hücre komşularıyla aynı kenarı paylaşır. Taş bordürler yalnız açık kenarlarda çizilir.
    void Masonry(Battle.Tile tile)
    {
        bool wall=tile.Kind=='B', fire=tile.Kind=='L';
        bool snow=game.Room is >=6 and <=10;
        for(int x=tile.X;x<tile.X+tile.W;x+=24)
        for(int y=tile.Y;y<tile.Y+tile.H;y+=24)
        {
            bool Adjacent(int dx,int dy)=>game.Tiles.Any(t=>t.Kind==tile.Kind && t.Contains(new Vector2(x+12+dx,y+12+dy)));
            bool topSide=!Adjacent(0,-24), bottomSide=!Adjacent(0,24);
            bool west=!Adjacent(-24,0),east=!Adjacent(24,0);
            int z=y+30;
            if(wall)
            {
                if(bottomSide)
                {
                    Bar(x,z+5,24,24,"#96070910");
                    Bar(x,z+4,24,20,"#14131e");
                    Bar(x+1,z+6,22,8,"#464354");
                    Bar(x+1,z+15,11,7,"#302c38");
                    Bar(x+13,z+15,10,7,"#363443");
                    Bar(x+2,z+6,21,1,"#786964");
                }
                Bar(x,z-18,24,24,"#272937");
                Bar(x+1,z-17,22,22,(x/24+y/24)%2==0?"#696476":"#5b5967");
                Bar(x+2,z-16,20,2,snow?"#c0d5de":"#aa9881");
                Bar(x+2,z-13,2,15,"#88808a");
                Bar(x+15,z,7,2,"#4c4957");
                if(topSide)Bar(x,z-18,24,2,snow?"#dceaff":"#ae9b87");
                if(east)Bar(x+22,z-17,2,23,"#373142");
                continue;
            }
            Bar(x,z,24,24,"#090812");
            if(fire)
            {
                int left=595+((x/24+y/24)%5)*107;
                molten.Set(left,692,left+108,749);
                box.Set(x,z,x+24,z+24);
                pixels.SetColorFilter(null);
                c.DrawBitmap(art["terrain"],molten,box,pixels);
                Bar(x,z+9,24,2,"#95ffb73d");
            }
            else if(topSide)
            {
                Bar(x,z,24,10,"#201f2d");
                Bar(x+1,z,22,6,"#313040");
            }
            string rim=snow?"#90a9bc":fire?"#9a5941":"#655c60";
            if(topSide){Bar(x,z-5,24,5,"#201d25");Bar(x+1,z-5,22,3,rim);}
            if(bottomSide){Bar(x,z+24,24,5,"#231f2a");Bar(x+1,z+24,22,3,rim);}
            if(west){Bar(x-5,z,5,24,"#211e27");Bar(x-5,z+1,3,22,rim);}
            if(east){Bar(x+24,z,5,24,"#211e27");Bar(x+26,z+1,3,22,rim);}
        }
    }
}
