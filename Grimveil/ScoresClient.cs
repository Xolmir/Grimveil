// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
using System.Net;
using System.Reflection;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Grimveil;

record Upload(Guid Id,string Hero,int Floor,int Kills,int Seconds,bool Won,bool Practice);
record Login(string Name,string Password);
record Ticket(string Token,string Name,string PlayerId,DateTime Expires);
[JsonSourceGenerationOptions(PropertyNamingPolicy=JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(Upload)),JsonSerializable(typeof(Login)),JsonSerializable(typeof(Ticket))]
partial class UploadJson:JsonSerializerContext { }

static class ScoresClient
{
    static Uri ApiAddress()
    {
        var origin = typeof(ScoresClient).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .SingleOrDefault(a => a.Key == "CompanionOrigin")?.Value;
        if (string.IsNullOrEmpty(origin)) return new("http://127.0.0.1:5237/api/");
        if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri) || uri.Scheme != "https" ||
            uri.PathAndQuery != "/" || uri.Fragment != "" || uri.UserInfo != "")
            throw new InvalidOperationException("CompanionOrigin must be an HTTPS origin.");
        return new(uri, "/api/");
    }

    static readonly Uri Api = ApiAddress();
    static readonly string Key = Api.IsLoopback ? "grimveil.session.v1" : "grimveil.session.v1." + Api.Authority;
    static readonly HttpClient Client = new(new HttpClientHandler { AllowAutoRedirect = false })
    {
        BaseAddress = Api, Timeout = TimeSpan.FromSeconds(Api.IsLoopback ? 5 : 90)
    };
    static Ticket? current;
    static readonly Ticket Local=new("","Yerel",Guid.Empty.ToString(),DateTime.MaxValue);
    public static bool Offline=>current==Local;
    public static void PlayOffline()=>Play(Local);
    public static int LocalCount()
    {
        var path=DirectoryFor(Local);
        return Directory.Exists(path)?Directory.GetFiles(path,"*.json").Length:0;
    }
    public static void Import(Ticket owner)
    {
        var target=Directory.CreateDirectory(DirectoryFor(owner));
        foreach(var path in Directory.GetFiles(DirectoryFor(Local),"*.json"))
            File.Move(path,Path.Combine(target.FullName,Path.GetFileName(path)),true);
    }
    static bool syncing,expired,failed;
    static int pending;
    static Action? repaint;
    static IDispatcherTimer? timer;
    public static string Name=>current?.Name??"";
    static string DirectoryFor(Ticket t)=>Path.Combine(FileSystem.AppDataDirectory,"scores",Guid.Parse(t.PlayerId).ToString("N"));
    public static string Status(bool en)=>Offline&&!failed?(en?$"Local runs: {pending}":$"Cihazdaki seferler: {pending}"):expired?(en?"Sign in again to sync":"Eşitlemek için tekrar giriş yap"):
        failed?(en?"Score storage error":"Skor kaydı başarısız"):
        pending>0?(en?$"Pending scores: {pending}":$"Bekleyen skor: {pending}"):
        (en?"Scores synced":"Skorlar eşitlendi");

    public static async Task<Ticket?> Restore()
    {
        var stored=await SecureStorage.Default.GetAsync(Key);
        if(stored==null)return null;
        var t=JsonSerializer.Deserialize(stored,UploadJson.Default.Ticket);
        if(t==null || t.Expires<=DateTime.UtcNow)return null;
        try
        {
            using var request=Authorized(t,HttpMethod.Get,"stats");
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            using var response=await Client.SendAsync(request,timeout.Token);
            if(response.StatusCode==HttpStatusCode.Unauthorized)return null;
        }
        catch(Exception ex) when(ex is HttpRequestException or TaskCanceledException){ /* Cached offline session. */ }
        return t;
    }

    public static async Task<Ticket?> Enter(Login login,bool register)
    {
        if(register)
        {
            using var created=await Client.PostAsJsonAsync("auth/register",login,UploadJson.Default.Login);
            if(!created.IsSuccessStatusCode)return null;
        }
        using var response=await Client.PostAsJsonAsync("auth/login?device=true",login,UploadJson.Default.Login);
        if(!response.IsSuccessStatusCode)return null;
        var t=await response.Content.ReadFromJsonAsync(UploadJson.Default.Ticket);
        if(t==null || !Guid.TryParse(t.PlayerId,out _))throw new JsonException();
        await SecureStorage.Default.SetAsync(Key,JsonSerializer.Serialize(t,UploadJson.Default.Ticket));
        return t;
    }

    static HttpRequestMessage Authorized(Ticket t,HttpMethod method,string path)
    {
        var request=new HttpRequestMessage(method,path);
        request.Headers.Authorization=new AuthenticationHeaderValue("Bearer",t.Token);
        return request;
    }
    static Window Root=>Microsoft.Maui.Controls.Application.Current!.Windows[0];
    public static void Play(Ticket t)
    {
        current=t;
        pending=Offline?LocalCount():0;
        expired=failed=false;
        repaint=null;
        Root.Page=new ContentPage{Content=new Arena(),BackgroundColor=Colors.Black};
        if(Offline)return;
        timer=Root.Dispatcher.CreateTimer();
        timer.Interval=TimeSpan.FromSeconds(10);
        timer.Tick+=(_,_)=>{if(pending>0)_=Sync();};
        timer.Start();
        _=Sync();
    }
    public static void SignOut()
    {
        var wasOffline=Offline;
        timer?.Stop();
        current=null;
        repaint=null;
        pending=0;
        if(!wasOffline) SecureStorage.Default.Remove(Key);
        Root.Page=new AccountPage(false);
    }
    public static void Store(Upload result,Action invalidate)
    {
        if(current==null)return;
        repaint=invalidate;
        try
        {
            var folder=Directory.CreateDirectory(DirectoryFor(current));
            var path=Path.Combine(folder.FullName,result.Id+".json");
            File.WriteAllText(path+".tmp",JsonSerializer.Serialize(result,UploadJson.Default.Upload));
            File.Move(path+".tmp",path,true);
            pending++;
            _=Sync();
        }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException){failed=true;}
    }

    // Keep files until this account's server acknowledgement, including a duplicate after a lost response.
    static async Task Sync()
    {
        if(Offline || current is not Ticket owner || syncing || expired)return;
        syncing=true;
        try
        {
            var dir=Directory.CreateDirectory(DirectoryFor(owner));
            var files=dir.GetFiles("*.json");
            pending=files.Length;
            foreach(var file in files)
            {
                if(current!=owner)break;
                using var request=Authorized(owner,HttpMethod.Post,"runs");
                request.Content=new StringContent(File.ReadAllText(file.FullName),System.Text.Encoding.UTF8,"application/json");
                using var response=await Client.SendAsync(request);
                if(current!=owner)break;
                if(response.StatusCode==HttpStatusCode.Unauthorized){expired=true;break;}
                if(!response.IsSuccessStatusCode && response.StatusCode!=HttpStatusCode.Conflict)continue;
                file.Delete();
                pending--;
            }
        }
        catch(Exception ex) when(ex is HttpRequestException or TaskCanceledException){ /* Retry on next tick. */ }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException){failed=true;}
        finally
        {
            syncing=false;
            if(current==owner)repaint?.Invoke();
            else if(current!=null)_=Sync();
        }
    }
}
