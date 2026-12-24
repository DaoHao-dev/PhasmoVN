using System;
using System.IO;
namespace PhasmoVN {
static class Ui {
    internal static bool Vietnamese;
    internal static string Text(string vi,string en){return Vietnamese?vi:en;}
}
partial class Launcher {
    static string LanguageFile {get{return Path.Combine(Path.GetDirectoryName(prefs),"language.txt");}}
    void LoadLanguage(){
#if !QA
        try{Ui.Vietnamese=File.Exists(LanguageFile)&&File.ReadAllText(LanguageFile).Trim()=="vi";}
        catch(IOException){}catch(UnauthorizedAccessException){}catch(System.Security.SecurityException){}
#endif
        Translate();
        Btn("Language").Click+=(o,e)=>{
            if(busy)return;
            Ui.Vietnamese=!Ui.Vietnamese;
            Translate();
            Display();
            Weather();
            Label("CameraNumber").ToolTip=SceneTitle();
#if !QA
            try{
                Directory.CreateDirectory(Path.GetDirectoryName(LanguageFile));
                File.WriteAllText(LanguageFile,Ui.Vietnamese?"vi":"en");
            }catch(IOException){}catch(UnauthorizedAccessException){}catch(System.Security.SecurityException){}
#endif
        };
    }
    string SceneTitle(){
        return Ui.Vietnamese?scenes[current]:current==0?"House in the mist":current==images.Count-1?"Moonlit forest":"Steam artwork";
    }
    void Translate(){
        w.Resources["TitleName"]=Ui.Text("Phasmophobia • Việt hóa","Phasmophobia • Vietnamese translation");
        w.Resources["PlayName"]=Ui.Text("Chơi qua Steam","Play on Steam");
        w.Resources["SettingsName"]=Ui.Text("Cài đặt","Settings");
        w.Resources["SettingsHint"]=Ui.Text("Cài đặt Việt hóa và thư mục game","Translation and game folder");
        w.Resources["PrevHint"]=Ui.Text("Ảnh trước (←)","Previous scene (←)");
        w.Resources["NextHint"]=Ui.Text("Ảnh tiếp theo (→)","Next scene (→)");
        w.Resources["PrevName"]=Ui.Text("Ảnh trước","Previous scene");
        w.Resources["NextName"]=Ui.Text("Ảnh tiếp theo","Next scene");
        w.Resources["BackHint"]=Ui.Text("Quay lại (Esc)","Back (Esc)");
        w.Resources["BackName"]=Ui.Text("Quay lại","Back");
        w.Resources["CheckName"]=Ui.Text("Đang kiểm tra tệp game…","Checking game files…");
        w.Resources["FindHint"]=Ui.Text("Đang tìm thư mục Steam.","Looking for the Steam folder.");
        w.Resources["ApplyName"]=Ui.Text("Cài bản có dấu","Install with accents");
        w.Resources["PlainName"]=Ui.Text("Dùng bản không dấu","No accents");
        w.Resources["PlainHint"]=Ui.Text("Chọn bản không dấu nếu phông chữ trong game bị lỗi.","Use this if Vietnamese characters appear broken.");
        w.Resources["RestoreHint"]=Ui.Text("Khôi phục tệp game gốc","Restore the original game file");
        w.Resources["RestoreName"]=Ui.Text("Khôi phục bản gốc","Restore original");
        w.Resources["FolderName"]=Ui.Text("Thư mục game","Game folder");
        w.Resources["BrowseName"]=Ui.Text("Chọn thư mục","Browse");
        w.Resources["RefreshName"]=Ui.Text("Kiểm tra lại","Check again");
        w.Resources["WarningText"]=Ui.Text("Sửa tệp game có thể khiến bạn bị cấm chơi mạng. Hãy khôi phục bản gốc trước khi chơi mạng.","Modifying game files can result in a multiplayer ban. Restore the original file before playing online.");
        w.Resources["EffectsHint"]=Ui.Text("Tắt hiệu ứng","Disable effects");
        w.Resources["EffectsName"]=Ui.Text("Bật hoặc tắt hiệu ứng","Toggle effects");
        w.Resources["MinName"]=Ui.Text("Thu nhỏ","Minimize");
        w.Resources["CloseName"]=Ui.Text("Đóng","Close");
        w.Resources["PolicyName"]=Ui.Text("Quy tắc Kinetic  ↗","Kinetic rules  ↗");
        w.Resources["LanguageName"]=Ui.Text("English","Tiếng Việt");
        w.Resources["LanguageHint"]=Ui.Text("Switch launcher to English","Chuyển launcher sang tiếng Việt");
    }
}
}
