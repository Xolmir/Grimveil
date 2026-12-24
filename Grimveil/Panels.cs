using System.Numerics;
using G = Android.Graphics;
namespace Grimveil;
public partial class ArenaView
{
    int page;
    bool sheet,fromPause;
    const string gold="#dcb17f";
    void Panel(string title,string subtitle)
    {
        Bar(0,-edge,360,640+edge*2,"#81050a11");
        Bar(17,39,326,456,"#bb090f19");
        Bar(40,39,280,1,"#997e6244");
        Heading(title,81,25);
        Text(subtitle,109,12,jade);
        Bar(37,124,286,1,"#846853");
    }
    void Pair(string key,string value,float y)
    {
        ink.TextAlign=G.Paint.Align.Left;
        Text(key,y,13,"#d6d0c9",38);
        ink.TextAlign=G.Paint.Align.Right;
        Text(value,y,14,bone,322);
        ink.TextAlign=G.Paint.Align.Center;
    }
    int powerPage;
    int PowerPages=>Math.Max(1,(game.Gifts.Count+4)/5);
    bool PagePowers(Vector2 p)
    {
        if(PowerPages==1 || p.Y<372 || p.Y>495)return false;
        powerPage=(powerPage+(p.X<180?PowerPages-1:1))%PowerPages;
        Invalidate();
        return true;
    }
    void Powers(bool detail)
    {
        Bar(37,372,286,1,"#846853");
        Text(relicNames[(int)game.Relic]+(game.Shards>0?"   ·   +"+game.Shards*(game.Has(Gift.Forge)?6:3):""),390,12,gold);
        if(PowerPages>1)
        {
            Text("‹",392,18,bone,43);
            Text($"{powerPage+1}/{PowerPages}   ›",390,12,bone,301);
        }
        if(detail && game.Relic!=Relic.None)
            Text(boons[(int)game.Relic]+"  /  "+costs[(int)game.Relic],408,10,bone);
        if(game.Gifts.Count==0)Text("Henüz bir güç seçilmedi",437,13);
        for(int i=powerPage*5;i<Math.Min(game.Gifts.Count,powerPage*5+5);i++)
        {
            int n=(int)game.Gifts[i];
            float y=426+15*(i%5);
            Rune(game.Gifts[i],40,y-9,game.Gifts.Count>3?1.55f:2.2f);
            ink.TextAlign=G.Paint.Align.Left;
            Text(giftNames[n],y,11,Rarity(game.Gifts[i]),62);
            Text(giftEffects[n],y,9.5f,bone,157);
            ink.TextAlign=G.Paint.Align.Center;
        }
    }
    void Character()
    {
        var g=game;
        Panel(g.Active?"Son Direniş":RoleName(g.Role),$"Seviye {g.Level}   ·   {g.XP} / 100 deneyim");
        Pair("Can",$"{g.Health} / {g.MaxHealth}",151);
        Pair("Hasar   /   Menzil",$"{g.Damage}   /   {g.Reach}",182);
        Pair("Saldırı aralığı",$"{g.Delay:0.00} sn",213);
        Pair("Hareket hızı",$"{g.Speed} birim/sn",244);
        Pair("Hasar azaltma",$"%{100*g.Reduction:0.#}",275);
        Pair("Ruh süresi",$"{g.Duration} sn",306);
        Pair(g.Active?"Kalan süre":"Ruh birikimi",g.Active?$"{g.Remaining:0.0} sn":$"%{g.Resolve:0}",337);
        Powers(true);
        ActionLabel(fromPause?"Geri":"Savaşa Dön",550);
    }
    void Report()
    {
        var g=game;
        bool win=g.Phase==Phase.Victory;
        Panel(win?(g.Campaign?"Vadi özgür":"Zirveye ulaştın"):"Yolculuk sona erdi",
            $"Kat {g.Room} / {g.FloorCount}   ·   Seviye {g.Level}   ·   {(int)g.Time/60:00}:{(int)g.Time%60:00}");
        Pair("Düşman  /  Boss",$"{g.Defeated-g.Bosses}  /  {g.Bosses}",150);
        Pair("Verilen hasar",g.DamageDone.ToString(),179);
        Pair("Alınan hasar",g.DamageTaken.ToString(),208);
        Pair("İyileşme",$"+{g.Healing}",237);
        Pair("Ruh ayrılması",g.Souls.ToString(),266);
        Pair("Sıfır canda geçen süre",$"{g.ZeroTime:0.0} sn",295);
        Pair("Ölümden dönüş",g.Rescues.ToString(),324);
        Pair(win?"Kalan can":"Ölüm sebebi",win?$"{g.Health} / {g.MaxHealth}":g.Cause,353);
        Powers(false);
        ActionLabel("Yeniden Dene",534);
        Text("Ana Menü",599,16);
    }
    public override void OnWindowFocusChanged(bool hasWindowFocus)
    {
        base.OnWindowFocusChanged(hasWindowFocus);
        if(!hasWindowFocus && game.Phase==Phase.Fight)
        {
            paused=true;
            if(sheet)fromPause=true;
            touching=false;
            game.Direction=Vector2.Zero;
            audio.Stop();
            Invalidate();
        }
        clock.Restart();
    }
}
