// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
using Windows.Media.Core;
using Windows.Media.Playback;
namespace Grimveil;

sealed class AudioBank
{
    public AudioBank(GameContext context){}
    readonly Dictionary<string,MediaPlayer> clips=new();
    public bool Muted;
    public void Play(string name)
    {
        if(Muted)return;
        if(name=="break")name="shatter";
        if(!clips.TryGetValue(name,out var clip))
        {
            var file=Path.Combine(AppContext.BaseDirectory,"Art",name+".wav");
            if(!File.Exists(file))return;
            clip=new MediaPlayer {Source=MediaSource.CreateFromUri(new Uri(file)),
                Volume=name switch{"wind"=>.25,"blade" or "bow"=>.32,"pulse"=>.36,"heart" or "heal" or "rank"=>.52,_=>.8}};
            clips.Add(name,clip);
        }
        clip.PlaybackSession.Position=TimeSpan.Zero;
        clip.Play();
    }
    public void Stop(){foreach(var clip in clips.Values)clip.Pause();}
}

public partial class ArenaView
{
    protected override void Escape()
    {
        if(comic>=0 || death>0)return;
        if(game.Phase==Phase.Fight)
        {
            if(sheet){sheet=false;paused=fromPause;}
            else paused=!paused;
            if(paused)audio.Stop();
            touching=false;
            game.Direction=System.Numerics.Vector2.Zero;
            clock.Restart();
        }
        else if(game.Phase==Phase.Menu)
        {
            if(guide)guide=false;
            else if(page is 4 or 5)page=page==5?4:0;
            else PageTap(new(180,591));
        }
        Invalidate();
    }
}
