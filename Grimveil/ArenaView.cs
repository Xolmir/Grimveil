// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
using System.Numerics;
using System.Diagnostics;
namespace Grimveil;

public partial class ArenaView : SurfaceView
{
    static readonly Dictionary<string,G.Color> palette=new();
    static G.Color Tint(string hex)
    {
        if(!palette.TryGetValue(hex,out var color))palette[hex]=color=G.Color.ParseColor(hex);
        return color;
    }
    readonly Dictionary<string,G.Bitmap> art = new();
    readonly G.Paint ink = new() { AntiAlias=true, TextAlign=G.Paint.Align.Center };
    readonly G.Paint pixels = new() { FilterBitmap=false };
    readonly G.RectF box = new();
    readonly G.ColorFilter ghost = new G.PorterDuffColorFilter(Tint("#adffeb"),G.PorterDuff.Mode.SrcAtop!);
    readonly Stopwatch clock = Stopwatch.StartNew();
    Battle game = new();
    Vector2 origin;
    float scale=1, top, left;
    bool touching;
    G.Canvas c = null!;
    const string bone="#ffebc9", jade="#afffe5", blood="#ed6243", dark="#11121d";

    public ArenaView(GameContext context) : base(context)
    {
        foreach(var file in context.Assets!.List("")!.Where(f=>f.EndsWith(".png") && f is not ("lords.png" or "story.png" or "court.png" or "rooms.png")))
        {
            using var stream=context.Assets.Open(file);
            art[file[..^4]]=G.BitmapFactory.DecodeStream(stream)!;
        }
        audio=new AudioBank(context){Muted=Preferences.Default.Get("muted",false)};
        SetWillNotDraw(false);
    }

