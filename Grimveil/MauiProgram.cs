// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
namespace Grimveil;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp() => MauiApp.CreateBuilder()
        .UseMauiApp<App>().ConfigureMauiHandlers(h =>
            h.AddHandler<Arena, ArenaHandler>()).Build();
}
public class App : Application
{
    protected override Window CreateWindow(IActivationState? state)
    {
        var window=new Window(new ContentPage { Content=new Arena(), BackgroundColor=Colors.Black });
#if WINDOWS
        window.Width=420;
        window.Height=Math.Min(910,DeviceDisplay.MainDisplayInfo.Height/DeviceDisplay.MainDisplayInfo.Density-105);
        window.Title="Grimveil 1.20";
        window.Deactivated+=(_,_)=>ArenaView.Current?.OnWindowFocusChanged(false);
        window.Activated+=(_,_)=>ArenaView.Current?.OnWindowFocusChanged(true);
#endif
        return window;
    }
}
public class Arena : View { }
public class ArenaHandler : Microsoft.Maui.Handlers.ViewHandler<Arena, ArenaView>
{
    public ArenaHandler() : base(new PropertyMapper<Arena, ArenaHandler>(ViewMapper)) {}
#if WINDOWS
    protected override ArenaView CreatePlatformView()=>new(new GameContext());
#else
    protected override ArenaView CreatePlatformView()=>new(Context);
#endif
}
