namespace Grimveil;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp() => MauiApp.CreateBuilder()
        .UseMauiApp<App>().ConfigureMauiHandlers(h =>
            h.AddHandler<Arena, ArenaHandler>()).Build();
}
public class App : Application
{
    protected override Window CreateWindow(IActivationState? state) =>
        new(new ContentPage { Content = new Arena() });
}
public class Arena : View { }
public class ArenaHandler : Microsoft.Maui.Handlers.ViewHandler<Arena, ArenaView>
{
    public ArenaHandler() : base(new PropertyMapper<Arena, ArenaHandler>(ViewMapper)) {}
    protected override ArenaView CreatePlatformView() => new(Context);
}
