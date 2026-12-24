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
    void MenuPage()
    {
        if(page==2)
        {
            Panel("Emeği geçenler","Tasarım ve proje   ·   Xolmir   /   1.17");
            string[] sources=["The Binding of Isaac","Undertale","Deltarune","Vampire Survivors","Risk of Rain 2","Archero","Pixel Dungeon"];
            string[] ideas=["Sıfır canda direniş ve ruh bağı","Yenilgi anında dönüşüm","Ruhun karanlığı aydınlatması","Otomatik saldırı ve seviye seçimi","Yolcu seçimi ve yadigârlar","Kat akışı ve saldırı uyarıları","Duvar, hendek ve geçit düzeni"];
            for(int i=0;i<sources.Length;i++)
            {
                Text(sources[i],145+41*i,13,gold);
                Text(ideas[i],162+41*i,12,bone);
            }
            Text("OpenAI Codex   ·   Kod ve test desteği",436,12,jade);
            Text("OpenAI ImageGen   ·   Çizimler ve şişe",453,12,jade);
            Text("Sesler sentezlendi. Eski şişe (≤1.16) · 0x72 CC0",477,10);
        }
        else if(page==1)
        {
            Panel("Ayarlar","GRIMVEIL   /   1.17");
            ActionLabel(audio.Muted?"Ses kapalı":"Ses açık",168);
            ActionLabel("Girişi İzle",234);
            if(journal.Done(4))ActionLabel("Finali İzle",300);
            else Text("Final için Son Çan’ı bitir",305,14,gold);
            Text("Girişi yeniden açılışa koy",388,15);
            Text("Tüm kayıtları sil",453,15,"#ff9986");
        }
        else
        {
            Panel(page==3?"Kayıtları sil":"Girişi sıfırla","Onay gerekli");
            Text(page==3?"Anıtlar, rekorlar ve tercihler silinir.":"Giriş sonraki açılışta gösterilir.",228,14);
            Text(page==3?"Kazanılan yadigârlar tekrar kilitlenir.":"Anıtlar ve rekorlar korunur.",252,14);
            ActionLabel("Onayla",350);
        }
        ActionLabel(page is 3 or 7?"İptal":"Geri",554);
    }
    void PageTap(Vector2 p)
    {
        bool Near(float y)=>Math.Abs(p.Y-y)<26 && Math.Abs(p.X-180)<116;
        if(page==6){if(Near(591))page=0;}
        else if(Near(554))page=page is 3 or 7?1:0;
        else if(page==1)
        {
            if(Near(168))ToggleSound();
            else if(Near(234)){comic=0;reveal=0;}
            else if(Near(300) && journal.Done(4)){comic=3;reveal=0;}
            else if(Near(388))page=7;
            else if(Near(453))page=3;
        }
        else if((page is 3 or 7) && Near(350))
        {
            Preferences.Default.Remove(introKey);
            if(page==3)
            {
                Preferences.Default.Remove("muted");
                Preferences.Default.Remove(journalKey);
                journal=ReadJournal();
                selectedRelic=Relic.None;
                noticeTime=0;
                audio.Muted=false;
            }
            page=1;
        }
        Invalidate();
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
