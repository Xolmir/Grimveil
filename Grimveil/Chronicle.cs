// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
namespace Grimveil;
public partial class ArenaView
{
    const string journalKey="monuments.v1", introKey="introSeen";
    static Monuments ReadJournal()=>new(Preferences.Default.Get(journalKey,""))
        {Save=data=>Preferences.Default.Set(journalKey,data)};
    Monuments journal=ReadJournal();
    bool startAfterStory;
    int comic=Preferences.Default.Get(introKey,false)?-1:0;
    float reveal,noticeTime;
    int notice;
    static readonly string[] lines=[
        "Eskiden çan, karda yolunu kaybedenlere",
        "evlerinin yolunu gösterirdi.",
        "Kızıl Hükümdar çanı tersine büyüledi.",
        "O gece uykudaki herkesin ruhu zirveye çekildi.",
        "Seninki geri döndü. Zincirin hâlâ sıcak.",
        "Yirmi kat tırman. Dört mührü kır. Çanı sustur.",
        "Hükümdar diz çöktüğünde ruhu sana saldırdı.",
        "Çana bağlı son ruh onunkuydu.",
        "Kendi zincirini çana bir kez vurdun.",
        "Çatlak, vadideki her eve uzandı.",
        "Gün ağarırken ilk pencere açıldı.",
        "Sonra bir başkası. Bu kez kimse çanı beklemedi."];
    void Comic(float dt)
    {
        reveal=Math.Min(1,reveal+dt*3);
        Bar(0,-edge,360,640+edge*2,"#090c14");
        var atlas=art["chronicle"];
        int start=comic/3*3;
        float height=Math.Min(206,179+edge*.4f);
        float first=314-height*1.5f;
        Text(start==0?"I    /    KAYIP VADİ":"II    /    SON ÇAN",first-14,12,gold);
        for(int i=start;i<=comic;i++)
        {
            float y=first+(i-start)*height;
            int x=i%2*atlas.Width/2,sy=i/2*atlas.Height/3;
            int crop=(int)((atlas.Height/3f-(height-49)*atlas.Width/648)/2);
            cell.Set(x+4,sy+crop,x+atlas.Width/2-4,sy+atlas.Height/3-crop);
            Bar(17,y-1,326,height-47,i==comic?gold:"#66584d");
            box.Set(18,y,342,y+height-49);
            pixels.SetColorFilter(null);
            pixels.FilterBitmap=true;
            c.DrawBitmap(atlas,cell,box,pixels);
            pixels.FilterBitmap=false;
            Text(lines[i*2],y+height-31,13,bone);
            Text(lines[i*2+1],y+height-15,13,bone);
            ink.Color=G.Color.Argb(i==comic?(int)(255*(1-reveal)):77,9,12,20);
            c.DrawRect(15,y-1,345,y+height-3,ink);
        }
        float foot=first+height*3+23;
        Text(english?"TR":"EN",foot,14,bone,177);
        Text("Geç",foot,13,gold,47);
        Text(comic%3<2?"Devam   ›":game.Phase==Phase.Victory?"Sonuçlar   ›":startAfterStory?"Yola çık   ›":"Menü   ›",foot,14,jade,284);
        if(reveal<1)PostInvalidateOnAnimation();
    }
    void TurnPage(float y,float x)
    {
        if(reveal<.45f)return;
        if(Math.Abs(x-177)<39 && Math.Abs(y-(337+Math.Min(206,179+edge*.4f)*1.5f))<22)
        { SwitchLanguage();return; }
        if(comic%3<2 && !(x<95 && y>314+Math.Min(206,179+edge*.4f)*1.5f-4))comic++;
        else
        {
            if(comic<3)Preferences.Default.Set(introKey,true);
            comic=-1;
            if(game.Phase==Phase.Victory)finished=true;
            else if(startAfterStory)
            {
                startAfterStory=false;
                practice=false;
                selectedRole=Role.Knight;
                selectedRelic=Relic.None;
                NewRun();
            }
            else page=0;
        }
        reveal=0;
        Invalidate();
    }
    void Announce(float dt)
    {
        if(noticeTime<=0 && !journal.Notices.TryDequeue(out notice))return;
        if(noticeTime<=0)noticeTime=3;
        var goal=Monuments.Goals[notice];
        float y=game.Phase==Phase.Fight?47-edge:-edge+2;
        Bar(54,y,252,38,"#f00a111c");
        Bar(54,y,2,38,gold);
        Text(T("Anıt açıldı   ·   ")+T(goal.Title),y+15,13,gold);
        Text(goal.Reward==Relic.None?goal.Task:T("Yeni yadigâr   ·   ")+T(relicNames[(int)goal.Reward]),y+30,11,jade);
        noticeTime-=dt;
        PostInvalidateOnAnimation();
    }
    void Memorial()
    {
        Bar(0,-edge,360,640+2*edge,"#eb090e18");
        Heading("Anıtlar",53,27);
        int best=journal.BestSeconds;
        Text((english?$"Top floor   {journal.Floor}/20     ·     Best time   ":$"En yüksek kat   {journal.Floor}/20     ·     En iyi süre   ")+(best==0?"—":$"{best/60:00}:{best%60:00}"),80,13,jade);
        for(int i=0;i<Monuments.Goals.Length;i++)
        {
            var g=Monuments.Goals[i];
            bool lit=journal.Done(i);
            float y=104+89*i;
            Bar(20,y,320,80,lit?"#19282c":"#141824");
            Bar(20,y+79,320f*journal.Counts[i]/g.Target,1,gold);
            if(lit)Seal(48,y+39,1.3f);
            else Text("◇",y+46,23,"#887f7a",48);
            ink.TextAlign=G.Paint.Align.Left;
            Text(g.Title,y+23,16,lit?gold:bone,76);
            Text(g.Task,y+44,12,bone,76);
            Text(g.Reward==Relic.None?"Onur anıtı":T("Yadigâr   ·   ")+T(relicNames[(int)g.Reward]),y+64,11,jade,76);
            ink.TextAlign=G.Paint.Align.Center;
            Text(lit?"Açıldı":$"{journal.Counts[i]}/{g.Target}",y+23,12,gold,305);
        }
        ActionLabel("Geri",591);
    }
}
