using System;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Reflection;
using System.Diagnostics;
using System.Collections.Generic;
using Microsoft.Win32;

namespace PhasmoVN {
internal enum Mode { Original, Viet, Plain, Hand, Unknown, Missing }
internal static class Game {
    const string Original = "F123A6D2B41D36D3D5E53DFC41D35119C0F9141A89341074C602C6266C92F954";
    const string Rel = @"Phasmophobia_Data\resources.assets";
    static readonly string VN = Target("vn"), Plain = Target("ascii"), Hand = Target("hand");
    internal static string Asset(string folder){return Path.Combine(folder,Rel);}
    internal static string Backup(string folder){return Path.Combine(folder,@"PhasmoVN_Backup\27442193\resources.assets.bak");}
    static string Hex(byte[] b){return BitConverter.ToString(b).Replace("-","");}
    static BinaryReader Data(string id){
        return new BinaryReader(new GZipStream(Assembly.GetExecutingAssembly().GetManifestResourceStream(id),CompressionMode.Decompress));
    }
    static string Target(string id){using(var r=Data(id))return Hex(r.ReadBytes(32));}
    internal static string Hash(string path){
        using(var sha=SHA256.Create())
        using(var input=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read,1024*1024,FileOptions.SequentialScan))
            return Hex(sha.ComputeHash(input));
    }
    internal static bool Exists(string p){
        return !String.IsNullOrWhiteSpace(p) && File.Exists(Path.Combine(p,"Phasmophobia.exe")) && File.Exists(Asset(p));
    }
    internal static string Locate(){
        var dirs=new List<string>();
        dirs.Add(@"D:\SteamLibrary");
        dirs.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),"Steam"));
        try{
            string steam=Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam","SteamPath",null) as string;
            if(!string.IsNullOrWhiteSpace(steam))dirs.Add(steam);
            foreach(string root in dirs.ToArray()){
                string vdf=Path.Combine(root,@"steamapps\libraryfolders.vdf");
                if(File.Exists(vdf))foreach(Match m in Regex.Matches(File.ReadAllText(vdf),"\"path\"\\s+\"([^\"]+)\""))
                    dirs.Add(m.Groups[1].Value.Replace(@"\\",@"\"));
            }
        }catch(IOException){}catch(UnauthorizedAccessException){}catch(System.Security.SecurityException){}
        foreach(var drive in DriveInfo.GetDrives())if(drive.DriveType==DriveType.Fixed)dirs.Add(Path.Combine(drive.Name,"SteamLibrary"));
        foreach(string root in dirs){
            string p=Path.GetFullPath(Path.Combine(root,@"steamapps\common\Phasmophobia"));
            if(Exists(p))return p;
        }
        return "";
    }
    static Mode FromHash(string h){
        return h==Original?Mode.Original:h==VN?Mode.Viet:h==Plain?Mode.Plain:h==Hand?Mode.Hand:Mode.Unknown;
    }
    internal static Mode Check(string p){return Exists(p)?FromHash(Hash(Asset(p))):Mode.Missing;}
    static void CheckClosed(){
        foreach(var proc in Process.GetProcessesByName("Phasmophobia")){
            proc.Dispose(); throw new IOException("Hãy đóng Phasmophobia trước khi thay đổi ngôn ngữ.");
        }
    }
    static void Copy(Stream input,Stream output,byte[] buffer,long count){
        if(count<0)throw new InvalidDataException();
        while(count>0){
            int n=input.Read(buffer,0,(int)Math.Min(buffer.Length,count));
            if(n==0)throw new EndOfStreamException();
            output.Write(buffer,0,n);count-=n;
        }
    }
    static void Write(string source,string temp,Mode mode){
        using(var input=new FileStream(source,FileMode.Open,FileAccess.Read,FileShare.Read,1048576,FileOptions.SequentialScan))
        using(var output=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None,1048576,FileOptions.SequentialScan)){
            byte[] buffer=new byte[1048576];
            if(mode!=Mode.Original)using(var r=Data(mode==Mode.Hand?"hand":mode==Mode.Viet?"vn":"ascii")){
                r.ReadBytes(32);
                int total=r.ReadInt32();
                for(int i=0;i<total;i++){
                    int at=r.ReadInt32(),del=r.ReadInt32(),len=r.ReadInt32();
                    Copy(input,output,buffer,at-input.Position);
                    if(del<0 || len<0 || len>1048576)throw new InvalidDataException();
                    // Sequential read keeps small edits in the stream's read-ahead buffer.
                    while(del>0){
                        int n=input.Read(buffer,0,Math.Min(del,buffer.Length));
                        if(n==0)throw new EndOfStreamException();del-=n;
                    }
                    byte[] insert=r.ReadBytes(len);
                    if(insert.Length!=len)throw new EndOfStreamException();
                    output.Write(insert,0,len);
                }
            }
            Copy(input,output,buffer,input.Length-input.Position);output.Flush(true);
        }
    }
    internal static void Change(string folder, Mode requested, Action<string> progress){
        if(requested!=Mode.Viet && requested!=Mode.Plain && requested!=Mode.Hand && requested!=Mode.Original)throw new ArgumentException();
        using(var gate=new System.Threading.Mutex(false,@"Local\PhasmoVN27442193")){
            try{if(!gate.WaitOne(0))throw new IOException("Một launcher khác đang xử lý tệp.");}
            catch(System.Threading.AbandonedMutexException){}
            try{ChangeLocked(folder,requested,progress);}finally{gate.ReleaseMutex();}
        }
    }
    static void ChangeLocked(string folder,Mode requested,Action<string> progress){
        CheckClosed();
        progress("Đang đối chiếu tệp game…");
        Mode now=Check(folder);
        if(now==Mode.Missing||now==Mode.Unknown)throw new IOException("Tệp game không khớp bản Steam 27442193. Đã dừng để tránh ghi đè.");
        if(now==requested)return;
        string path=Asset(folder),backup=Backup(folder);
        string tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try{
            if(!File.Exists(backup)){
                if(now!=Mode.Original)throw new IOException("Thiếu bản sao lưu. Hãy dùng Steam để xác minh tệp game.");
                progress("Đang tạo bản sao lưu…");
                Directory.CreateDirectory(Path.GetDirectoryName(backup));
                Write(path,tmp,Mode.Original);
                if(Hash(tmp)!=Original)throw new IOException("Bản sao lưu không khớp.");
                File.Move(tmp,backup);
            }
            progress("Đang kiểm tra bản sao lưu…");
            if(Hash(backup)!=Original)throw new IOException("Bản sao lưu không đúng. Hãy xác minh tệp game qua Steam.");
            progress(requested==Mode.Original?"Đang khôi phục bản gốc…":requested==Mode.Hand?"Đang thêm phông Sổ Tay Việt…":"Đang tạo tệp ngôn ngữ…");
            Write(backup,tmp,requested);
            progress("Đang kiểm tra trước khi thay tệp…");
            if(FromHash(Hash(tmp))!=requested)throw new IOException("Tệp mới không khớp. Game vẫn được giữ nguyên.");
            if(Check(folder)!=now)throw new IOException("Tệp game vừa thay đổi. Hãy chờ Steam cập nhật xong.");
            CheckClosed();
            try{
#if QA
                if(Tests.ForceWrite)throw new UnauthorizedAccessException();
#endif
                File.Replace(tmp,path,null);
            }catch(UnauthorizedAccessException){
                // Some Steam libraries grant Write but not Delete. Keep the file's ACL.
                progress("Đang ghi tệp, vui lòng không tắt máy…");
                using(var dest=new FileStream(path,FileMode.Open,FileAccess.ReadWrite,FileShare.None,1048576)){
                    using(var sha=SHA256.Create())
                        if(FromHash(Hex(sha.ComputeHash(dest)))!=now)throw new IOException("Tệp game đã thay đổi.");
                    CheckClosed();
                    try{Overwrite(dest,tmp,requested);}
                    catch(Exception){
                        progress("Lỗi ghi tệp, đang trả lại bản gốc…");
                        Overwrite(dest,backup,Mode.Original);
                        throw new IOException("Ghi không thành công. Đã trả lại bản gốc.");
                    }
                }
            }
            progress("Đang xác minh kết quả…");
            if(Check(folder)!=requested)throw new IOException("Xác minh thất bại. Hãy kiểm tra tệp bằng Steam.");
        }finally{if(File.Exists(tmp))File.Delete(tmp);}
    }
    static void Overwrite(FileStream dest,string source,Mode expected){
        using(var input=File.OpenRead(source)){
            dest.Position=0;
            input.CopyTo(dest,1048576);
            dest.SetLength(input.Length);
            dest.Flush(true);
        }
        dest.Position=0;
        using(var sha=SHA256.Create())
            if(FromHash(Hex(sha.ComputeHash(dest)))!=expected)throw new IOException("Sai dữ liệu sau khi ghi.");
    }
}
}
