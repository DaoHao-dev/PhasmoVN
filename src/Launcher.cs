using System;
using System.IO;
using System.Diagnostics;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Markup;
using System.Windows.Input;
using System.Windows.Shapes;
namespace PhasmoVN {
partial class Launcher {
    Window w;
    string folder="";
    Mode mode=Mode.Missing;
    bool busy;
    ToolTip handPreview;
    T Get<T>(string id){return (T)w.FindName(id);}
    Button Btn(string name){return Get<Button>(name);}
    TextBlock Label(string name){return Get<TextBlock>(name);}
    void Error(Exception ex){MessageBox.Show(w,ex.Message,"Phasmo VN",MessageBoxButton.OK,MessageBoxImage.Warning);}
    void Open(string uri){try{Process.Start(new ProcessStartInfo(uri){UseShellExecute=true});}catch(Exception e){Error(e);}}
    void Controls(){
        bool patched=mode==Mode.Viet||mode==Mode.Plain||mode==Mode.Hand;
        bool known=mode==Mode.Original||patched;
        Btn("Hand").Visibility=known?Visibility.Visible:Visibility.Collapsed;
        Btn("Hand").Content=mode==Mode.Hand?"Dùng phông cũ":"Sổ Tay Việt";
        Btn("Hand").ToolTip=mode==Mode.Hand?(object)"Gỡ phông Sổ Tay Việt và giữ bản dịch có dấu.":handPreview;
        Btn("Hand").IsEnabled=!busy&&known;
        Btn("Apply").Visibility=(mode==Mode.Viet||mode==Mode.Hand)?Visibility.Collapsed:Visibility.Visible;
        Btn("Plain").Visibility=mode==Mode.Plain?Visibility.Collapsed:Visibility.Visible;
        Btn("Restore").Visibility=patched?Visibility.Visible:Visibility.Collapsed;
        Btn("Apply").Content="Có dấu · phông cũ";
        Btn("Apply").Background=Btn("Plain").Background;
        Btn("Apply").BorderBrush=Btn("Plain").BorderBrush;
        Btn("Apply").Foreground=Btn("Plain").Foreground;
        Btn("Plain").Content="Không dấu";
        Btn("Apply").Margin=new Thickness(0,0,patched?0:9,0);
        Btn("Apply").IsEnabled=Btn("Plain").IsEnabled=!busy&&known;
        Btn("Restore").IsEnabled=!busy&&patched&&File.Exists(Game.Backup(folder));
        Btn("Play").IsEnabled=!busy;
        Btn("Browse").IsEnabled=Btn("Refresh").IsEnabled=Btn("Close").IsEnabled=!busy;
    }
    void Display(){
        bool patched=mode==Mode.Viet||mode==Mode.Plain||mode==Mode.Hand;
        bool backed=File.Exists(Game.Backup(folder));

        Label("Folder").Text=String.IsNullOrEmpty(folder)?"Chọn thư mục chứa Phasmophobia.exe":folder;
        Label("Folder").ToolTip=folder;
        Label("Status").Text=mode==Mode.Missing?"Chưa tìm thấy Phasmophobia":mode==Mode.Unknown?"Tệp game không tương thích":mode==Mode.Original?"Đang dùng bản gốc":mode==Mode.Hand?"Tiếng Việt · Sổ Tay Việt":mode==Mode.Viet?"Tiếng Việt có dấu":"Tiếng Việt không dấu";
        Label("Hint").Text=mode==Mode.Missing?"Chọn Phasmophobia.exe trong thư mục game.":mode==Mode.Unknown?"Chỉ hỗ trợ bản Steam 27442193. Tệp được giữ nguyên.":patched?
            (backed?(mode==Mode.Viet?"Chữ bị lỗi dấu? Chọn Sổ Tay Việt để bổ sung nét chữ.":"Chọn English trong game để hiển thị tiếng Việt."):"Thiếu bản sao lưu. Dùng chức năng xác minh tệp của Steam để khôi phục."):"Tệp gốc sẽ được sao lưu trước khi cài tiếng Việt.";
        Label("Backup").Text=backed?"✓  Đã sao lưu":mode==Mode.Original?"Cần khoảng 1,8 GB trống":"";
        Label("Backup").ToolTip=backed?Game.Backup(folder):null;
        Get<Ellipse>("Dot").Fill=new SolidColorBrush((Color)ColorConverter.ConvertFromString(patched&&backed?"#96E6C3":"#ECC186"));
        Controls();
    }
    async Task Run(Mode? change){
        if(busy)return;
        busy=true;Btn("Back").IsEnabled=!change.HasValue;Controls();
        Label("Status").Text="Đang kiểm tra tệp game…";
        Label("Hint").Text="Vui lòng giữ game đóng trong lúc xử lý.";
        try{
            if(change.HasValue){
                await Task.Run(()=>Game.Change(folder,change.Value,s=>w.Dispatcher.Invoke(new Action(()=>Label("Status").Text=s))));
                mode=change.Value;
            }else mode=await Task.Run(()=>Game.Check(folder));
        }catch(Exception ex){
            mode=Mode.Unknown;
            try{mode=Game.Check(folder);}catch{}
            Error(ex);
        }finally{busy=false;Btn("Back").IsEnabled=true;Display();}
    }
    static BitmapSource LibraryImage(string name){
        string standard=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),"Steam");
        string custom=null;
        try{custom=Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam","SteamPath",null) as string;}
        catch(System.Security.SecurityException){}catch(UnauthorizedAccessException){}catch(IOException){}
        foreach(string root in new[]{custom,standard}){
            if(String.IsNullOrWhiteSpace(root))continue;
            try{
                var cache=new DirectoryInfo(System.IO.Path.Combine(root,@"appcache\librarycache\739630"));
                if(!cache.Exists)continue;
                FileInfo[] matches=cache.GetFiles(name,SearchOption.AllDirectories);
                Array.Sort(matches,(a,b)=>b.LastWriteTimeUtc.CompareTo(a.LastWriteTimeUtc));
                foreach(FileInfo file in matches){
                    if(file.Length==0||file.Length>16000000)continue;
                    try{
                        using(var input=file.Open(FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete)){
                            var img=new BitmapImage();
                            img.BeginInit();img.CacheOption=BitmapCacheOption.OnLoad;
                            img.StreamSource=input;img.EndInit();img.Freeze();
                            return img;
                        }
                    }catch(Exception){continue;}
                }
            }catch(Exception){continue;}
        }
        return null;
    }
    async Task ConfirmMode(Mode target){
        if(busy||target==mode)return;
        string question=target==Mode.Hand?"Dùng Sổ Tay Việt cho chữ viết tay bị thiếu dấu trong bản dịch? Phông này chỉ được thêm vào tệp game, không cài vào Windows.":
            target==Mode.Viet&&mode==Mode.Hand?"Gỡ Sổ Tay Việt và giữ bản dịch có dấu với phông cũ?":
            "Cài tiếng Việt "+(target==Mode.Viet?"có dấu với phông cũ":"không dấu")+" vào mục English?";
        if(MessageBox.Show(w,question+"\n\nKinetic Games có thể cấm chơi mạng nếu bạn sửa tệp game. Bản gốc được lưu tại\n\n"+Game.Backup(folder),"Cài tiếng Việt",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)==MessageBoxResult.Yes)
            await Run(target);
    }
    bool settings;
    void ShowSettings(bool open){
        settings=open;
        Get<Grid>("Cover").Visibility=Btn("Effects").Visibility=open?Visibility.Collapsed:Visibility.Visible;
        Get<Grid>("SettingsPage").Visibility=open?Visibility.Visible:Visibility.Collapsed;
        if(open)Get<Rectangle>("Banner").Fill=Get<Rectangle>("Art").Fill;
        Btn(open?"Back":"Settings").Focus();
        Weather();
    }
    void Init(){
        using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("ui"))w=(Window)XamlReader.Load(stream);
        double scale=Math.Min(1.0,Math.Min((SystemParameters.WorkArea.Width-16)/962.0,(SystemParameters.WorkArea.Height-16)/382.0));
        w.Width=Math.Ceiling(962*scale);w.Height=Math.Ceiling(382*scale);
        SetupCamera();
        Btn("Settings").Click+=(o,e)=>ShowSettings(true);
        Btn("Back").Click+=(o,e)=>ShowSettings(false);
        w.PreviewKeyDown+=(o,e)=>{
            if(settings && e.Key==Key.Escape){
                if(Btn("Back").IsEnabled)ShowSettings(false);
                e.Handled=true;
            }
        };
        foreach(string panel in new[]{"Cover","SettingsHeader"})
            Get<Grid>(panel).MouseLeftButtonDown+=(o,e)=>{if(e.ButtonState==MouseButtonState.Pressed)w.DragMove();};
        Btn("Min").Click+=(o,e)=>w.WindowState=WindowState.Minimized;
        Btn("Close").Click+=(o,e)=>w.Close();
        w.Closing+=(o,e)=>{e.Cancel=busy;};

