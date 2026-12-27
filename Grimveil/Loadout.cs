// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
using System.Numerics;
namespace Grimveil;

public partial class ArenaView
{
    Role selectedRole;
    Relic selectedRelic;
    static readonly string[] relicNames=["Yadigârsız","Judas’ın Bedeli","Kırık Kum Saati","Vampirin Dişi","Kırık Taç","Kor Kalbi"];
    static readonly string[] boons=["Temel değerlerle başla","Sıfır canda üç kat hasar","Her avda +2 sn ruh süresi","Her ilk öldürmede +5 can","Bosslara %40 ek hasar","Ruh %50 hızlı dolar"];
    static readonly string[] costs=["Ek bedel yok","İyileşme yarıya iner","Ruh süresi −3 sn","Azami can −20","Diğerlerine %15 az hasar","Gelen hasar %20 artar"];
    static string RoleName(Role role)=>role==Role.Hunter?"Kül Avcısı":"Muhafız";
    void Loadout()
    {
        bool chooseRole=page==4;
        Bar(0,-edge,360,640+2*edge,"#b1080c15");
        Text(chooseRole?"I     /     II":T(RoleName(selectedRole))+"    ·    II / II",42,12,jade);
        Heading(chooseRole?"Yolcunu seç":"Yadigâr seç",82,26);
        if(chooseRole)
        {
            for(int i=0;i<2;i++)
            {
                float x=96+i*168;
                bool selected=(int)selectedRole==i;
                Bar(x-78,122,156,204,selected?gold:"#715951");
                Bar(x-77,123,154,202,selected?"#ec1b2931":"#f30c111c");
                int frame=(int)(menuTime*5)%4;
                int sx=frame*314;
                cell.Set(sx,0,Math.Min(1254,sx+314),314);
                box.Set(x-69,139,x+69,277);
                pixels.SetColorFilter(null);
                pixels.FilterBitmap=true;
                c.DrawBitmap(art[i==0?"walk":"hunter"],cell,box,pixels);
                pixels.FilterBitmap=false;
                Text(RoleName((Role)i),303,17,selected?bone:gold,x);
                if(selected)Text("◆",128,14,gold,x);
                if(selected)Text("◆",331,14,gold,x);
            }
            bool hunt=selectedRole==Role.Hunter;
            Text(hunt?"Yay    ·    70 can    ·    11 hasar    ·    180 hız":"Kılıç    ·    100 can    ·    15 hasar    ·    150 hız",375,14,bone);
            Text(hunt?"HAYALET ATILIMI":"ZİNCİR DARBESİ",418,12,jade);
            Text(hunt?"Ruh hâlinde hareket ederken 2,4 saniyede":"Ruh hâlindeki vuruşlar sıradan düşmanları",445,13,bone);
            Text(hunt?"bir ileri atılırsın. Menzilin 165’ten 200’e çıkar.":"0,3 sn tutar. Hazırlanmış saldırılar sürer.",466,13,bone);
        }
        else
        {
            for(int i=0;i<6;i++)
            {
                float x=16+i%2*168,y=118+i/2*84;
                bool on=(int)selectedRelic==i;
                Bar(x,y,160,74,on?gold:"#5d5151");
                Bar(x+1,y+1,158,72,on?"#20323a":"#121722");
                if(!journal.Open((Relic)i))
                {
                    Text("KİLİTLİ",y+16,10,gold,x+80);
                    Text(relicNames[i],y+38,14,bone,x+80);
                    Text(Monuments.Goals[journal.Lock((Relic)i)].Task,y+59,9.6f,jade,x+80);
                    continue;
                }
                if(i==0)Seal(x+80,y+24,1);
                else Rune((Gift)(i switch{1=>2,2=>4,3=>8,4=>3,_=>5}),x+70,y+14,2.5f);
                Text(relicNames[i],y+58,14,on?bone:"#ccbfb1",x+80);
            }
            Text(boons[(int)selectedRelic],401,16,jade);
            Text(costs[(int)selectedRelic],430,14,selectedRelic==Relic.None?bone:"#ffab8e");
            Text("Bu seçim tur boyunca geçerli.",470,12,gold);
        }
        ActionLabel(chooseRole?"Yadigârlara Geç":"Yola Çık",536);
        Text("Geri",604,15,bone);
    }
    void LoadoutTap(Vector2 p)
    {
        if(p.Y>574)page=page==4?0:4;
        else if(Math.Abs(p.Y-536)<29 && Math.Abs(p.X-180)<120)
        {
            if(page==4)page=5;
            else { NewRun();return; }
        }
        else if(page==4 && p.Y>=122 && p.Y<=326)
            selectedRole=p.X<180?Role.Knight:Role.Hunter;
        else if(page==5 && p.Y>=118 && p.Y<370 && p.X>=16 && p.X<344)
        {
            int i=(int)((p.Y-118)/84)*2+(p.X<180?0:1);
            if((p.Y-118)%84<=74 && journal.Open((Relic)i))selectedRelic=(Relic)i;
        }
        audio.Play("chime");
        Invalidate();
    }
}
