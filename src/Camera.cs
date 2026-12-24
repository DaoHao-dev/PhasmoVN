using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Windows;
using System.Collections.Generic;
using System.Reflection;
using System.IO;

namespace PhasmoVN {
partial class Launcher {
    readonly List<BitmapSource> images=new List<BitmapSource>();
    readonly List<string> scenes=new List<string>();
    int current;
    bool motion=SystemParameters.ClientAreaAnimation;
    readonly DispatcherTimer clock=new DispatcherTimer();
    readonly DispatcherTimer weather=new DispatcherTimer(DispatcherPriority.Background);
    static readonly string prefs=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PhasmoVN","view.txt");
    readonly RainLayer rain=new RainLayer();

    void Remember(){
#if !QA
        try{
            Directory.CreateDirectory(Path.GetDirectoryName(prefs));
            File.WriteAllText(prefs,scenes[current]+"\n"+(motion?"1":"0"));
        }catch(IOException){}catch(UnauthorizedAccessException){}catch(System.Security.SecurityException){}
#endif
    }
    void Weather(){
        Btn("Effects").Foreground=motion?Brushes.Aquamarine:Brushes.LightGray;
        Btn("Effects").ToolTip=motion?Ui.Text("Tắt chuyển động","Disable motion"):Ui.Text("Bật chuyển động","Enable motion");
        Get<System.Windows.Shapes.Path>("Slash").Visibility=motion?Visibility.Collapsed:Visibility.Visible;
        weather.Stop();
        Get<Image>("Rain").Source=null;
        if(settings||!motion||w.WindowState==WindowState.Minimized)return;
        if(current==0){
            Get<Image>("Rain").Source=rain.Frame();
#if !QA
            weather.Start();
#endif
        }
    }
    void ShowScene(int n,bool save){
        current=(n+images.Count)%images.Count;
        var art=Get<System.Windows.Shapes.Rectangle>("Art");
        art.Fill=new ImageBrush(images[current]){
            Stretch=Stretch.UniformToFill,
            AlignmentX=current==images.Count-1?AlignmentX.Right:AlignmentX.Center
        };
        Label("CameraNumber").Text="CAM 0"+(current+1);
        Label("CameraNumber").ToolTip=SceneTitle();
        for(int i=0;i<3;i++){
            var mark=Get<System.Windows.Shapes.Rectangle>("Mark"+i);
            mark.Visibility=i<images.Count?Visibility.Visible:Visibility.Collapsed;
            mark.Fill=new SolidColorBrush(i==current?Color.FromRgb(149,247,211):Color.FromRgb(96,124,126));
        }
        if(save&&motion){
            var fade=new System.Windows.Media.Animation.DoubleAnimation(.12,1.0,TimeSpan.FromMilliseconds(260));
            art.BeginAnimation(UIElement.OpacityProperty,fade);
        }
        Weather();
        if(save)Remember();
    }
    void SetupCamera(){
        using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("house")){
            var b=new BitmapImage();
            b.BeginInit();b.CacheOption=BitmapCacheOption.OnLoad;b.StreamSource=stream;b.EndInit();b.Freeze();
            images.Add(b);scenes.Add("Nhà trong sương");
        }
        BitmapSource steam=LibraryImage("library_hero.jpg");
        var logo=LibraryImage("logo.png");
#if QA
        if(Environment.GetEnvironmentVariable("PHASMO_TEST_FALLBACK")=="1"){steam=null;logo=null;}
#endif
        if(steam!=null){images.Add(steam);scenes.Add("Ảnh của Steam");}
        images.Add(Night.Art());scenes.Add("Rừng trăng");
        if(logo!=null){
            var title=Get<Image>("GameLogo");
            if(logo.PixelWidth!=640||logo.PixelHeight!=360){
                title.Width=375;title.Height=140;title.Margin=new Thickness(45,63,0,0);
            }
            title.Source=logo;title.Visibility=Visibility.Visible;
            Label("FallbackTitle").Visibility=Visibility.Collapsed;
        }
        int first=0;
#if !QA
        try{
            if(File.Exists(prefs)){
                var s=File.ReadAllLines(prefs);
                if(s.Length==2){
                    first=Math.Max(0,scenes.IndexOf(s[0]));
                    motion=s[1]=="1";
                }
            }
        }catch(IOException){}catch(UnauthorizedAccessException){}catch(System.Security.SecurityException){}
#endif
        Btn("Prev").Click+=(o,e)=>ShowScene(current-1,true);
        Btn("Next").Click+=(o,e)=>ShowScene(current+1,true);
        Btn("Effects").Click+=(o,e)=>{motion=!motion;Weather();Remember();};
        w.PreviewKeyDown+=(o,e)=>{
            if(settings)return;
            if(e.Key==System.Windows.Input.Key.Left||e.Key==System.Windows.Input.Key.Right){
                if(!e.IsRepeat)ShowScene(current+(e.Key==System.Windows.Input.Key.Left?-1:1),true);
                e.Handled=true;
            }
        };
        Action tick=()=>Label("Clock").Text=DateTime.Now.ToString("HH:mm:ss",System.Globalization.CultureInfo.InvariantCulture);
        tick();clock.Interval=TimeSpan.FromSeconds(1);clock.Tick+=(o,e)=>tick();
        weather.Interval=TimeSpan.FromMilliseconds(42);
        weather.Tick+=(o,e)=>Get<Image>("Rain").Source=rain.Frame();
        w.Closed+=(o,e)=>{clock.Stop();weather.Stop();};
        w.StateChanged+=(o,e)=>{if(w.WindowState==WindowState.Minimized)clock.Stop();else clock.Start();Weather();};
        clock.Start();
        ShowScene(first,false);
    }
}
sealed class RainLayer {
    readonly Random rnd=new Random(739630);
    readonly double[] x=new double[114], y=new double[114];
    readonly Pen[] pen=new Pen[3];
    readonly System.Diagnostics.Stopwatch watch=System.Diagnostics.Stopwatch.StartNew();
    double last;
    public RainLayer(){
        for(int i=0;i<x.Length;i++){x[i]=rnd.Next(970);y[i]=rnd.Next(400);}
        for(int i=0;i<3;i++){
            pen[i]=new Pen(new SolidColorBrush(Color.FromArgb((byte)(25+i*9),182,230,234)),.65+i*.15);pen[i].Freeze();
        }
    }
    public DrawingImage Frame(){
        double time=watch.Elapsed.TotalSeconds,dt=Math.Min(.07,time-last);last=time;
        var g=new DrawingGroup();
        using(var dc=g.Open()){
            dc.DrawRectangle(Brushes.Transparent,null,new Rect(0,0,960,380));
            dc.PushClip(new RectangleGeometry(new Rect(0,0,960,380)));
            for(int i=0;i<x.Length;i++){
                int j=i%3;
                double speed=188+103*j;
                x[i]-=speed*.14*dt;y[i]+=speed*dt;
                if(y[i]>398||x[i]<-3){x[i]=rnd.Next(1020);y[i]=-rnd.Next(16);}
                var len=5+4*j;
                dc.DrawLine(pen[j],new Point(x[i],y[i]),new Point(x[i]+len*.14,y[i]-len));
            }
            dc.Pop();
        }
        g.Freeze();
        var img=new DrawingImage(g);img.Freeze();return img;
    }
}
}
