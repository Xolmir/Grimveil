// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
using System.Numerics;
namespace Grimveil;

public partial class ArenaView
{
    const int SettingsPage=1,TeamPage=2,ErasePage=3,ReplayPage=7,IdeasPage=8,LicensePage=9;
    static readonly (string Game,string Line,string Detail)[] inspirations=[
        ("The Binding of Isaac: Repentance","Tainted Samson’ın sıfır canda süren öfkesi,","The Forgotten’ın bedenine bağlı ruhu."),
        ("Undertale","Undyne the Undying’ın yenilginin eşiğinde","kararlılıkla dönüşüp yeniden ayağa kalkması."),
        ("Deltarune","Kris’in ruhundan ayrılması, ruhun bağımsız","hareketi ve karanlığı aydınlatması."),
        ("Vampire Survivors","Otomatik saldırılar, deneyim kazanımı","ve seviye atlarken güç seçimi."),
        ("Risk of Rain 2","Karakter seçimi ve her turun kurallarını","değiştiren yadigârlar."),
        ("Archero","Oda oda ilerleyiş, farklı düşman rolleri","ve saldırı öncesi alan uyarıları."),
        ("Shattered Pixel Dungeon","Piksel sanat dili, taş duvarların, hendeklerin","ve dar geçitlerin yerleşimi.")];

