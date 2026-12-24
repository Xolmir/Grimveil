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
            case 0: comic=-1;page=0;audio.Muted=true;break;
            case 1: Tap(180,StartY);break;
            case 2: Tap(180,536);break;
            case 3: Tap(180,536);break;
            case 4:
                for(int i=0;i<70;i++)game.Step(1f/60);
                break;
            default: Environment.Exit(game.Phase==Phase.Fight && game.Enemies.Count>0?0:1);break;
        }
        Invalidate();
    }
}
#endif
