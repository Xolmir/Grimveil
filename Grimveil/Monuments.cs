// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
namespace Grimveil;

public sealed class Monuments
{
    public record Goal(string Title,string Task,int Target,Relic Reward);
    public static readonly Goal[] Goals=[
        new("Kül Avı","50 düşman yen",50,Relic.Fang),
        new("Son Nefes","Sıfır candan iyileş",1,Relic.Judas),
        new("Lekesiz","Bir boss katını hasarsız kazan",1,Relic.None),
        new("Sessiz Mezar","Diriltme sırasında 5 diriltici yen",5,Relic.None),
        new("Çan Kıran","Son Çan’ın 20. katını bitir",1,Relic.Crown)];
    public readonly int[] Counts=new int[Goals.Length];
    public readonly Queue<int> Notices=new();
    public int Floor, BestSeconds;
    public bool Done(int i)=>Counts[i]>=Goals[i].Target;
    public int Lock(Relic relic)=>relic==Relic.None?-1:Array.FindIndex(Goals,g=>g.Reward==relic);
    public bool Open(Relic relic)=>Lock(relic) is int i && (i<0 || Done(i));
    public Action<string>? Save;
    public string Record()=>string.Join(",",Counts.Append(Floor).Append(BestSeconds));
    public Monuments(string data="")
    {
        string[] fields=data.Split(',');
        if(fields.Length!=Counts.Length+2)return;
        int Read(int n)=>int.TryParse(fields[n],out int value)?Math.Max(0,value):0;
        for(int i=0;i<Counts.Length;i++)Counts[i]=Math.Min(Goals[i].Target,Read(i));
        Floor=Math.Min(20,Read(Counts.Length));
        BestSeconds=Read(Counts.Length+1);
    }
    void Earn(int i)
    {
        if(Done(i))return;
        if(++Counts[i]==Goals[i].Target)Notices.Enqueue(i);
        Save?.Invoke(Record());
    }
    public void Kill(Battle game,Enemy e)
    {
        if(!e.Raised)Earn(0);
        if(e.Elite && game.DamageTaken==game.EntryDamage)Earn(2);
        if(e.Necro && e.Reviving && e.Windup>0)Earn(3);
    }
    public void Rescue()=>Earn(1);
    public void Track(Battle g)
    {
        if(!g.Campaign)return;
        if(g.Room>Floor){Floor=g.Room;Save?.Invoke(Record());}
        if(g.Room!=20 || g.Phase!=Phase.Victory)return;
        int seconds=Math.Max(1,(int)Math.Ceiling(g.Time));
        if(BestSeconds==0 || seconds<BestSeconds)BestSeconds=seconds;
        Earn(4);
        Save?.Invoke(Record());
    }
}