    void Bar(float x,float y,float w,float h,string color)
    {
        ink.Color=Tint(color);
        c.DrawRect(x,y,x+w,y+h,ink);
    }
    void Text(string s,float y,float size,string color=bone,float x=180)
    {
        ink.Color=Tint(color);
        ink.TextSize=size;
        ink.FakeBoldText=true;
        c.DrawText(T(s),x,y,ink);
    }
    void Sprite(string name,float x,float y,float w,bool spirit=false)
    {
        var b=art[name];
        float h=w*b.Height/b.Width;
        box.Set(x-w/2,y-h/2,x+w/2,y+h/2);
        pixels.SetColorFilter(spirit ? ghost : null);
        c.DrawBitmap(b,null,box,pixels);
    }
    protected override void OnDraw(G.Canvas canvas)
    {
        c=canvas;
        c.DrawColor(Tint(dark));
        scale=Math.Min(Width/360f,Height/640f);
        top=(Height-scale*640)/2;
        left=(Width-scale*360)/2;
        c.Save();
        c.Translate(left,top);
        c.Scale(scale,scale);
        edge=top/scale;
        game.Bottom=Math.Min(735,640+edge-43);
        #if WINDOWS
        float dt=Math.Min(.25f,(float)clock.Elapsed.TotalSeconds);
#else
        float dt=Math.Min(.05f,(float)clock.Elapsed.TotalSeconds);
#endif
        clock.Restart();
        if(comic>=0)
        {
            Comic(dt);
            Announce(dt);
            c.Restore();
            return;
        }
        if(death>0)
        {
            death=Math.Max(0,death-dt);
            DeathScene();
            c.Restore();
            PostInvalidateOnAnimation();
            return;
        }
        if(game.Phase==Phase.Menu)menuTime+=dt;
        if(!paused && ashes>0)ashes=Math.Max(0,ashes-dt);
        if(!paused && (game.Phase==Phase.Fight || (game.Phase==Phase.Choice && transition>0)))
        {

            if (transition > 0) transition=Math.Max(0,transition-dt);
            else
            {
                bool active=game.Active;
                bool playing=game.Phase==Phase.Fight;
                int room=game.Room;
#if WINDOWS
                if(!touching)game.Direction=Keyboard();
#endif
                // Limit each collision step while keeping pace on slower Windows displays.
                int steps=Math.Max(1,(int)MathF.Ceiling(dt/.05f));
                for(int step=0;step<steps;step++)
                {
                    game.Step(dt/steps);
                    if(game.Phase!=Phase.Fight || game.Active!=active || game.Room!=room)break;
                }
                journal.Track(game);
                SaveResult();
                if(game.Phase==Phase.Choice)offerDown=-1;
                if(game.Room!=room){ touching=false; ashes=0; }
                if(playing && game.Phase==Phase.Defeat)
                {
                    death=1.6f;
                    lostSoul=active;
                    DeathScene();
                    c.Restore();
                    PostInvalidateOnAnimation();
                    return;
                }
                if(!active && game.Active)
                {
                    transition=1.15f;
                    beat=0; links=4;
                    // Ayrılma sesi Battle tarafından bir kez çalınır. Son darbe sesini kesme.
                }
                if(game.Active)
                {
                    if((beat-=dt)<=0){ audio.Play("heart"); beat=.56f+game.Remaining*.042f; }
                    if(game.Remaining<links-1){links--;audio.Play("chain");}
                    wind=0;
                }
                else if(game.Phase==Phase.Fight && game.Returning<=0 && (wind-=dt)<=0)
                { audio.Play("wind"); wind=4; }
            }
        }
        if(game.Phase!=Phase.Fight)touching=false;
        if(game.Phase==Phase.Choice){if(transition>0)DrawBattle();else OfferScreen();}
        else if(game.Phase!=Phase.Fight) Cover();
        else DrawBattle();
        Announce(dt);
        c.Restore();
        if(!paused && (game.Phase==Phase.Fight || transition>0 || ashes>0 || (game.Phase==Phase.Victory && game.Campaign && !finished))) PostInvalidateOnAnimation();
        if(game.Phase==Phase.Menu && !guide)PostInvalidateDelayed(40);
    }
    bool paused, facingLeft;
    float edge;
    readonly G.Rect[] frames = [new(28,110,604,530),new(637,102,1218,541),
        new(59,780,508,1156),new(615,700,1226,1196)];
    void Figure(int id,float x,float y,float width,bool flip,bool flash=false)
    {
        var src=frames[id];
        float h=width*src.Height()/src.Width();
        ink.Color=Tint("#80090810");
        c.DrawOval(x-width*.31f,y+h*.4f,x+width*.31f,y+h*.54f,ink);
        c.Save();
        c.Translate(x,y);
        if(flip)c.Scale(-1,1);
        float bob=MathF.Sin(game.Time*7+x*.01f);
        bob*=id==1?4:3;
        if(flash)c.Rotate(-8);
        box.Set(-width/2,-h/2+bob,width/2,h/2+bob);
        pixels.FilterBitmap=true;
        pixels.SetColorFilter(null);
        c.DrawBitmap(art["cast"],src,box,pixels);
        pixels.FilterBitmap=false;
        c.Restore();
    }
    static readonly string[] giftNames=Battle.Library.Select(g=>g.Title).ToArray();
    static readonly string[] giftEffects=Battle.Library.Select(g=>g.Description).ToArray();
    static readonly string[] tierColors=["#c0bcb4","#92dc95","#71c1ff","#d59dff","#ffbe54"];
    static readonly string[] tiers=["SIRADAN","SIRA DIŞI","NADİR","DESTANSI","EFSANEVİ"];
    static string Rarity(Gift gift)=>tierColors[Battle.Library[(int)gift].Tier];
    static readonly string[] glyphs=[
        "00000011/00000111/00001110/01011100/00111000/00110000/01001000/10000000",
        "00001110/00011100/00111000/01111110/00001100/00011000/00110000/00100000",
        "00000000/01100110/11111111/11111111/01111110/00111100/00011000/00000000",
        "00011000/01111110/11011011/11011011/01011010/01111110/00111100/00011000",
        "11111111/01000010/01100110/00111100/00011000/00111100/01111110/11111111",
        "00001000/00011000/00111010/01111110/11111111/11100111/01100110/00111100",
        "00111100/00111100/00111100/00111100/00111110/01111111/01111111/00000000",
        "00000000/00000111/00000011/00000101/00001000/11010000/11000000/11000000",
        "01000010/10100101/11111111/01111110/00111100/01100110/11000011/10000001"];
    void Rune(Gift gift,float x,float y,float size)
    {
        string bits=glyphs[Battle.Library[(int)gift].Icon];
        for(int j=0;j<8;j++)for(int i=0;i<8;i++)
            if(bits[j*9+i]=='1')Bar(x+i*size,y+j*size,size,size,Rarity(gift));
    }
    void OfferScreen()
    {
        DrawBattle();
        Bar(0,-edge,360,640+2*edge,"#d0090b16");
        Text(english?$"LEVEL  {game.Level}    ·    BASE DAMAGE +1":$"SEVİYE  {game.Level}    ·    TEMEL HASAR +1",62,12,jade);
        Heading("Bir güç seç",103,27);
        for(int i=0;i<3;i++)
        {
            var gift=game.Offers[i];
            var info=Battle.Library[(int)gift];
            float y=128+113*i;
            bool chosen=game.Picked==i;
            string tint=Rarity(gift);
            Bar(18,y,324,99,tint);
            int b=chosen?3:1;
            Bar(18+b,y+b,324-2*b,99-2*b,chosen?"#2a2836":"#121522");
            Bar(20,y+10,3,79,tint);
            Rune(gift,34,y+33,4);
            ink.TextAlign=G.Paint.Align.Left;
            Text(tiers[info.Tier],y+24,10,tint,80);
            Text(info.Title,y+50,17,bone,80);
            Text(info.Description,y+75,12,"#e4dcd1",80);
            ink.TextAlign=G.Paint.Align.Center;
            if(chosen)Text("◆",y+27,14,tint,317);
        }
        if(game.Picked<0)Text("Önce bir karta dokun",519,15,gold);
        else ActionLabel("Seçimi Onayla",513);
        Text(game.Active?english?FormattableString.Invariant($"Spirit paused   ·   {game.Remaining:0.0}s"):$"Ruh süresi durdu   ·   {game.Remaining:0.0} sn":"Savaş durdu",580,12,jade);
    }
    int offerDown=-1;
    Vector2 press;
    static int OfferAt(Vector2 p)
    {
        for(int i=0;i<3;i++)
            if(p.X>=18 && p.X<=342 && p.Y>=128+113*i && p.Y<=227+113*i)return i;
        return Math.Abs(p.Y-513)<=24 && Math.Abs(p.X-180)<=116?3:-1;
    }
    bool guide;
    float menuTime;
    readonly G.Typeface? titleFace=G.Typeface.Create("serif",G.TypefaceStyle.Bold);
    float StartY=>458+edge*.78f;
    void Heading(string title,float y,float size)
    {
        ink.SetTypeface(titleFace);
        Text(title,y+2,size,"#080912");
        Text(title,y,size,bone);
        ink.SetTypeface(null);
    }
    void ActionLabel(string label,float y)
    {
        Bar(64,y-24,232,48,"#e409101a");
        Bar(64,y-24,232,1,"#b99b71");
        Bar(64,y+23,232,1,"#b99b71");
        Text("◆",y+4,10,jade,65);
        Text("◆",y+4,10,jade,295);
        Heading(label,y+6,18);
    }
    void MainMenu()
    {
        box.Set(0,-edge,360,640+edge);
        c.DrawBitmap(art["menu"],null,box,null);
        float y=StartY;
        for(int i=0;i<25;i++)
        {
            float t=(menuTime*.13f+i*.133f)%1;
            float x=18+i*71%320+4*MathF.Sin(i+t*5);
            ink.Color=G.Color.Argb((int)(160*MathF.Sin(t*MathF.PI)),183,246,219);
            c.DrawRect(x,470-t*365,x+1.6f,472-t*365,ink);
        }
        if(page==6){Memorial();return;}
        if(page is 4 or 5){Loadout();return;}
        if(page!=0){MenuPage();return;}
        float logo=85-edge*.63f;
        for(int i=0;i<32;i++)
        {
            ink.Color=G.Color.Argb(159-5*i,5,9,18);
            c.DrawRect(0,-edge+6*i,360,-edge+6*(i+1),ink);
        }
        Heading("GRIMVEIL",logo,50);
        Bar(62,logo+22,93,1,"#b89d72");
        Bar(205,logo+22,93,1,"#b89d72");
        Seal(180,logo+22,1.48f+.09f*MathF.Sin(menuTime*2));
        if(guide)
        {
            Bar(15,122,330,411,"#f009101b");
            Heading("Nasıl oynanır?",161,22);
            string[] tips=["Sürükleyerek hareket et.","Silahın menzile giren düşmana otomatik vurur.",
                "Halka kapanmadan dışarı çık.","Işın parlayınca yana kaç.",
                "Düşman varken ruhun dolar.","Hasar almak bunu hızlandırır.",
                "Ruh hâlinde sıfır canda savaşabilirsin.","Süre dolmadan kırmızı şişeyi topla.",
                "Canın varsa savaş bitince bedene dönersin.","Her seviyede bir güç seç. Kuzeye ilerle."];
            for(int i=0;i<tips.Length;i++)
                Text(tips[i],201+i/2*64+i%2*20,13,i%2==0?jade:bone);
            ActionLabel("Geri",568);
            return;
        }
        // Avlunun basamaklarını aşağıya doğru gölgele.
        for(int i=0;i<40;i++)
        {
            ink.Color=G.Color.Argb(6*i,6,10,18);
            c.DrawRect(0,y-95+4*i,360,y-91+4*i,ink);
        }
        Bar(0,y+65,360,640+edge-y-65,"#f0060a12");
        Bar(40,y-30,280,60,"#f0091421");
        Bar(40,y-30,280,1,gold);
        Bar(40,y+29,280,1,gold);
        foreach(int x in new[]{40,320})Text("◆",y+5,13,gold,x);
        Heading("Son Çan",y+1,24);
        Text("20 KAT",y+19,10,jade);
        Text("Prova   ·   3 kat",y+67,14,bone,105);
        Text("Anıtlar",y+67,14,bone,255);
        Text("✦",y+67,13,gold);
        Bar(36,y+92,288,1,"#635644");
        Text("Rehber",y+126,13,jade,71);
        Text("Ayarlar",y+126,13,jade);
        Text("Ekip",y+126,13,jade,289);
    }
    bool victoryWait=>game.Phase==Phase.Victory && ashes>.03f;
    void Cover()
    {
        if(game.Phase==Phase.Menu){MainMenu();return;}
        if(game.Phase==Phase.Defeat)DeathScene();
        else DrawBattle();
        if(game.Campaign && game.Phase==Phase.Victory && !finished)
        {
            if(!victoryWait){audio.Play("home");comic=3;reveal=0;}
        }
        else if(!victoryWait)Report();
    }
    Guid runId;
    void SaveResult()
    {
        if(runId==Guid.Empty || game.Phase is not (Phase.Defeat or Phase.Victory))return;
        var result=new Upload(runId,game.Role.ToString(),game.Room,game.Defeated,
            Math.Max(1,(int)game.Time),game.Phase==Phase.Victory,!game.Campaign);
        runId=Guid.Empty;
        ScoresClient.Store(result,()=>Invalidate());
    }
    void NewRun()
    {
        runId=Guid.NewGuid();
        if(!journal.Open(selectedRelic))selectedRelic=Relic.None;
        game=new(role:selectedRole,relic:selectedRelic,campaign:!practice){Phase=Phase.Fight,Journal=journal,Sound=audio.Play,Slain=e=>{fallen=e;ashes=ashDuration=e.Elite?1.12f:.58f;}};
        page=0; powerPage=0; finished=false; journal.Track(game); sheet=false; ashes=wind=transition=death=beat=0;
        row=0;
        touching=facingLeft=paused=guide=false;
        clock.Restart();
        audio.Play("chime");
        Invalidate();
    }
    void ToggleSound()
    {
        audio.Muted=!audio.Muted;
        Preferences.Default.Set("muted",audio.Muted);
        if(audio.Muted)audio.Stop();else audio.Play("heal");
        Invalidate();
    }

