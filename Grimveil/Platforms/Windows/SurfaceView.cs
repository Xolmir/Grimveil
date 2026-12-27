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
    Stream? frameStream;
    long nextFrame;
    long lastDraw;
    readonly bool diagnostics=Environment.GetEnvironmentVariable("GRIMVEIL_FPS")=="1";
    readonly System.Diagnostics.Stopwatch meter=new();
    int frames;
    double drawMs,copyMs;
    void OnRendering(object? sender,object args)=>RenderFrame();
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
        Loaded+=(_,_)=>{Focus(FocusState.Programmatic);Invalidate();Microsoft.UI.Xaml.Media.CompositionTarget.Rendering+=OnRendering;};
        Unloaded+=(_,_)=>{Microsoft.UI.Xaml.Media.CompositionTarget.Rendering-=OnRendering;ReleaseFrame();};
        SizeChanged+=(_,_)=>Invalidate();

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
        frameStream?.Dispose();frameStream=null;canvas?.Dispose();buffer?.Dispose();frame=null;canvas=null;buffer=null;
    }
    void RenderFrame()
    {
        if(!dirty || Width<2 || Height<2 || Environment.TickCount64<nextFrame)return;
        // Avoid redrawing the full bitmap at 120–144 Hz on high refresh displays.
        long now=System.Diagnostics.Stopwatch.GetTimestamp();
        if(System.Diagnostics.Stopwatch.GetElapsedTime(lastDraw,now).TotalMilliseconds<13)return;
        lastDraw=now;
        nextFrame=0;
        dirty=false;
        if(frame==null || frame.PixelWidth!=Width || frame.PixelHeight!=Height)
        {
            ReleaseFrame();
            frame=new WriteableBitmap(Width,Height);
            screen.Source=frame;
            frameStream=frame.PixelBuffer.AsStream();
            var info=new SKImageInfo(Width,Height,SKColorType.Bgra8888,SKAlphaType.Premul);
            buffer=new SKBitmap(info);
            canvas=new Drawing.Canvas(new SKCanvas(buffer));
        }
        if(diagnostics && !meter.IsRunning)meter.Start();
        double start=meter.Elapsed.TotalMilliseconds;
        OnDraw(canvas!);
        double drawn=meter.Elapsed.TotalMilliseconds;
        frameStream!.Position=0;
        frameStream.Write(buffer!.GetPixelSpan());
        frame.Invalidate();
        if(diagnostics)
        {
            drawMs+=drawn-start;
            copyMs+=meter.Elapsed.TotalMilliseconds-drawn;
            frames++;
            if(meter.ElapsedMilliseconds>=2000)
            {
                System.IO.File.AppendAllText(System.IO.Path.Combine(AppContext.BaseDirectory,"fps.log"),
                    $"{frames/meter.Elapsed.TotalSeconds:F1} fps | {drawMs/frames:F2} draw | {copyMs/frames:F2} copy ms\n");
                frames=0;drawMs=copyMs=0;meter.Restart();
            }
        }
#if GRIMVEIL_CHECK
        if(this is ArenaView arena)arena.CheckFrame(buffer!);
#endif
    }
    public void Invalidate(){dirty=true;nextFrame=0;}
    protected void SetWillNotDraw(bool unused){}
    protected void PostInvalidateOnAnimation()=>Invalidate();
    protected void PostInvalidateDelayed(int milliseconds){dirty=true;nextFrame=Environment.TickCount64+milliseconds;}
    public virtual void OnWindowFocusChanged(bool hasWindowFocus){if(!hasWindowFocus)keys.Clear();}
    public abstract bool OnTouchEvent(MotionEvent? e);
    protected abstract void OnDraw(Drawing.Canvas canvas);
}
