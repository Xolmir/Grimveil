// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Text.Json.Serialization;

namespace Grimveil;

record Upload(Guid Id,string Hero,int Floor,int Kills,int Seconds,bool Won,bool Practice);
record Login(string Name,string Password);
record Ticket(string Token);
[JsonSourceGenerationOptions(PropertyNamingPolicy=JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(Upload)),JsonSerializable(typeof(Login)),JsonSerializable(typeof(Ticket))]
partial class UploadJson:JsonSerializerContext { }

sealed class UploadPage : ContentPage
{
    static readonly HttpClient Client=new(){BaseAddress=new Uri("http://127.0.0.1:5237/api/"),Timeout=TimeSpan.FromSeconds(6)};
    public UploadPage(Upload result,bool en)
    {
        BackgroundColor=Color.FromArgb("#101720");
        var name=new Entry{Placeholder=en?"Player":"Oyuncu",TextColor=Colors.White};
        var password=new Entry{Placeholder=en?"Password":"Parola",IsPassword=true,TextColor=Colors.White};
        var status=new Label{TextColor=Colors.Wheat, Text=en?"Use your local Companion account.":"Yerel Companion hesabınla giriş yap."};
        var send=new Button{Text=en?"Send score":"Skoru gönder"};
        var back=new Button{Text=en?"Back":"Geri",BackgroundColor=Colors.Transparent,TextColor=Colors.White};
        back.Clicked+=async (_,_)=>await Navigation.PopModalAsync();
        send.Clicked+=async (_,_)=>{
            send.IsEnabled=false;
            try
            {
                using var login=await Client.PostAsJsonAsync("auth/login",new Login(name.Text??"",password.Text??""),UploadJson.Default.Login);
                if(!login.IsSuccessStatusCode){status.Text=en?"Check your credentials.":"Adını ve parolanı kontrol et.";return;}
                var ticket=await login.Content.ReadFromJsonAsync(UploadJson.Default.Ticket);
                using var request=new HttpRequestMessage(HttpMethod.Post,"runs"){
                    Content=JsonContent.Create(result,UploadJson.Default.Upload)};
                request.Headers.Authorization=new AuthenticationHeaderValue("Bearer",ticket!.Token);
                using var response=await Client.SendAsync(request);
                if(response.IsSuccessStatusCode || response.StatusCode==System.Net.HttpStatusCode.Conflict){
                    status.Text=response.IsSuccessStatusCode?(en?"Saved.":"Kaydedildi."):(en?"Already recorded.":"Bu tur zaten kayıtlı.");
                    send.IsVisible=false;
                }else status.Text=en?"Score rejected.":"Skor kabul edilmedi.";
            }
            catch(Exception ex) when(ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException){
                status.Text=en?"Check Companion and USB forwarding.":"Companion ve USB bağlantısını kontrol et.";
            }
            finally{password.Text="";send.IsEnabled=true;}
        };
        Content=new ScrollView{Content=new VerticalStackLayout{Padding=new Thickness(28,60),Spacing=18,
            Children={new Label{Text="GRIMVEIL   /   "+result.Hero+"   ·   "+result.Floor,FontSize=21,TextColor=Colors.White},
                name,password,send,status,back}}};
    }
}