    static readonly string[] digits=["75557","26227","71747","71717","55711","74717","74757","71111","75757","75717"];
    void Hud()
    {
        float y=14-edge;
        Bar(0,-edge,360,43,"#aa080910");
        Seal(24,y+8,1.4f);
        Bar(43,y,99,13,bone);
        Bar(44,y+1,97,11,dark);
        if(game.Feedback>0)Bar(45,y+2,95f*Math.Min(game.MaxHealth,game.Health+game.LastLoss*game.Feedback/.72f)/game.MaxHealth,9,bone);
        Bar(45,y+2,95f*game.Health/game.MaxHealth,9,blood);
        Text($"{game.Health} / {game.MaxHealth}",y+9.5f,9,"#ffffff",93);
        Bar(43,y+15,99,5,"#514255");
        Bar(44,y+16,game.Active?97f*game.Remaining/(game.Duration+game.Extension):.97f*game.Resolve,3,jade);
        if(game.StoredSoul)Text("Ruh hazır   ·   Sonraki katta",y+45,12,jade);
        Text(game.Room.ToString(),y+13,12,bone,270);
        int sec=(int)game.Time;
        for(int k=0;k<5;k++)
        {
            float x=157+k*11;
            if(k==2){Bar(x+2,y+3,3,3,bone);Bar(x+2,y+10,3,3,bone);continue;}
            int n=k switch{0=>sec/600%10,1=>sec/60%10,3=>sec/10%6,_=>sec%10};
            for(int j=0;j<5;j++)
                for(int i=0;i<3;i++)
                    if(((digits[n][j]-48)&(4>>i))!=0)Bar(x+i*2.75f,y+j*3,2.8f,3,bone);
        }
        for(int i=0;i<Math.Min(3,game.Gifts.Count);i++)Rune(game.Gifts[game.Gifts.Count-Math.Min(3,game.Gifts.Count)+i],217+i*15,y+1,1.45f);
        Text(T("Sv ")+game.Level,y+13,10,game.LevelFlash>0?jade:bone,301);
        Bar(285,y+17,32,3,"#665344");
        Bar(285,y+17,.32f*game.XP,3,"#f7c87a");
        Bar(327,y,4,15,bone);
        Bar(335,y,4,15,bone);
        if(sheet){Character();return;}
        if(paused){
            Bar(0,-edge,360,640+2*edge,"#aa090a11");
            Heading("Duraklatıldı",204,25);
            Text(T("Karakter   ·   Sv ")+game.Level,255,16,jade);
            ActionLabel("Devam Et",317);
            Text(audio.Muted?"Ses kapalı":"Ses açık",385,16,jade);
            Text("Ana Menü",444,16,bone);
        }
    }