    void Section(string name,float y)
    {
        ink.TextAlign=G.Paint.Align.Left;
        Text(name,y,11,gold,36);
        ink.TextAlign=G.Paint.Align.Center;
        Bar(36,y+9,288,1,"#715f46");
    }
    void Setting(string label,string state,float y,bool enabled=true)
    {
        ink.TextAlign=G.Paint.Align.Left;
        Text(label,y+5,15,enabled?bone:"#aca9aa",37);
        ink.TextAlign=G.Paint.Align.Right;
        Text(state,y+5,13,enabled?jade:"#aca9aa",323);
        ink.TextAlign=G.Paint.Align.Center;
    }
    void MenuPage()
    {
        Bar(0,-edge,360,640+2*edge,"#df070c16");
        float titleY=page==IdeasPage?40:76;
        Heading(page switch{
            SettingsPage=>"Ayarlar",TeamPage=>"Emeği Geçenler",
            IdeasPage=>"İlham Kaynakları",LicensePage=>"Lisanslar",
            ReplayPage=>"Girişi Sıfırla",_=>"Kayıtları Sil"},titleY,25);
        bool confirm=page is ErasePage or ReplayPage;
        if(page==SettingsPage)
        {
            Section("SES VE DİL",108);
            Setting("Dil",english?"English   ›":"Türkçe   ›",141);
            Setting("Ses efektleri",audio.Muted?"Kapalı   ○":"Açık   ●",187);
            Section("HİKÂYE",227);
            Setting("Kayıp Vadi","Girişi izle   ›",268);
            bool open=journal.Done(4);
            Setting("Son Çan",open?"Finali izle   ›":"20. katı bitir",318,open);
            Setting("Girişi sonraki açılışta göster","›",368);
            Setting(ScoresClient.Offline?(english?"Offline":"Çevrimdışı"):ScoresClient.Name,
                ScoresClient.Offline?(english?"Sign in   ›":"Giriş yap   ›"):(english?"Sign out   ›":"Çıkış yap   ›"),417);
            Text(ScoresClient.Status(english),448,11,jade);
            Text("Tüm kayıtları sil",478,15,"#ff997e");
            Text("Anıtlar, rekorlar ve tercihler",501,12,"#bfb7b0");
        }
        else if(page==TeamPage)
        {
            Seal(180,117,1.8f);
            Text("OYUN TASARIMI VE YÖNETİMİ",168,11,gold);
            Heading("İsmail Efe Telli",204,25);
            Text("(Xolmir)",229,15,jade);
            Text("YAZILIM VE GELİŞTİRME DESTEĞİ",279,11,gold);
            Text("OpenAI Codex",305,16);
            Text("GÖRSEL ÜRETİM DESTEĞİ",353,11,gold);
            Text("OpenAI ImageGen",379,16);
            Text("C#   ·   .NET MAUI   ·   Android ve Windows",424,13,jade);
            Bar(36,455,288,1,"#715f46");
            Text("İlham Kaynakları   ›",496,14,bone,107);
            Text("Lisanslar   ›",496,14,bone,266);
        }
        else if(page==IdeasPage)
        {
            for(int i=0;i<inspirations.Length;i++)
            {
                var item=inspirations[i];
                float y=77+64*i;
                Text(item.Game,y,14,gold);
                Text(item.Line,y+18,12,bone);
                Text(item.Detail,y+33,12,bone);
            }
            Text("Grimveil, bu eserlerden ilham alan bağımsız bir",535,11,jade);
            Text("öğrenci projesidir. Haklar eser sahiplerine aittir.",551,11,jade);
        }
        else if(page==LicensePage)
        {
            Section("GÖRSELLER",144);
            Text("Karakterler, çevre, çizgi roman ve şişe",190,14);
            Text("Grimveil için ImageGen ile üretildi.",213,14);
            Section("GEÇMİŞ SÜRÜMLER",268);
            Text("1.16 ve öncesindeki can şişesi",310,14);
            Text("0x72   ·   DungeonTileset II v1.11   ·   CC0",335,13,jade);
            Text("0x72.itch.io/dungeontileset-ii",358,12);
            Section("SES",417);
            Text("Oyun efektleri sentezlendi.",460,14);
        }
        else
        {
            bool erase=page==ErasePage;
            Seal(180,166,2.8f);
            Text(erase?"Anıtlar, rekorlar ve tercihler silinecek.":"Giriş sonraki açılışta gösterilecek.",239,15);
            Text(erase?"Kazanılan yadigârlar tekrar kilitlenecek.":"Anıtlar ve rekorlar korunacak.",265,14);
            if(erase)
            {
                Text("Girişten sonra Muhafız ile yeni tur başlar.",310,13,jade);
                Text("Bu işlem geri alınamaz.",366,14,"#ff997e");
            }
            ActionLabel(erase?"Sil ve Başla":"Onayla",433);
        }
        ActionLabel(confirm?"İptal":"Geri",591);
    }
    void PageTap(Vector2 p)
    {
        bool Near(float y,float width=150)=>Math.Abs(p.Y-y)<24 && Math.Abs(p.X-180)<width;
        if(Near(591,120))
            page=page switch{ErasePage or ReplayPage=>SettingsPage,IdeasPage or LicensePage=>TeamPage,_=>0};
        else if(page==TeamPage && Near(491))page=p.X<184?IdeasPage:LicensePage;
        else if(page==SettingsPage)
        {
            if(Math.Abs(p.Y-141)<22)SwitchLanguage();
            else if(Math.Abs(p.Y-187)<22)ToggleSound();
            else if(Near(268)){comic=0;reveal=0;}
            else if(Near(318) && journal.Done(4)){comic=3;reveal=0;}
            else if(Near(368))page=ReplayPage;
            else if(Near(417)){audio.Stop();ScoresClient.SignOut();}
            else if(Near(475))page=ErasePage;
        }
        else if((page is ErasePage or ReplayPage) && Near(433,116))
        {
            Preferences.Default.Remove(introKey);
            if(page==ErasePage)
            {
                Preferences.Default.Remove("muted");
                Preferences.Default.Remove(languageKey);
                english=false;
                Preferences.Default.Remove(journalKey);
                journal=ReadJournal();
                noticeTime=0;
                audio.Muted=false;
                page=0;
                comic=0;
                startAfterStory=true;
                reveal=0;
            }
            else page=SettingsPage;
        }
        Invalidate();
    }
}
