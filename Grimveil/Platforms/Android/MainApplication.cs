// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
using Android.App;
using Android.Runtime;

namespace Grimveil;

[Application]
public class MainApplication : MauiApplication
{
	public MainApplication(IntPtr handle, JniHandleOwnership ownership)
		: base(handle, ownership)
	{
	}

	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
