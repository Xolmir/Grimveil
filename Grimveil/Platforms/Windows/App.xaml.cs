// SPDX-License-Identifier: MIT
namespace Grimveil.WinUI;
public partial class App : MauiWinUIApplication
{
    public App() => InitializeComponent();
    protected override MauiApp CreateMauiApp()=>MauiProgram.CreateMauiApp();
}
