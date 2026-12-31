// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
namespace Grimveil;

sealed class AccountPage:ContentPage
{
    readonly bool en=Preferences.Default.Get("english",false);
    bool register,started;
    readonly Entry name=new(){MaxLength=20,ReturnType=ReturnType.Next};
    readonly Entry password=new(){IsPassword=true,MaxLength=128,ReturnType=ReturnType.Go};
    readonly Label help=new(){FontSize=13,TextColor=Color.FromArgb("#c2cdd1")};
    readonly Label status=new(){FontSize=14,TextColor=Color.FromArgb("#ffad91")};
    readonly Button submit=new(){HeightRequest=48,CornerRadius=4,BackgroundColor=Color.FromArgb("#efbb7b"),TextColor=Colors.Black,FontAttributes=FontAttributes.Bold};
    readonly Button offline=new(){BackgroundColor=Color.FromArgb("#24363b"),TextColor=Color.FromArgb("#a1e1d4"),CornerRadius=4};
    readonly Button change=new(){BackgroundColor=Colors.Transparent,TextColor=Color.FromArgb("#f3ca97")};
    readonly VerticalStackLayout form=new(){Padding=new Thickness(32,0,32,25),Spacing=12,IsVisible=false};
    public AccountPage(bool restore=true)
    {
        BackgroundColor=Color.FromArgb("#0c131e");
        var image=new Image{Source=ImageSource.FromStream(()=>typeof(AccountPage).Assembly.GetManifestResourceStream("gate.png")!),Aspect=Aspect.AspectFill};
        var banner=new Grid{HeightRequest=245,IsClippedToBounds=true};
        banner.Add(image);
        banner.Add(new BoxView{Background=new LinearGradientBrush(new GradientStopCollection{
            new GradientStop(Colors.Transparent,.35f),new GradientStop(BackgroundColor,1)},new Point(0,0),new Point(0,1))});
        banner.Add(new Label{Text="GRIMVEIL",TextColor=Colors.Wheat,CharacterSpacing=6,FontSize=32,
            FontAttributes=FontAttributes.Bold,HorizontalOptions=LayoutOptions.Center,VerticalOptions=LayoutOptions.End,Margin=12});
        name.Placeholder=en?"Player name":"Oyuncu adı";
        password.Placeholder=en?"Password":"Parola";
        foreach(var field in new[]{name,password}){
            field.BackgroundColor=Color.FromArgb("#202d3c");
            field.TextColor=Colors.White;
            field.PlaceholderColor=Color.FromArgb("#abc0cf");
            field.HeightRequest=47;
        }
        name.Completed+=(_,_)=>password.Focus();
        password.Completed+=async (_,_)=>await Submit();
        change.Clicked+=(_,_)=>{register=!register;status.Text="";UpdateForm();};
        submit.Clicked+=async (_,_)=>await Submit();
        offline.Text=en?"Play offline":"Çevrimdışı oyna";
        offline.Clicked+=(_,_)=>ScoresClient.PlayOffline();
        foreach(var item in new View[]{help,name,password,submit,change,offline,status})form.Add(item);
        UpdateForm();
        Content=new ScrollView{Content=new VerticalStackLayout{Children={banner,form}}};
        Loaded+=async (_,_)=>{
            if(started)return;
            started=true;
            try{
                if(restore && await ScoresClient.Restore() is Ticket t){ScoresClient.Play(t);return;}
            }catch(Exception){status.Text=en?"Sign in again.":"Oturum açılamadı. Tekrar giriş yap.";}
            form.IsVisible=true;
        };
    }
    void UpdateForm()
    {
        help.Text=register?(en?"Use 3–20 letters, numbers or _. Password needs 10+ characters, upper and lower case, a digit and a symbol.":"İsim 3–20 harf, rakam veya _ içerebilir. Parola en az 10 karakter, büyük ve küçük harf, rakam ve simge içermeli."):
            (en?"Sign in to save your runs automatically.":"Seferlerini otomatik kaydetmek için giriş yap.");
        submit.Text=register?(en?"Create account":"Hesap oluştur"):(en?"Sign in":"Giriş yap");
        change.Text=register?(en?"I have an account":"Hesabım var"):(en?"Create account":"Hesap oluştur");
    }
    async Task Submit()
    {
        if(!submit.IsEnabled)return;
        var login=new Login(name.Text?.Trim()??"",password.Text??"");
        if(login.Name.Length<3 || login.Password.Length<10){status.Text=en?"Check your name and password.":"En az 3 karakterlik ad ve 10 karakterlik parola gerekli.";return;}
        submit.IsEnabled=offline.IsEnabled=change.IsEnabled=false;
        status.Text=en?"Connecting…":"Bağlanıyor…";
        try{
            var t=await ScoresClient.Enter(login,register);
            if(t!=null){
                var count=ScoresClient.LocalCount();
                if(count>0 && await DisplayAlertAsync(en?"Local runs":"Çevrimdışı seferler",
                    en?$"Send {count} local runs to {t.Name}?":$"Cihazdaki {count} sefer {t.Name} hesabına aktarılsın mı?",
                    en?"Send":"Aktar",en?"Keep local":"Cihazda kalsın"))
                    ScoresClient.Import(t);
                ScoresClient.Play(t);
                return;
            }
            status.Text=register?(en?"Name taken or invalid details.":"Ad kullanımda veya bilgiler kurallara uymuyor."):(en?"Check your credentials.":"Adını ve parolanı kontrol et.");
        }catch(Exception ex) when(ex is HttpRequestException or TaskCanceledException){
            status.Text=en?"Server unavailable. Retry or play offline.":"Sunucuya ulaşılamadı. Tekrar dene veya çevrimdışı oyna.";
        }catch(Exception){status.Text=en?"Could not save session.":"Oturum güvenli depoya kaydedilemedi.";}
        finally{password.Text="";submit.IsEnabled=offline.IsEnabled=change.IsEnabled=true;}
    }
}
