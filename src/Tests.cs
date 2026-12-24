using System;
using System.IO;
namespace PhasmoVN {
static class Tests {
 internal static bool ForceWrite;
 static void Must(bool ok){if(!ok)throw new Exception("Test failed");}
 internal static int Do(string[] args){
    string g=Game.Locate();
    Console.WriteLine(g);
    Must(!String.IsNullOrEmpty(g));
    if(args[0]=="check"){Console.WriteLine(Game.Check(g));return 0;}
    ForceWrite=args[0]=="write";
    string p=Path.GetFullPath("work/test-"+Guid.NewGuid().ToString("N"));
    string file=Game.Asset(p);
    Directory.CreateDirectory(Path.GetDirectoryName(file));
    File.WriteAllBytes(Path.Combine(p,"Phasmophobia.exe"),new byte[0]);
    File.Copy(Game.Check(g)==Mode.Original?Game.Asset(g):Game.Backup(g),file);
    foreach(var m in new[]{Mode.Viet,Mode.Hand,Mode.Viet,Mode.Plain,Mode.Original}){
        Game.Change(p,m,Console.WriteLine);Must(Game.Check(p)==m);
        Console.WriteLine(m+" "+Game.Hash(file));
        if(m==Mode.Hand && args[0]=="fonttest"){
            File.Copy(file,"work/hand-test.assets",true);
        }
        if(m==Mode.Viet){
            using(var stream=File.OpenRead(file)){
                stream.Seek(832704592,SeekOrigin.Begin);
                var b=new BinaryReader(stream);File.WriteAllBytes("work/test.csv",b.ReadBytes(b.ReadInt32()));
            }
        }
    }
    Must(Game.Hash(file)==Game.Hash(Game.Backup(p)));
    File.WriteAllText(file,"unknown build");
    try{Game.Change(p,Mode.Viet,Console.WriteLine);Must(false);}catch(IOException){}
    Must(File.ReadAllText(file)=="unknown build");
    File.Delete(file);File.Delete(Game.Backup(p));File.Delete(Path.Combine(p,"Phasmophobia.exe"));
    Directory.Delete(Path.GetDirectoryName(Game.Backup(p)));Directory.Delete(Path.Combine(p,"PhasmoVN_Backup"));Directory.Delete(Path.GetDirectoryName(file));Directory.Delete(p);
    Console.WriteLine("OK");return 0;
 }
}
}
