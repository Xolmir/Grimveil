// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
#if WINDOWS
global using G = Grimveil.Desktop.Drawing;
global using Grimveil.Desktop;
#else
global using G = Android.Graphics;
global using SurfaceView = Android.Views.View;
global using GameContext = Android.Content.Context;
global using MotionEvent=Android.Views.MotionEvent;
global using MotionEventActions=Android.Views.MotionEventActions;
#endif