    float transition;
    readonly G.Path ray=new();
    void Burst(float x,float y)
    {
        float t=1-transition/1.15f;
        float opacity=Math.Clamp(Math.Min(t*6,(1-t)*4),0,1);
        ink.Color=G.Color.Argb((int)(203*opacity),14,3,11);
        c.DrawRect(0,-edge,360,640+edge,ink);
        float radius=45+85*t+9*MathF.Sin(t*12);
        ink.Color=G.Color.Argb((int)(65*opacity),252,148,54);
        c.DrawCircle(x,y,radius,ink);
        c.DrawCircle(x,y,radius*.52f,ink);
    }
    void Unbind(float x,float y)
    {
        float t=1-transition/1.15f;
        float power=Math.Max(0,1-Math.Abs(t-.62f)*3);
        c.Save();
        c.Translate(x,y);
        if(power>0)
        {
            for(int i=0;i<12;i++)
            {
                c.Rotate(30);
                ray.Rewind();
                ray.MoveTo(-5,0);
                ray.LineTo(0,-power*(i%3==0?145:i%2==0?82:46));
                ray.LineTo(5,0);
                ray.Close();
                ink.Color=G.Color.Argb((int)(power*(i%2==0?255:153)),245,255,252);
                c.DrawPath(ray,ink);
            }
        }
        float k=Math.Min(1,transition*5)*(1.5f+power);
        c.Scale(k,k);
        Seal(0,-t*9,1+power*.6f);
        c.Restore();
    }
    readonly AudioBank audio;
    float beat,wind;
    int links=4, row;
    readonly G.Rect cell=new();
    void Knight(int frame,float x,float y,float size,bool flip,bool spectral=false)
    {
        int sx=frame%4*314, sy=frame/4*314;
        cell.Set(sx,sy,Math.Min(sx+314,1254),Math.Min(sy+314,1254));
        c.Save();
        c.Translate(x,y);
        if(flip)c.Scale(-1,1);
        box.Set(-size/2,-size/2,size/2,size/2);
        pixels.FilterBitmap=true;
        pixels.SetColorFilter(spectral?ghost:null);
        var atlas=art[game.Hunter?"hunter":"walk"];
        c.DrawBitmap(atlas,cell,box,pixels);
        if(spectral)
        {
            pixels.SetColorFilter(null);
            pixels.Alpha=135;
            c.DrawBitmap(atlas,cell,box,pixels);
            pixels.Alpha=255;
        }
        pixels.FilterBitmap=false;
        c.Restore();
    }
    void SoulLight(float x,float y)
    {
        float radius=108+5*MathF.Sin(game.Time*6);
        Bar(0,-edge,360,640+2*edge,"#b9070412");
        ink.Color=Tint("#43459a98");
        c.DrawCircle(x,y,radius,ink);
        c.DrawCircle(x,y,radius*.53f,ink);
    }
    void Tether(Vector2 body,Vector2 spirit)
    {
        var delta=spirit-body;
        float dist=delta.Length();
        if(dist<2) return;
        var side=new Vector2(-delta.Y,delta.X)/dist;
        int count=Math.Max(4,(int)(dist/11));
        ink.SetStyle(G.Paint.Style.Stroke!);
        for(int i=0;i<count;i++)
        {
            float u=(i+.5f)/count;
            float wave=MathF.Sin(u*3.14f);
            var q=body+delta*u+wave*(side*5*MathF.Sin(u*8-game.Time*5)+new Vector2(0,10));
            bool broken=game.Active && game.Remaining<3 && i%5>=MathF.Ceiling(game.Remaining);
            c.Save();
            c.Translate(q.X,q.Y);
            c.Rotate(57.3f*MathF.Atan2(delta.Y,delta.X)+8*MathF.Sin(game.Time*7+i));
            ink.StrokeWidth=1;
            ink.Color=G.Color.Argb((int)(117+70*MathF.Sin(i+game.Time*14)),140,252,242);
            c.DrawLine(-7,0,7,0,ink);
            ink.Color=Tint(broken?"#dd7565":jade);
            ink.StrokeWidth=1.7f;
            float h=i%2==0?3:1.7f;
            box.Set(-6,-h,6,h);
            c.DrawArc(box,35+i*71,broken?88:i%3==0?245:325,false,ink);
            if(broken || i%4==0){
                float fall=(game.Time*20+i*7)%16;
                c.DrawLine(1,fall,3,fall+2,ink);
            }
            c.Restore();
        }
        ink.SetStyle(G.Paint.Style.Fill!);
    }
    void DrawPlayer()
    {
        var g=game;
        float a=g.Hero.X,b=g.Hero.Y;
        if(g.Slash>0) facingLeft=g.Strike.X<0;
        else if(Math.Abs(g.Direction.X)>.1f) facingLeft=g.Direction.X<0;
        if(transition>0) Burst(a,b);
        if(g.Active || g.Returning>0)
        {
            var body=g.Body;
            if(g.Returning>0){
                ink.Color=Tint("#77a7ffde");
                c.DrawCircle(body.X,body.Y,37+5*MathF.Sin(g.Time*7),ink);
                Text("◆",body.Y-35,15,jade,body.X);
            }
            Knight(transition>.78f?14:15,body.X,body.Y-10,91,false);
            float lift=transition>0?Math.Clamp((.78f-transition)/.48f,0,1):1;
            float above=g.Returning>0?g.Returning/.58f:lift;
            float proximity=Math.Clamp(1-Vector2.Distance(g.Hero,body)/64,0,1);
            var spirit=g.Hero-new Vector2(0,above*(42*proximity+5*MathF.Sin(g.Time*5)));
            Tether(body,spirit);
            if(above>.01f)
            {
                if(g.Hunter)
                {
                    if(g.Surge>0)RayLine(spirit,spirit-g.Direction*48,13,"#75a1fff6");
                    Knight(g.Slash>0?13:(int)(g.Time*8)%4,spirit.X,spirit.Y,78*above,facingLeft,true);
                }
                else Figure(1,spirit.X,spirit.Y,94*above,facingLeft);
            }
            if(transition>0) Unbind(a,b-4);
        }
        else
        {
            bool moving=g.Direction.LengthSquared()>.01f;
            if(moving) row=Math.Abs(g.Direction.Y)>Math.Abs(g.Direction.X)?(g.Direction.Y<0?4:8):0;
            int frame=row+(moving?(int)(g.Time*10)%4:0);
            if(g.Slash>0)frame=g.Slash>.18f?12:13;
            float bob=moving?2*MathF.Sin(g.Time*15):2.7f*MathF.Sin(g.Time*3.8f);
            ink.Color=Tint("#850a0911");
            c.DrawOval(a-25,b+26,a+25,b+34,ink);
            Wounded(frame,a,b+bob);
        }
    }

