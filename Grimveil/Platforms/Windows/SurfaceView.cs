// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Imaging;
using SkiaSharp;
using Windows.System;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Numerics;
namespace Grimveil.Desktop;

public sealed class GameContext
{
    public GameContext Assets=>this;
    public string[] List(string dir)=>Directory.GetFiles(System.IO.Path.Combine(AppContext.BaseDirectory,"Art")).Select(f=>System.IO.Path.GetFileName(f)).ToArray();
    public Stream Open(string file)=>File.OpenRead(System.IO.Path.Combine(AppContext.BaseDirectory,"Art",file));
}
public enum MotionEventActions { Down, Move, Up, Cancel }
public record MotionEvent(MotionEventActions Action,float X,float Y)
{
    public float GetX()=>X;
    public float GetY()=>Y;
}
public abstract class SurfaceView:Microsoft.UI.Xaml.Controls.Grid
{
    readonly Microsoft.UI.Xaml.Controls.Image screen=new(){Stretch=Microsoft.UI.Xaml.Media.Stretch.Fill};
    readonly DispatcherTimer timer=new(){Interval=TimeSpan.FromMilliseconds(16)};
    readonly HashSet<VirtualKey> keys=new();
    WriteableBitmap? frame;
    SKBitmap? buffer;
    Drawing.Canvas? canvas;
    bool dirty=true;
    uint? pointer;
    public static SurfaceView? Current {get;private set;}
    public new int Width=>(int)ActualWidth;
    public new int Height=>(int)ActualHeight;
    protected SurfaceView(GameContext context)
    {
        Current=this;
        IsTabStop=true;
        Children.Add(screen);
        Loaded+=(_,_)=>{Focus(FocusState.Programmatic);timer.Start();};
        Unloaded+=(_,_)=>{timer.Stop();ReleaseFrame();};
        SizeChanged+=(_,_)=>Invalidate();
        timer.Tick+=(_,_)=>RenderFrame();
        PointerPressed+=(_,e)=>{
            if(pointer!=null)return;
            Focus(FocusState.Pointer);
            pointer=e.Pointer.PointerId;
            CapturePointer(e.Pointer);
            Send(e,MotionEventActions.Down);
        };
        PointerMoved+=(_,e)=>{if(pointer==e.Pointer.PointerId)Send(e,MotionEventActions.Move);};
        PointerReleased+=(_,e)=>{
            if(pointer!=e.Pointer.PointerId)return;
            pointer=null;
            Send(e,MotionEventActions.Up);
            ReleasePointerCapture(e.Pointer);
        };
        PointerCaptureLost+=(_,e)=>{if(pointer==e.Pointer.PointerId){pointer=null;Send(e,MotionEventActions.Cancel);}};
        KeyDown+=(_,e)=>{if(keys.Add(e.Key) && e.Key==VirtualKey.Escape)Escape();};
        KeyUp+=(_,e)=>keys.Remove(e.Key);
    }
    protected virtual void Escape(){}
    protected Vector2 Keyboard()
    {
        int Axis(VirtualKey a,VirtualKey b)=>keys.Contains(a)||keys.Contains(b)?1:0;
        var v=new Vector2(Axis(VirtualKey.D,VirtualKey.Right)-Axis(VirtualKey.A,VirtualKey.Left),
            Axis(VirtualKey.S,VirtualKey.Down)-Axis(VirtualKey.W,VirtualKey.Up));
        return v/Math.Max(1,v.Length());
    }
    void Send(Microsoft.UI.Xaml.Input.PointerRoutedEventArgs e,MotionEventActions action)
    {
        var p=e.GetCurrentPoint(this).Position;
        e.Handled=OnTouchEvent(new(action,(float)p.X,(float)p.Y));
    }
    void ReleaseFrame()
    {
        canvas?.Dispose();buffer?.Dispose();frame=null;canvas=null;buffer=null;
    }
    void RenderFrame()
    {
        if(!dirty || Width<2 || Height<2)return;
        dirty=false;
        if(frame==null || frame.PixelWidth!=Width || frame.PixelHeight!=Height)
        {
            ReleaseFrame();
            frame=new WriteableBitmap(Width,Height);
            screen.Source=frame;
            var info=new SKImageInfo(Width,Height,SKColorType.Bgra8888,SKAlphaType.Premul);
            buffer=new SKBitmap(info);
            canvas=new Drawing.Canvas(new SKCanvas(buffer));
        }
        OnDraw(canvas!);
        using(var stream=frame.PixelBuffer.AsStream())stream.Write(buffer!.GetPixelSpan());
        frame.Invalidate();
#if GRIMVEIL_CHECK
        if(this is ArenaView arena)arena.CheckFrame(buffer!);
#endif
    }
    public void Invalidate()=>dirty=true;
    protected void SetWillNotDraw(bool unused){}
    protected void PostInvalidateOnAnimation()=>Invalidate();
    protected void PostInvalidateDelayed(int milliseconds)=>Invalidate();
    public virtual void OnWindowFocusChanged(bool hasWindowFocus){if(!hasWindowFocus)keys.Clear();}
    public abstract bool OnTouchEvent(MotionEvent? e);
    protected abstract void OnDraw(Drawing.Canvas canvas);
}
