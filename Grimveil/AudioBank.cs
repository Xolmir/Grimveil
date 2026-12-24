// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
using Android.Media;
namespace Grimveil;

sealed class AudioBank
{
    readonly SoundPool pool=new SoundPool.Builder()!.SetMaxStreams(12)!.Build()!;
    readonly Dictionary<string,int> sounds=new();
    readonly HashSet<int> ready=new();
    readonly Dictionary<int,string> pending=new();
    readonly Android.OS.Handler timer=new(Android.OS.Looper.MainLooper!);
    int generation;
    long deathAt=-1000;
    public AudioBank(Android.Content.Context context)
    {
        pool.LoadComplete+=(_,e)=>
        {
            if(e.Status!=0){Android.Util.Log.Warn("Grimveil","Ses yüklenemedi "+e.SampleId);return;}
            ready.Add(e.SampleId);
            if(pending.Remove(e.SampleId,out var name))Play(name);
        };
        foreach(var file in context.Assets!.List("")!.Where(f=>f.EndsWith(".wav")))
        {
            string path=Path.Combine(context.CacheDir!.AbsolutePath,file);
            using(var input=context.Assets.Open(file))
            using(var output=File.Create(path)) input.CopyTo(output);
            sounds[file[..^4]]=pool.Load(path,1);
        }
    }
    public bool Muted;
    public void Play(string name)
    {
        if(Muted)return;
        if(name=="break")name="shatter";
        if(!sounds.TryGetValue(name,out int id)){Android.Util.Log.Warn("Grimveil",name);return;}
        if(!ready.Contains(id)){pending[id]=name;return;}
        bool death=name.EndsWith("_down") || name=="shatter";
        long now=Android.OS.SystemClock.UptimeMillis();
        if(death)deathAt=now;
        int delay=name switch{"rank"=>470,"heal" when now-deathAt<300=>260,_=>0};
        float volume=death?1f:name switch{"wind"=>.25f,"blade" or "bow"=>.32f,"pulse"=>.36f,
            "heart" or "heal" or "rank"=>.52f,_=>.8f};
        int priority=death?5:name is "chime" or "scrape" or "roar" or "edict"?4:name=="wind"?1:2;
        int stamp=generation;
        void Emit()
        {
            if(stamp!=generation || Muted)return;
            if(pool.Play(id,volume,volume,priority,0,1)==0)
                Android.Util.Log.Warn("Grimveil","Ses çalınamadı "+name);
        }
        if(delay==0)Emit();else timer.PostDelayed(Emit,delay);
    }
    public void Stop(){generation++;pending.Clear();pool.AutoPause();}
    public void Dispose(){Stop();pool.Release();}
}