    float death;
    bool lostSoul;
    Enemy? fallen;
    float ashes,ashDuration;
    readonly G.Rect[] poses=[
        new(20,35,298,280), new(333,35,599,280), new(643,35,915,280), new(958,35,1230,280),
        new(15,316,300,587),new(320,316,609,587),new(611,316,934,587),new(953,316,1236,587),
        new(5,632,303,900),new(318,632,611,900),new(626,632,931,900),new(945,632,1249,900),
        new(5,925,309,1220),new(314,925,554,1220),new(555,925,950,1220),new(951,925,1250,1220)];
    void Reaper(Enemy e,float fade=0)
    {
        int pose=e.Windup>0?(e.Windup>e.Warning*.64f?4:5):
            e.Swing>0?6:e.Recovery>0?7:(int)(game.Time*8)%4;
        if(fade>0) pose=7;
        var src=poses[pose+(e.Elite?8:0)];
        if(e.Caster)
        {
            int frame=pose+(e.Necro?8:0);
            int x0=frame%4*314,y0=frame/4*314;
            cell.Set(x0,y0,Math.Min(1254,x0+314),Math.Min(1254,y0+314));
            if(frame==13)cell.Right=580;
            if(frame==14)cell.Left=578;
            src=cell;
        }
        if(e.Elite || e.Jailer){Lord(e,fade);return;}
        float k=.23f;
        float w=k*src.Width(), h=k*src.Height();
        float x=e.Pos.X,y=e.Pos.Y+(e.Elite?36:25);
        c.Save();
        c.Translate(x,y);
        if(e.Caster && (e.Windup>0 || e.Swing>0)?e.Aim.X>=x:x<game.Hero.X)c.Scale(-1,1);
        if(e.Flash>0 && fade==0){c.Translate(e.Flash*27,0);c.Rotate(9);}
        box.Set(-w/2,-h,w/2,0);
        pixels.FilterBitmap=true;
        pixels.Alpha=(int)(255*(1-fade));
        pixels.SetColorFilter(null);
        if(fade>0)c.ClipRect(-w,-h*(1-fade),w,h);
        var atlas=art[e.Caster?"mages":"foes"];
        c.DrawBitmap(atlas,src,box,pixels);
        if(e.Flash>.1f && fade==0)
        {
            pixels.Alpha=145;
            pixels.SetColorFilter(ghost);
            c.DrawBitmap(atlas,src,box,pixels);
            pixels.SetColorFilter(null);
        }
        pixels.Alpha=255;
        pixels.FilterBitmap=false;
        c.Restore();
        if(fade>0) Fragments(x,y-h*(1-fade),fade,false);
    }
    void Fragments(float x,float y,float t,bool soul)
    {
        for(int i=0;i<32;i++)
        {
            float a=i*2.4f, r=(20+i%7*11)*t;
            ink.Color=G.Color.Argb((int)(255*(1-t)),soul?167:255,soul?255:166,soul?234:89);
            float px=x+MathF.Cos(a)*r,py=y+MathF.Sin(a)*r-t*38;
            c.DrawRect(px,py,px+2+i%3,py+3,ink);
        }
    }
    void DeathScene()
    {
        float t=1-death/1.6f;
        var g=game;
        var pos=lostSoul?g.Body:g.Hero;
        box.Set(0,-edge,360,640+edge);
        Floor();
        foreach(var e in g.Enemies)Reaper(e);
        ink.Color=G.Color.Argb((int)(75+55*t),9,6,17);
        c.DrawRect(0,-edge,360,640+edge,ink);
        Knight(lostSoul || t>.39f?15:14,pos.X,pos.Y-10,91,false);
        if(lostSoul)
        {
            var q=g.Hero-new Vector2(0,24+40*t);
            if(t<.22f)Tether(pos,q);
            float f=Math.Clamp((t-.18f)*1.6f,0,1);
            pixels.Alpha=(int)(255*(1-f));
            if(g.Hunter)Knight(14,q.X,q.Y,78,facingLeft);else Figure(1,q.X,q.Y,94,facingLeft);
            pixels.Alpha=255;
            Fragments(q.X,q.Y,f,true);
            Fragments((pos.X+q.X)/2,(pos.Y+q.Y)/2,f,true);
        }
        else Fragments(pos.X,pos.Y,t,false);
    }


