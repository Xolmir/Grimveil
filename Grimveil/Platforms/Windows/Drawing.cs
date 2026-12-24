// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
using SkiaSharp;
namespace Grimveil.Desktop.Drawing;

public readonly record struct Color(SKColor Value)
{
    public static Color ParseColor(string value)=>new(SKColor.Parse(value));
    public static Color Argb(int a,int r,int g,int b)=>new(new SKColor((byte)r,(byte)g,(byte)b,(byte)Math.Clamp(a,0,255)));
}
public class Bitmap(SKBitmap data):IDisposable
{
    internal readonly SKBitmap Data=data;
    public int Width=>Data.Width;
    public int Height=>Data.Height;
    public enum Config { Argb8888 }
    public static Bitmap CreateBitmap(int w,int h,Config type)=>new(new SKBitmap(w,h,SKColorType.Bgra8888,SKAlphaType.Premul));
    public void Dispose()=>Data.Dispose();
}
public static class BitmapFactory
{
    public static Bitmap DecodeStream(Stream stream)=>new(SKBitmap.Decode(stream));
}
public class Rect(int left=0,int top=0,int right=0,int bottom=0)
{
    internal SKRect Bounds=new(left,top,right,bottom);
    public void Set(int l,int t,int r,int b)=>Bounds=new(l,t,r,b);
    public int Right{set=>Bounds.Right=value;}
    public int Left{set=>Bounds.Left=value;}
    public int Width()=>(int)Bounds.Width;
    public int Height()=>(int)Bounds.Height;
}
public class RectF
{
    internal SKRect Bounds;
    public void Set(float l,float t,float r,float b)=>Bounds=new(l,t,r,b);
}
public enum TypefaceStyle { Bold }
public class Typeface
{
    public static Typeface Create(string family,TypefaceStyle style)=>new();
}
public class ColorFilter(SKColorFilter filter){internal SKColorFilter Filter=filter;}
public static class PorterDuff { public enum Mode{ SrcAtop } }
public class PorterDuffColorFilter(Color color,PorterDuff.Mode mode):ColorFilter(SKColorFilter.CreateBlendMode(color.Value,mode==PorterDuff.Mode.SrcAtop?SKBlendMode.SrcATop:throw new ArgumentOutOfRangeException(nameof(mode))));
public class Path:SKPath {}
public class Paint
{
    static readonly SKTypeface Serif=SKTypeface.FromFamilyName("Georgia",SKFontStyle.Bold);
    static readonly SKTypeface Sans=SKTypeface.FromFamilyName("Segoe UI",SKFontStyle.Bold);
    public enum Align{Left,Center,Right}
    public enum Style{Fill,Stroke}
    internal readonly SKPaint P=new(){Color=SKColors.White,Typeface=Sans};
    public bool AntiAlias{set=>P.IsAntialias=value;}
    public bool FilterBitmap{set=>P.FilterQuality=value?SKFilterQuality.Low:SKFilterQuality.None;}
    public int Alpha{set=>P.Color=P.Color.WithAlpha((byte)Math.Clamp(value,0,255));}
    public Color Color{set=>P.Color=value.Value;}
    public float TextSize{set=>P.TextSize=value;}
    public bool FakeBoldText{set=>P.FakeBoldText=false;}
    public float StrokeWidth{get=>P.StrokeWidth;set=>P.StrokeWidth=value;}
    public Align TextAlign{set=>P.TextAlign=(SKTextAlign)value;}
    public void SetStyle(Style s)=>P.Style=s==Style.Fill?SKPaintStyle.Fill:SKPaintStyle.Stroke;
    public void SetTypeface(Typeface? t)=>P.Typeface=t==null?Sans:Serif;
    public void SetColorFilter(ColorFilter? filter)=>P.ColorFilter=filter?.Filter;
}
public sealed class Canvas:IDisposable
{
    readonly SKCanvas target;
    public Canvas(Bitmap b):this(new SKCanvas(b.Data)){}
    public Canvas(SKCanvas canvas)=>target=canvas;
    public void Dispose()=>target.Dispose();
    public void Save()=>target.Save();
    public void Restore()=>target.Restore();
    public void Translate(float x,float y)=>target.Translate(x,y);
    public void Scale(float x,float y)=>target.Scale(x,y);
    public void Rotate(float degrees)=>target.RotateDegrees(degrees);
    public void DrawColor(Color color)=>target.Clear(color.Value);
    public void ClipPath(Path p)=>target.ClipPath(p);
    public void ClipRect(float x,float y,float r,float b)=>target.ClipRect(new SKRect(x,y,r,b));
    static readonly SKTypeface Symbols=SKTypeface.FromFamilyName("Segoe UI Symbol");
    public void DrawText(string text,float x,float y,Paint paint)
    {
        var original=paint.P.Typeface;
        if(text.Contains('◆') || text.Contains('◇') || text.Contains('✦') || text.Contains('●') || text.Contains('○'))
            paint.P.Typeface=Symbols;
        target.DrawText(text,x,y,paint.P);
        paint.P.Typeface=original;
    }
    public void DrawBitmap(Bitmap b,Rect? src,RectF dest,Paint? paint)=>target.DrawBitmap(b.Data,src?.Bounds??new SKRect(0,0,b.Width,b.Height),dest.Bounds,paint?.P);
    public void DrawRect(float x,float y,float r,float b,Paint p)=>target.DrawRect(new SKRect(x,y,r,b),p.P);
    public void DrawOval(float x,float y,float r,float b,Paint p)=>target.DrawOval(new SKRect(x,y,r,b),p.P);
    public void DrawArc(RectF rect,float start,float sweep,bool center,Paint p)=>target.DrawArc(rect.Bounds,start,sweep,center,p.P);
    public void DrawCircle(float x,float y,float radius,Paint p)=>target.DrawCircle(x,y,radius,p.P);
    public void DrawPath(Path path,Paint p)=>target.DrawPath(path,p.P);
    public void DrawLine(float a,float b,float x,float y,Paint p)=>target.DrawLine(a,b,x,y,p.P);
    public void DrawPoints(float[] points,int offset,int count,Paint p)
    {
        for(int i=offset;i<offset+count;i+=2)target.DrawPoint(points[i],points[i+1],p.P);
    }
}
