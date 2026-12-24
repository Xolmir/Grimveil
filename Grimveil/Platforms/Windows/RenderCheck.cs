// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
#if GRIMVEIL_CHECK
using SkiaSharp;
namespace Grimveil;
public partial class ArenaView
{
    int sample;
    internal void CheckFrame(SKBitmap bitmap)
    {
        void Tap(float x,float y)=>OnTouchEvent(new(MotionEventActions.Down,left+x*scale,top+y*scale));
        using(var file=File.Create(Path.Combine(AppContext.BaseDirectory,$"check{sample}.png")))
            bitmap.Encode(file,SKEncodedImageFormat.Png,90);
        switch(sample++)
        {
            case 0: comic=-1;page=0;audio.Muted=true;english=true;break;
            case 1: Tap(180,StartY);break;
            case 2: Tap(180,536);break;
            case 3: Tap(180,536);break;
            case 4:
                for(int i=0;i<70;i++)game.Step(1f/60);
                break;
            case 5:
                if(game.Phase!=Phase.Fight || game.Enemies.Count==0)Environment.Exit(1);
                game.GainXP(100);
                break;
            case 6: game=new();page=SettingsPage;break;
            case 7: page=IdeasPage;break;
            case 8: page=6;break;
            case 9: comic=2;reveal=1;break;
            case 10: comic=5;break;
            default:
                bool translated=Battle.Library.All(g=>T(g.Title)!=g.Title && T(g.Description)!=g.Description)
                    && lines.All(line=>T(line)!=line)
                    && relicNames.All(r=>T(r)!=r)
                    && Monuments.Goals.All(g=>T(g.Task)!=g.Task && T(g.Title)!=g.Title);
                Environment.Exit(translated?0:1);break;
        }
        Invalidate();
    }
}
#endif