    void RayLine(Vector2 start,Vector2 end,float width,string color)
    {
        ink.Color=Tint(color);
        ink.StrokeWidth=width;
        c.DrawLine(start.X,start.Y,end.X,end.Y,ink);
        ink.StrokeWidth=1;
    }
    void DrawBattle()
    {
        var g=game;
        box.Set(0,-edge,360,640+edge); Floor();

        if((g.Active && transition<.5f) || g.Returning>0) SoulLight(g.Hero.X,g.Hero.Y);
        if(g.FrostTime>0)
        {
            RayLine(g.FrostFrom,g.FrostTo,32,"#8868cee9");
            RayLine(g.FrostFrom,g.FrostTo,3,"#bbf3ffff");
        }
        foreach(var e in g.Enemies)
        {
            float x=e.Pos.X,y=e.Pos.Y;
            if(e.Special)PatternView(e);
            else if(e.Executioner || e.Jailer)GateTelegraph(e);
            else if(e.Windup>0)
            {
                ink.Color=Tint("#61f34521");
                if(e.CastingBeam)
                {
                    float charge=1-e.Windup/Enemy.ChargeTime;
                    bool locked=e.Windup<=Enemy.LockedTime;
                    RayLine(e.BeamStart,e.BeamEnd,2*Enemy.BeamRadius+4,e.Necro?"#504ad098":"#409358ed");
                    RayLine(e.BeamStart,e.BeamEnd,locked?5:2,locked?bone:e.Necro?"#8dfcba":"#b493d8");
                }
                else if(e.Caster)
                {
                    ink.Color=Tint(e.Reviving?"#7398ff98":"#779269ff");
                    ink.StrokeWidth=2;
                    c.DrawLine(x,y,e.Aim.X,e.Aim.Y,ink);
                    c.DrawCircle(e.Aim.X,e.Aim.Y,31,ink);
                    ink.SetStyle(G.Paint.Style.Stroke!);
                    ink.Color=Tint(e.Reviving?jade:"#ead5ff");
                    c.DrawCircle(e.Aim.X,e.Aim.Y,31*e.Windup/(e.Reviving?1.45f:1.12f),ink);
                    ink.SetStyle(G.Paint.Style.Fill!);
                }
                else if(e.Rush)
                {
                    RayLine(e.DashStart,e.DashEnd,46,"#92ce4321");
                    ink.Color=Tint("#92ce4321");
                    c.DrawCircle(e.DashEnd.X,e.DashEnd.Y,22,ink);
                    c.DrawCircle(x,y,22,ink);
                    RayLine(e.DashStart,Vector2.Lerp(e.DashStart,e.DashEnd,1-e.Windup/e.Warning),4,bone);
                }
                else if(e.Cross)
                {
                    Bar(e.Aim.X-Enemy.Width,Enemy.Top,2*Enemy.Width,Enemy.Bottom-Enemy.Top,"#80e74625");
                    Bar(0,e.Aim.Y-Enemy.Width,360,2*Enemy.Width,"#80e74625");
                    float offset=Enemy.Width*e.Windup/e.Warning;
                    foreach(int sign in new[]{-1,1}){
                        Bar(e.Aim.X+offset*sign,Enemy.Top,1,Enemy.Bottom-Enemy.Top,bone);
                        Bar(0,e.Aim.Y+offset*sign,360,1,bone);
                    }
                }
                else
                {
                float radius=e.Radius;
                c.DrawCircle(e.Aim.X,e.Aim.Y,radius,ink);
                ink.SetStyle(G.Paint.Style.Stroke!);
                ink.StrokeWidth=2;
                ink.Color=Tint("#ff7351");
                c.DrawCircle(e.Aim.X,e.Aim.Y,radius,ink);
                ink.Color=Tint("#ffebc9");
                c.DrawCircle(e.Aim.X,e.Aim.Y,radius*Math.Clamp(e.Windup/e.Warning,0,1),ink);
                ink.SetStyle(G.Paint.Style.Fill!);
            }
            }
            if(e.Swing>0 && !e.Special && !e.Caster && !e.Executioner && !e.Jailer)
            {
                float r=e.Swing/.28f;
                if(e.LastRush)RayLine(e.DashStart,e.DashEnd,36*r,"#afc4faff");
                else if(e.LastCross)
                {
                    Bar(e.Aim.X-14*r,Enemy.Top,28*r,Enemy.Bottom-Enemy.Top,"#c9ff9355");
                    Bar(0,e.Aim.Y-14*r,360,28*r,"#c9ff9355");
                    Bar(e.Aim.X-3*r,Enemy.Top,6*r,Enemy.Bottom-Enemy.Top,bone);
                    Bar(0,e.Aim.Y-3*r,360,6*r,bone);
                }
                else
                {
                    ink.Color=G.Color.Argb((int)(245*r),255,185,100);
                    ink.SetStyle(G.Paint.Style.Stroke!);
                    ink.StrokeWidth=6*r;
                    c.DrawCircle(e.Aim.X,e.Aim.Y,e.Radius*(1-.6f*r),ink);
                    ink.SetStyle(G.Paint.Style.Fill!);
                }
            }
            Reaper(e);
            if(e.CastingBeam && e.Windup>0)
            {
                float charge=1-e.Windup/Enemy.ChargeTime;
                int sign=e.Aim.X>=x?1:-1;
                var tip=e.Windup>e.Warning*.64f?new Vector2(x+sign*28,y-17):new Vector2(x+sign*12,y-39);
                ink.Color=Tint(e.Necro?"#bb4cec88":"#b69153fa");
                c.DrawCircle(tip.X,tip.Y,4+charge*8,ink);
                ink.Color=Tint("#fff4dd");
                c.DrawCircle(tip.X,tip.Y,1+charge*4,ink);
            }
            if(e.Elite && !g.Campaign){
                Bar(x-30,y-66,60,4,dark);
                Bar(x-29,y-65,58*e.Health/(e.Boss?720f:300f),2,blood);
            }
        }
        float a=g.Hero.X,b=g.Hero.Y;
        if(ashes>0 && fallen!=null) Reaper(fallen,1-ashes/ashDuration);
        DrawPlayer();
        if(g.BeamFlash>0)
        {
            float k=g.BeamFlash/.22f;
            RayLine(g.ShotStart,g.ShotEnd,44*k,g.GreenBeam?"#aa17a260":"#aa7437cf");
            RayLine(g.ShotStart,g.ShotEnd,32*k,g.GreenBeam?"#82ffaf":"#ce97ff");
            RayLine(g.ShotStart,g.ShotEnd,12*k,"#ffffed");
        }
        if(g.Feedback>0)
        {
            float px=Math.Clamp(a,62,298), py=Math.Max(65-edge,b-48-30*(.72f-g.Feedback));
            string label=$"{T(g.Source)}  −{g.LastLoss}";
            Text(label,py+1,15,dark,px+1);
            Text(label,py,15,"#ffb68a",px);
        }
        if(g.Enemies.Any(e=>e.Cross && e.Windup>0))
        {
            ink.Color=Tint("#15101a");
            c.DrawCircle(a,b,5,ink);
            ink.Color=Tint(g.Enemies.Any(e=>e.Cross && e.Windup>0 && e.InCross(g.Hero))?"#ff6548":jade);
            c.DrawCircle(a,b,3,ink);
        }
        if(g.Slash>0 && transition<=0 && g.Hunter)
        {
            float t=1-g.Slash/.26f;
            var dir=g.Strike/Math.Max(.1f,g.Strike.Length());
            var tip=g.ShotOrigin+g.Strike;
            RayLine(g.ShotOrigin+g.Strike*t,tip,1.8f,g.Active?jade:"#e9bd7b");
            RayLine(tip-dir*8,tip,3,bone);
        }
        if(g.Slash>0 && transition<=0 && !g.Hunter)
        {
            float angle=MathF.Atan2(g.Strike.Y,g.Strike.X)*57.296f;
            float r=g.Reach*(1-g.Slash);
            if(g.Active)RayLine(g.Hero,g.ShotOrigin+g.Strike,2,jade);
            ink.Color=Tint(g.Active?jade:bone);
            ink.SetStyle(G.Paint.Style.Stroke!);
            ink.StrokeWidth=g.Active?7:4;
            box.Set(a-r,b-r,a+r,b+r);
            c.DrawArc(box,angle-58,116,false,ink);
            ink.SetStyle(G.Paint.Style.Fill!);
        }
        if(g.Active)Text(english?FormattableString.Invariant($"{g.Remaining:0.0}s"):$"{g.Remaining:0.0} sn",56-edge,11,jade,23);
        if(g.TrialShard is Vector2 reward)
        {
            Seal(reward.X,reward.Y,1.25f);
            Text(g.Has(Gift.Forge)?"+6 HASAR":"+3 HASAR",reward.Y-17,10,gold,reward.X);
        }
        if(g.Shard is Vector2 crystal)
        {
            Seal(crystal.X,crystal.Y,1.6f);
            Text(g.Has(Gift.Forge)?"+6":"+3",crystal.Y-21,13,gold,crystal.X);
        }
        if(g.GuardFlash>0)Text(g.GuardText,130-edge,14,jade);
        else if(g.ShardFlash>0)Text(T("Mühür   ·   Hasar +")+(g.Has(Gift.Forge)?6:3),119-edge,14,gold);
        if(g.Potion is Vector2 p)
        {
            Sprite("flask_red",p.X,p.Y+3*MathF.Sin(g.Time*6),29);
            Text("▼",p.Y-25,15,bone,p.X);
        }
        if(g.Hurt>0) Bar(0,-edge,360,640+edge*2,"#33ff4433");
        Vector2 pad=touching?origin:new Vector2(54,580+edge);
        ink.Color=Tint("#60ede2c7");
        ink.SetStyle(G.Paint.Style.Stroke!);
        ink.StrokeWidth=1.5f;
        c.DrawCircle(pad.X,pad.Y,32,ink);
        ink.SetStyle(G.Paint.Style.Fill!);
        var v=pad+g.Direction*22;
        c.DrawCircle(v.X,v.Y,13,ink);
        if(g.Campaign && g.Phase==Phase.Fight)GateHeading();
        Hud();
    }
    public override bool OnTouchEvent(MotionEvent? e)
    {
        if(e==null) return false;
        if(death>0 || victoryWait) return true;
        Vector2 pos=new((e.GetX()-left)/scale,(e.GetY()-top)/scale);
        if(comic>=0)
        {
            if(e.Action==MotionEventActions.Down)TurnPage(pos.Y,pos.X);
            return true;
        }
        if(game.Phase==Phase.Choice)
        {
            if(transition>0)return true;
            // Hareketten kalan parmak ve sürüklemeler kart seçemez.
            if(e.Action==MotionEventActions.Down){press=pos;offerDown=OfferAt(pos);}
            else if(e.Action==MotionEventActions.Up)
            {
                int hit=OfferAt(pos);
                if(hit==offerDown && Vector2.Distance(press,pos)<12)
                {
                    if(hit==3 && game.Confirm()){SaveResult();powerPage=PowerPages-1;clock.Restart();}
                    else if(game.Mark(hit))audio.Play("chime");
                    Invalidate();
                }
                offerDown=-1;
            }
            else if(e.Action!=MotionEventActions.Move || Vector2.Distance(press,pos)>12)offerDown=-1;
            return true;
        }
        if(e.Action==MotionEventActions.Down)
        {
            if(game.Phase==Phase.Menu)
            {
                if(page is 4 or 5){LoadoutTap(pos);return true;}
                if(page!=0){PageTap(pos);return true;}
                if(guide){if(pos.Y>530){guide=false;Invalidate();}return true;}
                if(Math.Abs(pos.Y-StartY)<32 && Math.Abs(pos.X-180)<143){practice=false;page=4;Invalidate();}
                else if(Math.Abs(pos.Y-StartY-62)<25 && Math.Abs(pos.X-180)<145){practice=pos.X<180;page=practice?4:6;Invalidate();}
                else if(Math.Abs(pos.Y-StartY-121)<26)
                {
                    if(pos.X<121)guide=true;else page=pos.X<239?1:2;Invalidate();
                }
                return true;
            }
            if(game.Phase!=Phase.Fight)
            {
                if(game.Campaign && game.Phase==Phase.Victory && !finished)
                {

                    return true;
                }
                if(PagePowers(pos))return true;
                if(Math.Abs(pos.Y-534)<30)NewRun();
                else if(Math.Abs(pos.Y-594)<27){game=new();audio.Stop();Invalidate();}
                return true;
            }
            if(sheet)
            {
                if(PagePowers(pos))return true;
                if(pos.Y>514 || pos.Y<66-edge)
                {
                    sheet=false;paused=fromPause;clock.Restart();Invalidate();
                }
                return true;
            }
            if((!paused && pos.X>=278 && pos.X<321 && pos.Y<55-edge) || (paused && Math.Abs(pos.Y-250)<24))
            {
                fromPause=paused;
                sheet=paused=true;
                audio.Stop();
                touching=false; game.Direction=Vector2.Zero; Invalidate();
                return true;
            }
            if(paused)
            {
                if(Math.Abs(pos.Y-380)<25){ToggleSound();return true;}
                if(Math.Abs(pos.Y-438)<25){game=new();paused=false;Invalidate();return true;}
                if(Math.Abs(pos.Y-317)>32 && !(pos.X>300 && pos.Y<64-edge))return true;
                paused=false;
                clock.Restart();
                Invalidate();
                return true;
            }
            if(pos.X>300 && pos.Y<64-edge)
            {
                paused=true;
                audio.Stop();
                touching=false;
                game.Direction=Vector2.Zero;
                Invalidate();
                return true;
            }
            if(game.ExitOpen && Math.Abs(pos.X-180)<56 && Math.Abs(pos.Y-108)<42)
            {
                if(game.NextRoom() && game.Active){transition=1.15f;beat=0;links=4;}
                journal.Track(game);
                clock.Restart();
                Invalidate();
                touching=false;
                ashes=0;
                return true;
            }
            origin=pos;
            touching=true;
        }
        if(e.Action==MotionEventActions.Move && touching)
        {
            var v=pos-origin;
            game.Direction=v/Math.Max(25,v.Length());
        }
        if(e.Action is MotionEventActions.Up or MotionEventActions.Cancel)
        {
            touching=false;
            game.Direction=Vector2.Zero;
        }
        return true;
    }
}
