using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Globalization;
using System.IO;
namespace PhasmoVN {
internal static class Night {
 static Color C(string hex){return (Color)ColorConverter.ConvertFromString("#"+hex);}
 static SolidColorBrush B(string hex){return new SolidColorBrush(C(hex));}
 static LinearGradientBrush Sky(string x,string y){return new LinearGradientBrush(C(x),C(y),90);}
 static RadialGradientBrush Glow(string x,string y){return new RadialGradientBrush(C(x),C(y));}
 static Random r=new Random(23);
 static void Tree(DrawingContext d,double x,double bottom,double h,Brush ink){
    d.DrawRectangle(ink,null,new Rect(x-h*.012,bottom-h,h*.024,h));
    for(int j=0;j<25;j++){
        double f=(j+1)/29.0,y=bottom-h+f*h,w=h*(.013+.17*f)*(.68+r.NextDouble()*.43);
        for(int sign=-1;sign<=1;sign+=2){
            var g=new StreamGeometry();
            using(var c=g.Open()){
                c.BeginFigure(new Point(x,y-h*.08),true,true);
                for(int k=1;k<=6;k++)c.LineTo(new Point(x+sign*w*k/6,y-h*.06+h*(.12*k/6)+r.NextDouble()*h*.028),true,true);
                for(int k=6;k>=0;k--)c.LineTo(new Point(x+sign*w*k/6,y+h*(.10*k/6)+r.NextDouble()*h*.04),true,true);
            }d.DrawGeometry(ink,null,g);
        }
    }
 }
 static void Shape(DrawingContext d,string path,string color){d.DrawGeometry(B(color),null,Geometry.Parse(path));}
 internal static BitmapSource Art(){
    var canvas=new DrawingVisual();
    using(var d=canvas.RenderOpen()){
        d.PushTransform(new ScaleTransform(2,2));
        d.DrawRectangle(Sky("142633","82ADB0"),null,new Rect(0,0,856,246));
        for(int i=0;i<230;i++)d.DrawEllipse(B("7EDDE9E7"),null,new Point(r.Next(856),r.Next(140)),.5,.5);
        Point moon=new Point(617,88);
        d.DrawEllipse(Glow("B7EFFFF8","00AEDED9"),null,moon,166,166);
        d.DrawEllipse(Sky("F0F9ED","AFD3D0"),null,moon,50,50);
        for(int i=0;i<80;i++){
            double x=r.Next(-42,43),y=r.Next(-42,43);
            if(x*x+y*y<1750)d.DrawEllipse(Glow("18548283","00548283"),null,new Point(moon.X+x,moon.Y+y),r.Next(4,11),r.Next(3,10));
        }
        for(int i=0;i<36;i++)d.DrawEllipse(Glow("4640606B","0040606B"),null,new Point(r.Next(300,890),r.Next(60,160)),r.Next(70,180),r.Next(4,16));
        for(int j=0;j<3;j++){
            var ink=B(new string[]{"557C85","365763","1A343F"}[j]);
            for(int i=300;i<=895;i+=r.Next(6,12)){
                double h=20+r.Next(12,58)+(12+j*8)*Math.Sin(i/57.0+j)+Math.Abs(i-620)*.17;
                Tree(d,i,178+20*j,h,ink);
            }
            d.DrawRectangle(ink,null,new Rect(298,173+20*j,590,80));
            d.DrawEllipse(Glow("888FBABC","008FBABC"),null,new Point(580,177+j*17),365,35);
        }
        Shape(d,"M427,226 L493,214 545,207 624,205 675,192 748,193 856,176 856,255 420,255Z","0C1B23");
        Shape(d,"M556,205 V157 L587,125 H623 L654,89 670,110 V91 H681 V122 L694,135 H725 L747,157 V204Z","101D26");
        Shape(d,"M569,161 L601,127 H626 L650,99 681,143 681,204 569,208Z","172832");
        Shape(d,"M604,149 L652,88 703,149 696,149 652,99 610,150Z M542,164 L583,121 630,121 612,151 604,164 Z M688,135 L728,135 755,164 700,164Z","09151B");
        for(int j=0;j<10;j++)d.DrawLine(new Pen(B("80101A22"),1),new Point(560,165+j*4),new Point(742,165+j*4));
        foreach(int x in new int[]{579,610,641,671,716,648}){
            int y=x==648?124:171;
            bool lit=x==648||x==610;
            if(lit)d.DrawEllipse(Glow("88F6AD54","00F6AD54"),null,new Point(x+5,y+7),27,29);
            d.DrawRectangle(lit?Sky("D68A44","FFE7A8"):Sky("233742","071118"),new Pen(B("09131A"),2),new Rect(x,y,10,16));
            d.DrawRectangle(B("0B171F"),null,new Rect(x+4,y,1.5,16));
            d.DrawRectangle(B("0B171F"),null,new Rect(x,y+7,10,1.5));
        }
        Shape(d,"M636,208 V169 H657 V208Z M627,169 L646,153 666,169Z M548,163 H752 V166 H548Z M561,164 H564 V216 H561Z M733,164 H736 V210 H733Z","081219");
        for(int i=0;i<9;i++)Tree(d,465+i*11,228,r.Next(50,146),B("0D202A"));
        for(int i=0;i<10;i++)Tree(d,754+i*12,219,r.Next(80,216),B("0A1A22"));
        for(int i=0;i<20;i++)d.DrawEllipse(Glow("355C8C94","005C8C94"),null,new Point(r.Next(350,860),r.Next(188,237)),r.Next(60,220),r.Next(6,23));
        Tree(d,437,258,277,B("09141C"));Tree(d,855,256,284,B("08141A"));
        d.Pop();
    }
    return Render(canvas,1712,492);
 }
 internal static BitmapSource Render(Visual v,int w,int h){
    var img=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);
    img.Render(v);img.Freeze();return img;
 }
 internal static void Save(BitmapSource b,string p){
    var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(b));
    using(var f=File.Create(p))enc.Save(f);
 }
}
}