        Btn("Refresh").Click+=async(o,e)=>{if(!Game.Exists(folder))folder=Game.Locate();await Run(null);};
        Btn("Browse").Click+=async(o,e)=>{
            var dlg=new Microsoft.Win32.OpenFileDialog{Title="Chọn Phasmophobia.exe trong thư mục game",Filter="Phasmophobia|Phasmophobia.exe",FileName="Phasmophobia.exe",InitialDirectory=folder};
            if(dlg.ShowDialog(w)!=true)return;
            var dir=System.IO.Path.GetDirectoryName(dlg.FileName);
            if(!Game.Exists(dir)){Error(new IOException("Không tìm thấy tệp Phasmophobia_Data\\resources.assets."));return;}
            folder=dir;await Run(null);
        };
        Btn("Hand").Click+=async(o,e)=>await ConfirmMode(mode==Mode.Hand?Mode.Viet:Mode.Hand);
        using(var resource=Assembly.GetExecutingAssembly().GetManifestResourceStream("specimen")){
            var image=new BitmapImage();
            image.BeginInit();image.CacheOption=BitmapCacheOption.OnLoad;image.StreamSource=resource;image.EndInit();image.Freeze();
            handPreview=new ToolTip{Content=new Image{Source=image,Width=478},Padding=new Thickness(0),BorderBrush=Brushes.Teal,Background=Brushes.Black};
        }
        Btn("Apply").Click+=async(o,e)=>await ConfirmMode(Mode.Viet);
        Btn("Plain").Click+=async(o,e)=>await ConfirmMode(Mode.Plain);
        Btn("Restore").Click+=async(o,e)=>await Run(Mode.Original);
        Btn("Play").Click+=(o,e)=>Open("steam://rungameid/739630");
        Get<Hyperlink>("Policy").Click+=(o,e)=>Open("https://www.kineticgames.co.uk/code-of-conduct");
        folder=Game.Locate();
        Controls();
    }
    [STAThread] static int Main(string[] args){
        try{
#if QA
            if(args.Length!=0 && args[0]!="preview")return Tests.Do(args);
#endif
            var app=new Application();
            var x=new Launcher();
            x.Init();
#if QA
            if(args.Length<2)x.mode=Game.Check(x.folder);
            if(args.Length>1 && args[1]=="test"){
                x.Display();
                int n=x.images.Count;
                bool initial=x.motion;
                Action<string> click=id=>x.Btn(id).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                if(x.Get<Grid>("SettingsPage").Visibility!=Visibility.Collapsed)throw new Exception("Home");
                click("Settings");
                if(!x.settings||x.Get<Grid>("SettingsPage").Visibility!=Visibility.Visible||
                    x.Get<Grid>("Cover").Visibility!=Visibility.Collapsed||x.Get<Image>("Rain").Source!=null)throw new Exception("Settings");
                click("Back");
                if(x.settings||x.Get<Grid>("Cover").Visibility!=Visibility.Visible||
                    x.Btn("Effects").Visibility!=Visibility.Visible)throw new Exception("Back");
                click("Prev");if(x.current!=n-1)throw new Exception("Prev");
                click("Next");if(x.current!=0)throw new Exception("Next");
                click("Effects");if(initial==x.motion)throw new Exception("Effects");
                click("Effects");
                foreach(Mode state in Enum.GetValues(typeof(Mode))){
                    x.mode=state;x.Display();
                    bool original=state==Mode.Original;
                    bool vn=state==Mode.Viet;
                    bool plain=state==Mode.Plain;
                    bool hand=state==Mode.Hand;
                    Func<string,bool> active=id=>x.Btn(id).IsEnabled&&x.Btn(id).Visibility==Visibility.Visible;
                    if(active("Hand")!=(original||plain||vn||hand)||active("Apply")!=(original||plain)||active("Plain")!=(original||vn||hand)||
                       active("Restore")!=((vn||plain||hand)&&File.Exists(Game.Backup(x.folder))))throw new Exception("Mode "+state);
                    x.busy=true;x.Controls();
                    foreach(string id in new[]{"Hand","Apply","Plain","Play","Restore","Browse","Refresh","Close"})
                        if(active(id))throw new Exception("Busy "+id);
                    x.busy=false;
                }
                Console.WriteLine("Navigation, effects, mode and busy states passed.");return 0;
            }
            if(args.Length>1)x.mode=(Mode)Enum.Parse(typeof(Mode),args[1]);
            if(x.mode==Mode.Missing)x.folder="";
            x.Display();
            if(args.Length>2)x.ShowScene(Int32.Parse(args[2]),false);
            if(Array.IndexOf(args,"settings")>=0)x.ShowSettings(true);
            if(Array.IndexOf(args,"toggle")>=0)x.Btn("Effects").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            var preview=(Border)x.w.Content;x.w.Content=null;preview.Resources=x.w.Resources;
            TextElement.SetFontFamily(preview,x.w.FontFamily);TextElement.SetForeground(preview,x.w.Foreground);preview.Background=x.w.Background;
            preview.Measure(new Size(962,382));preview.Arrange(new Rect(0,0,962,382));preview.UpdateLayout();
            Night.Save(Night.Render(preview,962,382),"work/preview.png");
            Console.WriteLine("{0} CAM {1} / {2}  {3}",x.mode,x.current+1,x.images.Count,x.Label("Status").Text);
            return 0;
#else
            x.w.Loaded+=async(o,e)=>await x.Run(null);
            return app.Run(x.w);
#endif
        }catch(Exception e){
#if QA
            Console.WriteLine(e);
#else
            MessageBox.Show(e.Message,"Phasmo VN");
#endif
            return 1;
        }
    }
}
}
