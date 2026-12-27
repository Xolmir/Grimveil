// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
using Android.App;
using Android.Content.PM;
using Android.OS;

namespace Grimveil;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, ScreenOrientation = ScreenOrientation.Portrait, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnResume()
    {
        base.OnResume();
        if (Window == null) return;
        var controller = AndroidX.Core.View.WindowCompat.GetInsetsController(Window, Window.DecorView);
        if (controller == null) return;
        controller.Hide(AndroidX.Core.View.WindowInsetsCompat.Type.SystemBars());
        controller.SystemBarsBehavior = 2;
    }
}

