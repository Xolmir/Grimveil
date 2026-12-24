// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
namespace Grimveil;
public enum Gift
{
    Blade,Haste,Heart,Armor,Hourglass,Ember,Boots,Reach,Fury,
    Echo,Harvest,Ward,Execution,Blood,Tide,Rush,Coil,Last,Forge,Focus,
    Advance,Reprieve,SpiritBlade,Feast,Thorn,Cataclysm,Ice,Forgiveness,Flame,Tempest
}
public record struct Talent(string Title,string Description,int Tier,int Icon);
public partial class Battle
{
    public static readonly Talent[] Library=[
        new("Bilenmiş Çelik","Temel hasar +4",0,0),
        new("Atik Bilek","Saldırı aralığı −%20",2,1),
        new("İkinci Kalp","Azami can +25 ve iyileşme",1,2),
        new("Demir Post","Gelen hasar −%25",2,3),
        new("Kum Saati","Ruh süresi +3 sn",2,4),
        new("Kor","Ruh dolum hızı +%35",1,5),
        new("Yel Çizmesi","Hız +20",0,6),
        new("Uzun Erişim","Menzil +25",1,7),
        new("Öfke","Yarı canın altında hasar +%40",2,8),
        new("Yankı","Her üçüncü vuruş iki kat vurur",3,1),
        new("Hasat","İlk kez öldürülen hedef +3 can",2,2),
        new("Siper","Her katın ilk darbesini engelle",3,3),
        new("İnfaz","Son %25 canda hedefe +%50",2,0),
        new("Kan Andı","Sıfır canda vuruş gücü +%80",3,8),
        new("Geri Akış","Bedene dönünce +12 can",1,2),
        new("Rüzgâr","Öldürünce 4 sn boyunca +40 hız",0,6),
        new("Uzayan Bağ","Ruhta her av +1 sn, en çok 5 sn",2,4),
        new("Son Nefes","Bir ölümcül darbeyi 1 canla atlat",4,2),
        new("Mühür Ustası","Her mühür parçası +3 ek hasar",1,5),
        new("İlk Kesik","Tam canlı hedefe +%60 hasar",1,0),
        new("Öncü","Her kata +12 ruh puanıyla gir",0,7),
        new("Şifacı","Kırmızı şişeler +15 ek can verir",0,2),
        new("Hayalet Çelik","Ruh hâlinde +%30 hasar",3,0),
        new("Ziyafet","Ara boss yenince +25 can",1,2),
        new("Kin","Hasar alınca 3 sn +%30 güç",1,8),
        new("Kıyamet","Her onuncu vuruş dört kat vurur",4,5),
        new("Kırağı","Normal hedef 0,2 sn köklenir",2,4),
        new("Arınma","Lav bağışıklığı kazan",3,3),
        new("Köz Kılıcı","Her darbeye +2 temel hasar",0,5),
        new("Fırtına","Ruh hâlinde saldırı aralığı −%30",4,1)
    ];
    public bool Has(Gift key)=>Gifts.Contains(key);
    public int Strikes,Extension;
    public bool Saved,Protected;
    public float Swift,Anger,GuardFlash;
    public int Picked=-1;
    public string GuardText="";
    void DealOffers()
    {
        var pool=Enum.GetValues<Gift>().Where(k=>!Has(k)).ToList();
        if(pool.Count<3)pool=pool.Union(new[]{Gift.Blade,Gift.Heart,Gift.Boots}).ToList();
        int[] weight=[36,24,14,7,3];
        for(int slot=0;slot<3;slot++)
        {
            var eligible=pool.Where(g=>slot!=2 || Level%4!=0 || Library[(int)g].Tier>=2).ToList();
            if(eligible.Count==0)eligible=pool;
            int n=random.Next(eligible.Sum(g=>weight[Library[(int)g].Tier]));
            foreach(var g in eligible)
            {
                n-=weight[Library[(int)g].Tier];
                if(n>=0)continue;
                Offers[slot]=g;
                pool.Remove(g);
                break;
            }
        }
        Picked=-1;
    }
    public bool Mark(int i)
    {
        if(Phase!=Phase.Choice || i<0 || i>2)return false;
        Picked=i;
        return true;
    }
    public bool Confirm()=>Picked>=0 && Choose(Picked);
    public int DamageFor(Enemy e)
    {
        float power=Against(e);
        if(Has(Gift.Focus) && !e.Wounded)power*=1.6f;
        if(Has(Gift.Execution) && e.Health<=e.MaxLife*.25f)power*=1.5f;
        if(Has(Gift.Echo) && Strikes%3==0)power*=2;
        if(Has(Gift.Cataclysm) && Strikes%10==0)power*=4;
        return (int)MathF.Round(power);
    }
    void RewardKill(Enemy e)
    {
        if(Has(Gift.Rush))Swift=4;
        if(!e.Raised && Has(Gift.Harvest))Heal(3);
        if(e.Elite && Has(Gift.Feast) && Room<FloorCount)Heal(25);
        if(Active && Has(Gift.Coil) && Extension<5){Extension++;Remaining++;}
    }
}
