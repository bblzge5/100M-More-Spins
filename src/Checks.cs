using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Globalization;
using System.Threading;
class Checks {
 static void Assert(bool pass,string label){if(!pass)throw new Exception(label);Console.WriteLine("PASS "+label);}
 static void Shot(PanelArt ui,int p,string name){
    ui.page=p;
    using(var bmp=new Bitmap(540,960)){
        using(Graphics gr=Graphics.FromImage(bmp))ui.Paint(gr);
        if(name!="")bmp.Save("预览/"+name+".png",ImageFormat.Png);
    }
 }
 public static void Main(){
    Thread.CurrentThread.CurrentCulture=CultureInfo.InvariantCulture;
    var tap=new Game();
    tap.Kick(Game.TapForce,1);tap.Kick(Game.TapForce,1);
    Assert(tap.s.coins.Small==0&&tap.s.taps==1&&tap.Speed>60,"click adds RPM only and obeys hand rate");
    tap.Step(.3);Assert(tap.s.coins.Small==0,"partial turn before gate earns zero");
    tap.Step(.25);Assert(tap.strikes[0]==1&&tap.s.coins>=1,"gate crossing pays");
    tap.s.coins=5;tap.Buy(3,1);tap.s.spin=0;tap.Kick(Game.TapForce,1);
    Assert(tap.s.coins.Small==0&&tap.Speed>65&&tap.TapDelay<.2,"upgrade raises RPM not coins");
    Game motor=new Game();motor.U[5]=1;motor.Step(.05);
    Assert(motor.s.coins.Small==0,"motor pays nothing before gate");
    motor.Step(.95);Assert(motor.s.coins.Small==3,"motor earns exactly three crossings");
    Game testGate=new Game();testGate.s.phase=-5;
    testGate.Sweep(-5,5,5.0/360,1,true);testGate.Sweep(0,10,10.0/360,1,true);
    Assert(testGate.s.coins.Small==1,"gate at frame boundary counted once");
    testGate.Sweep(10,-20,20.0/360,1,true);
    Assert(testGate.s.coins.Small==2,"reverse crossing");
    testGate.U[0]=2;testGate.U[1]=7;testGate.Sweep(-10,720,2,1,true);
    Assert(Math.Abs(testGate.s.coins.Small-50)<1e-7,"multi-gate multi-revolution");
    motor=new Game();motor.U[5]=1;
    Assert(motor.Offline(.05).Small==0&&Math.Abs(motor.Offline(.95).Small-1.95)<1e-6,"offline gates only");
    var ui=new PanelArt{game=new Game(),time=3.8};
    var g=ui.game;Shot(ui,2,"01-起航");
    Assert(ui.Hit(new PointF(270,400))==20,"spin region");
    for(int i=0;i<8;i++){g.Kick(1,1);g.Step(.4);}
    Assert(g.s.total>=10,"starter coins");
    ui.Click(100);Assert(g.U[0]==1,"arm");ui.Click(30);ui.Click(44);
    Assert(g.s.skill[0]==1,"skill tree");Assert(!g.Open(6),"branch lock");
    g.Credit(25,0);g.Buy(8,1);g.Race();for(int i=0;i<48;i++){g.Kick(1,1);g.Step(.35);}
    Assert(g.s.arena>0&&g.Has(1)&&g.Has(4),"race and titles");
    g.s.up=new System.Numerics.BigInteger[]{2,3,7,12,5,5,1,0,10};
    g.Credit(746312,100);g.s.phase=-76;g.s.spin=4.4;g.s.energy=78;g.s.title=1;g.toast=g.pulse=0;g.race=0;
    Shot(ui,2,"02-疾旋");Shot(ui,3,"03-工坊");Shot(ui,1,"04-技能树");
    g.s.up[3]=25;g.s.energy=100;g.Boost();g.Step(.15);g.toast=0;
    Shot(ui,2,"05-涡轮");Shot(ui,5,"06-成就");
    for(int i=0;i<=10;i++)Shot(ui,i,"");
    g.s.utc=DateTime.UtcNow.AddHours(-2).Ticks;
    var test=Storage.Pack(g.s);
    Assert(Storage.Pack(Storage.Parse(test))==test,"round trip");
    var read=Storage.Resume(Storage.Parse(test));
    Assert(read.s.coins>g.s.coins&&read.s.turbo==0,"offline");
    bool bad=false;try{Storage.Parse(test+"x");}catch{bad=true;}
    Assert(bad,"corrupt detection");
    g.Credit(g.Need,0);ui.page=4;ui.Click(48);Assert(ui.page==9&&g.s.tier==0,"confirm before reset");
    g.Reset();Assert(g.s.coins<=0&&g.s.tier==1&&g.s.skill[0]==1&&g.Has(4),"reset retention");
    g.s.autoBuy=true;g.Kick(1,1);for(int i=0;i<100;i++)g.Step(.2);
    Assert(g.U[0]>0&&g.U[5]>0,"auto buy");
    Game lim=new Game(),lim2=new Game();
    lim.Kick(5,1);lim2.Kick(5,1);lim.Step(4);
    for(int i=0;i<480;i++)lim2.Step(1.0/120);
    Assert(Math.Abs(lim.s.turns.Small-lim2.s.turns.Small)<1e-6,"clamped integration");
    lim.Kick(12,1);lim.s.energy=100;lim.Boost();
    Assert(lim.Speed.Small<=240&&lim.AtLimit,"hard cap includes turbo");
    lim.s.coins=20;lim.Buy(8,1);Assert(lim.Limit.Small==360&&lim.Speed.Small<=360,"cap upgrade");
    lim.U[5]=200;lim.Offline(60);Assert(lim.s.turns.Small<380,"offline limit");
    Game a=new Game(),b=new Game();a.Kick(1,1);b.Kick(1,1);a.Step(3);
    for(int i=0;i<300;i++)b.Step(.01);
    Assert(Math.Abs(a.s.total.Small-b.s.total.Small)<.00001,"frame independence");
    Storage.root=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"test-data");
    ui.game=a;ui.Click(53);a.s.gems+=321;ui.page=10;ui.Click(54);Assert(ui.page==16,"second import warning");ui.Click(55);
    Assert(ui.game.s.gems!=a.s.gems&&Storage.Read(Storage.FilePath("before-import")).gems==a.s.gems,"transfer and backup");
    ui.SaveNow(false);
    File.WriteAllText(Storage.FilePath("progress"),"invalid");
    Assert(Storage.Load().s.taps==ui.s.taps,"automatic backup recovery");
    g.s.up[3]=12000;g.s.up[8]=5000;g.Step(.1);Assert(g.s.peak.e>308&&g.s.breakthroughs>300,"large RPM rewards");
    g.s.utc=DateTime.UtcNow.Ticks;
    Assert(Storage.Parse(Storage.Pack(g.s)).peak.e==g.s.peak.e,"large save round trip");
    ui.game=g;Shot(ui,2,"");Shot(ui,3,"");
    using(var icon=new Bitmap(64,64)){
        using(var gr=Graphics.FromImage(icon)){
            ui.g=gr;gr.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            ui.Orb(32,32,31,PanelArt.violet,PanelArt.dark);
            ui.Icon(8,32,32,26,PanelArt.cyan);ui.Disc(32,32,7,PanelArt.gold);ui.Icon(2,32,32,6,PanelArt.dark);
        }
        using(var ms=new MemoryStream()){
            icon.Save(ms,ImageFormat.Png);using(var wr=new BinaryWriter(File.Create("源码/star.ico"))){
                wr.Write(new byte[]{0,0,1,0,1,0,64,64,0,0,1,0,32,0});wr.Write((int)ms.Length);wr.Write(22);wr.Write(ms.ToArray());
            }
        }
    }
 }
}
