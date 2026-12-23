using Android.Media;
namespace Grimveil;

sealed class AudioBank
{
    readonly SoundPool pool=new SoundPool.Builder()!.SetMaxStreams(8)!.Build()!;
    readonly Dictionary<string,int> sounds=new();
    public AudioBank(Android.Content.Context context)
    {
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
        if(!Muted && sounds.TryGetValue(name=="break"?"chain":name,out int id))
            pool.Play(id,.72f,.72f,1,0,1);
    }
    public void Stop()=>pool.AutoPause();
    public void Dispose()=>pool.Release();
}
