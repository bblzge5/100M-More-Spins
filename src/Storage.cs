using System;
using System.Text;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Globalization;
using System.Collections.Generic;
using B=System.Numerics.BigInteger;

public static class Storage {
    public static string root=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"存档");
    public static string FilePath(string name){return Path.Combine(root,name+".star");}
    static string Encode(object x){
        if(x is B[])return string.Join(",",(B[])x);
        if(x is double)return ((double)x).ToString("R",CultureInfo.InvariantCulture);
        return x.ToString();
    }
    static string Sum(string body){
        using(var hash=SHA256.Create())return Convert.ToBase64String(hash.ComputeHash(Encoding.UTF8.GetBytes(body)));
    }
    public static string Pack(Save s){
        string body="STARSPIN 1\n";
        foreach(var f in typeof(Save).GetFields())body+=f.Name+"="+Encode(f.GetValue(s))+"\n";
        return body+Sum(body);
    }
    public static Save Parse(string raw){
        int pos=raw.LastIndexOf('\n');if(pos<0||!raw.StartsWith("STARSPIN 1\n"))throw new InvalidDataException();
        string body=raw.Substring(0,pos+1);
        if(Sum(body)!=raw.Substring(pos+1))throw new InvalidDataException();
        var pairs=body.Split('\n').Where(v=>v.Contains("=")).Select(v=>v.Split('=')).ToDictionary(a=>a[0],a=>a[1]);
        var s=new Save();
        foreach(var f in typeof(Save).GetFields()){
            if(f.Name=="breakthroughs"&&!pairs.ContainsKey(f.Name))continue;
            var type=f.FieldType;var val=pairs[f.Name];object o;
            if(type==typeof(B[])){
                B[] a=val.Split(',').Select(x=>B.Parse(x)).ToArray();
                if(f.Name=="up"&&a.Length==8)Array.Resize(ref a,9);
                if(a.Length!=((B[])f.GetValue(s)).Length||a.Any(x=>x<0))throw new InvalidDataException();o=a;
            }else if(type==typeof(B)){B n=B.Parse(val);if(n<0)throw new InvalidDataException();o=n;}
            else if(type==typeof(N))o=N.Read(val);
            else o=Convert.ChangeType(val,type,CultureInfo.InvariantCulture);
            if(o is double&&(double.IsNaN((double)o)||double.IsInfinity((double)o)))throw new InvalidDataException();
            f.SetValue(s,o);
        }
        if(s.title<0||s.title>=Game.titles.Length||s.skin<0||s.skin>3||s.level<1||s.spin<0||s.spin>1e9||s.turbo<0||s.turbo>9||s.energy<0||s.energy>100||s.utc<=0||s.utc>DateTime.MaxValue.Ticks)throw new InvalidDataException();
        return s;
    }
    public static void Write(Save s,string name){
        Directory.CreateDirectory(root);
        s.utc=DateTime.UtcNow.Ticks;
        string dst=FilePath(name),tmp=dst+".tmp";
        File.WriteAllText(tmp,Pack(s),new UTF8Encoding(false));
        Parse(File.ReadAllText(tmp));
        if(File.Exists(dst))File.Replace(tmp,dst,dst+".bak");else File.Move(tmp,dst);
    }
    public static Save Read(string path){return Parse(File.ReadAllText(path,Encoding.UTF8));}
    public static Game Resume(Save save){
        var g=new Game();g.s=save;
        double diff=Math.Max(0,(DateTime.UtcNow.Ticks-save.utc)/1e7);
        N income=g.Offline(diff);
        if(diff>15&&income>0){g.Say("离线收益  +"+income.F()+" 金币");g.toast=5;}
        return g;
    }
    public static Game Load(string key="progress"){
        string src=FilePath(key);
        if(!File.Exists(src)&&!File.Exists(src+".bak"))return new Game();
        try{return Resume(Read(src));}
        catch{
            Game g=Resume(Read(src+".bak"));
            if(File.Exists(src))File.Move(src,src+"."+DateTime.UtcNow.Ticks+".corrupt");
            g.Say("已从上一次自动备份恢复");return g;
        }
    }
}
