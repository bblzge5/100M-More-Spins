using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Diagnostics;
using System.Threading;
using System.Runtime.InteropServices;
using System.Globalization;
using B=System.Numerics.BigInteger;

partial class PanelArt {
    public void Click(int id){
        if(id<0)return;
        if(page==17){OptionClick(id);return;}
        if(InMenu){MenuClick(id);return;}
        if(id>=600&&id!=602&&id!=607)return;
        if(id==607){if(page==7&&SaveNow(false)){RefreshSlots();copyMode=true;page=12;}return;}
        if(id==602){if(SaveNow(false))Home();return;}
        if(id<=10){page=id;game.toast=0;return;}
        if(id>=100&&id<109){game.Buy(id-100,1);return;}
        if(id>=110&&id<119){game.Buy(id-110,mode);return;}
        if(id>=200&&id<209){selected=id-200;return;}
        if(id>=301&&id<=312){
            if(game.Has(id-300)){s.title=id-300;game.Say("已佩戴「"+Game.titles[s.title]+"」");}
            else game.Say(Game.goals[id-301]);return;
        }
        if(id>=320&&id<=323){
            if(Unlocked(id-320)){s.skin=id-320;game.Say("外观已装配");}
            else game.Say("达成下方条件即可解锁");return;
        }
        switch(id){
            case 21:game.Buy(0,1);break;
            case 30:game.Claim();break;
            case 31:game.Boost();break;
            case 40:mode=1;break;
            case 41:mode=10;break;
            case 42:mode=0;break;
            case 43:if(s.tier>0)s.autoBuy=!s.autoBuy;else game.Say("首次重生后可自动购买工坊升级");break;
            case 44:game.Learn(selected);break;
            case 45:tab=0;break;
            case 46:tab=1;break;
            case 47:s.title=0;game.Say("已佩戴初始称号");break;
            case 48:if(s.run>=game.Need)page=9;else game.Say("本轮再赚 "+(game.Need-s.run).F()+" 金币");break;
            case 49:if(page==9){game.Reset();page=2;SaveNow(false);}break;
            case 50:game.Race();page=2;break;
            case 51:optionsFromGame=true;page=17;break;
            case 52:SaveNow(true);break;
            case 53:try{Storage.Write(s,"transfer");game.Say("已导出至 存档 / transfer.star");}catch{game.Say("导出失败，请检查文件权限");}break;
            case 54:if(page!=10)return;page=16;return;
            case 55:if(page!=16)return;
                try{
                    Game other=Storage.Resume(Storage.Read(Storage.FilePath("transfer")));
                    Backup(Active);Storage.Write(s,slot==1?"before-import":"before-import"+slot);if(L.configured)other.s.low=L.light;Storage.Write(other.s,Active);game=other;page=2;game.Say("存档已恢复");
                }catch{page=7;game.Say("恢复失败，请检查 transfer.star 和目录权限");}
                break;
        }
    }
    public bool SaveNow(bool feedback){
        try{if(InMenu)return true;Storage.Write(s,Active);if(feedback)game.Say("已保存到本地");return true;}
        catch{game.Say("保存失败，请确认游戏目录可写");return false;}
    }
}
class StarWindow : Form {
    PanelArt art=new PanelArt();
    Stopwatch watch=Stopwatch.StartNew();
    Gpu gpu;
    [DllImport("winmm.dll")]static extern uint timeBeginPeriod(uint ms);
    [DllImport("winmm.dll")]static extern uint timeEndPeriod(uint ms);
    [DllImport("user32.dll")]static extern bool PeekMessage(IntPtr m,IntPtr w,uint a,uint b,uint remove);
    IntPtr msg=Marshal.AllocHGlobal(96);
    bool probe,closed,demo;
    int sample;
    double cycle;
    static readonly string[] scenes={"轻拨","流光","烈焰","蓝电","音爆","星裂","日冕"};
    void Preview(int offset){
        sample=(sample+offset+scenes.Length)%scenes.Length;
        int[] levels={2,5,7,10,12,16,19};
        int[] power={0,6,15,24,32,36,65};
        int[] doors={1,2,4,6,8,8,12};
        var g=new Game();var s=g.s;
        s.level=levels[sample];s.total=Game.LevelNeed(s.level-1);s.coins=s.total;
        s.up[0]=sample==0?1:sample==6?5:2;s.up[1]=doors[sample]-1;
        s.up[3]=power[sample];s.up[5]=1;s.up[8]=sample==2?5:sample==0?0:30;
        s.taps=30;art.game=g;art.page=2;cycle=watch.Elapsed.TotalSeconds+5;
        if(gpu!=null)gpu.dirty=true;
    }
    double nextFrame,block;
    double[] timings=new double[2048];
    double previous;
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode)]static extern IntPtr CreateWaitableTimerEx(IntPtr attr,string name,uint flags,uint access);
    [DllImport("kernel32.dll")]static extern bool SetWaitableTimer(IntPtr handle,ref long due,int period,IntPtr cb,IntPtr arg,bool resume);
    [DllImport("kernel32.dll")]static extern uint WaitForSingleObject(IntPtr handle,uint ms);
    [DllImport("kernel32.dll")]static extern bool CloseHandle(IntPtr handle);
    IntPtr pace=CreateWaitableTimerEx(IntPtr.Zero,null,2,0x100002);
    int frames,stage;
    string report="";
    protected override CreateParams CreateParams{
        get{var cp=base.CreateParams;cp.ClassStyle|=0x20;return cp;}
    }
    double last,saveTime,nextTap;
    Grip grip;
    void CancelGesture(){
        if(grip!=null){grip.Cancel();grip=null;}
        pressed=-1;space=false;
        if(Capture)Capture=false;
    }
    int pressed=-1;
    bool space;
    float scale=1,ox,oy;
    public StarWindow(bool benchmark=false,bool showcase=false){
        probe=benchmark;demo=showcase;art.game=new Game();art.page=2;
        if(!probe&&!demo){L.Read();art.Home();}
        if(demo)Preview(2);
        Text=L.Name;BackColor=Color.FromArgb(7,14,34);
        Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        SetStyle(ControlStyles.Opaque|ControlStyles.AllPaintingInWmPaint|ControlStyles.UserPaint,true);
        AutoScaleMode=AutoScaleMode.None;
        StartPosition=FormStartPosition.CenterScreen;
        int h=Math.Min(1060,Screen.PrimaryScreen.WorkingArea.Height-83);
        ClientSize=new Size((int)Math.Round(h*540/960.0),h);
        MinimumSize=new Size(310,540);
        if(probe)ClientSize=new Size(540,960);
        Shown+=delegate{
            try{gpu=new Gpu(Handle,art);report=gpu.renderer;}
            catch(Exception e){report=e.ToString();DoubleBuffered=true;}
            timeBeginPeriod(1);
            last=block=nextFrame=watch.Elapsed.TotalSeconds;
            Application.Idle+=FrameLoop;
        };
        FormClosed+=delegate{
            closed=true;Application.Idle-=FrameLoop;
            if(gpu!=null)gpu.Dispose();
            Marshal.FreeHGlobal(msg);if(pace!=IntPtr.Zero)CloseHandle(pace);timeEndPeriod(1);
        };
        Deactivate+=delegate{CancelGesture();};
        MouseCaptureChanged+=delegate{if(!Capture&&grip!=null)CancelGesture();};
        FormClosing+=delegate(object sender,FormClosingEventArgs e){
            if(!probe&&!demo&&!art.SaveNow(false)&&e.CloseReason==CloseReason.UserClosing&&MessageBox.Show(L.Text("未能写入存档。仍要退出吗？"),L.Name,MessageBoxButtons.YesNo)!=DialogResult.Yes)e.Cancel=true;
        };
    }
    void FrameLoop(object sender,EventArgs e){
        while(!closed&&!PeekMessage(msg,IntPtr.Zero,0,0,0)){
            double now=watch.Elapsed.TotalSeconds;
            if(now<nextFrame){
                double remaining=nextFrame-now;
                if(remaining>.0006&&pace!=IntPtr.Zero){
                    long due=-(long)(1e7*Math.Min(.004,remaining-.00036));
                    if(SetWaitableTimer(pace,ref due,0,IntPtr.Zero,IntPtr.Zero,false))WaitForSingleObject(pace,6);
                    else Thread.Sleep(1);
                }else if(remaining>.0018)Thread.Sleep(1);else Thread.SpinWait(32);
                continue;
            }
            bool mini=WindowState==FormWindowState.Minimized;
            double interval=mini?.15:gpu==null?1.0/40:art.page==2?1.0/(probe?120:L.rates[L.rate]):1.0/30;
            nextFrame+=interval;
            if(nextFrame<now-interval)nextFrame=now+interval;
            Tick(sender,e);if(probe||demo)art.game.toast=0;
            if(!mini){
                SizeLayout();
                string capture=null;
                if(probe&&frames==45)capture=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"preview"+stage+".png");
                if(gpu!=null)gpu.Draw(ClientSize.Width,ClientSize.Height,capture);else Refresh();
                if(frames<timings.Length)timings[frames]=(now-previous)*1000;
                previous=now;frames++;
                if(capture!=null){
                    // Separate the image readback and file write from the measured interval.
                    block=previous=nextFrame=watch.Elapsed.TotalSeconds;
                    nextFrame+=interval;
                    continue;
                }
            }
            double elapsed=now-block;
            if(elapsed>=(probe?2:1)){
                int sampled=probe&&frames>46?frames-46:frames;
                string fps=(sampled/elapsed).ToString("0.0");
                Text=L.Text(L.Name+(art.page==2&&L.showFPS?"     "+fps+" FPS":"")+(gpu==null?"  兼容模式":""));
                if(demo)Text=L.Text("特效预览  ·  "+scenes[sample]+"   "+fps+" FPS    ← → 切换   Esc 退出");
                if(probe){
                    if(frames>46)Array.Copy(timings,46,timings,0,sampled);
                    Array.Sort(timings,0,Math.Min(sampled,timings.Length));
                    report+="\r\nStage "+stage+" : "+fps+" fps | p95 "+timings[(int)(sampled*.95)].ToString("0.00")+" ms | p99 "+timings[(int)(sampled*.99)].ToString("0.00")+" ms";
                    stage++;
                    if(stage>=10||gpu==null){
                        File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"performance.txt"),report);
                        Close();return;
                    }
                    if(stage<5){art.s.spin=2;art.s.taps=30;art.s.up[0]=stage<3?2:5;art.s.up[1]=stage<3?3:11;
                    art.s.up[3]=stage==1?15:stage==2?42:90;art.s.up[5]=1;
                    art.s.up[8]=stage==1?5:stage==2?14:31;
                    art.s.level=stage==1?7:stage==2?12:stage==3?18:20;
                    art.s.total=Game.LevelNeed(art.s.level-1);
                    if(stage==4)art.s.turbo=9;}
                    if(stage==5){art.game=new Game();art.game.Kick(6,1);}
                    if(stage==9){
                        art.game=new Game();art.s.level=5;art.s.total=26000;art.s.coins=21000;
                        art.s.up[0]=2;art.s.up[1]=1;art.s.up[3]=6;art.s.up[5]=1;art.s.up[8]=4;art.s.taps=35;
                    }
                    if(stage==7||stage==8){
                        art.game=new Game();art.s.level=stage==7?13:16;art.s.total=Game.LevelNeed(art.s.level-1);
                        art.s.up[0]=2;art.s.up[1]=stage==7?5:7;art.s.up[3]=stage==7?24:32;art.s.up[5]=1;art.s.up[8]=12;art.s.taps=35;
                    }
                    if(stage==6){art.game.s.level=3;art.game.s.total=500;art.game.s.coins=500;art.s.up[3]=1;art.s.up[0]=2;art.s.up[1]=2;art.game.Kick(8,1);art.game.Buy(8,1);}
                }
                block=now;frames=0;
            }
        }
    }
    void SizeLayout(){
        scale=Math.Min(ClientSize.Width/540f,ClientSize.Height/960f);
        ox=(ClientSize.Width-540*scale)/2;oy=(ClientSize.Height-960*scale)/2;
    }
    void Tick(object sender,EventArgs e){
        double now=watch.Elapsed.TotalSeconds,dt=now-last;last=now;
        if(demo&&now>=cycle)Preview(1);
        if(art.page==2&&now>=nextTap&&space&&grip==null){
            art.game.Kick(.76,art.game.dir);nextTap=now+Math.Max(.08,art.game.TapDelay+.02);
        }
        art.time=now;if(art.InMenu){saveTime=now;return;}
        art.game.Step(dt);
        if(!probe&&!demo&&now-saveTime>=10){art.SaveNow(false);saveTime=now;}
    }
    protected override void OnPaint(PaintEventArgs e){
        if(gpu!=null||ClientSize.Width==0||ClientSize.Height==0||!Visible)return;
        SizeLayout();
        var g=e.Graphics;g.TranslateTransform(ox,oy);g.ScaleTransform(scale,scale);
        g.SetClip(new Rectangle(0,0,540,960));art.Paint(g);
    }
    PointF At(MouseEventArgs e){return new PointF((e.X-ox)/scale,(e.Y-oy)/scale);}
    protected override void OnMouseDown(MouseEventArgs e){
        if(demo){Preview(e.Button==MouseButtons.Right?-1:1);return;}
        if(e.Button!=MouseButtons.Left)return;
        PointF pt=art.mouse=At(e);
        pressed=art.Hit(pt);
        if(art.page==2&&(pressed==20||pressed==21)){
            if(art.game.Speed>=10)pressed=20;
            Capture=true;
            grip=new Grip(art.game,pt,watch.Elapsed.TotalSeconds);
            if(gpu!=null)gpu.dirty=true;
        }
    }
    protected override void OnMouseMove(MouseEventArgs e){
        PointF pt=art.mouse=At(e);
        Cursor=grip!=null||art.Hit(pt)>=0?Cursors.Hand:Cursors.Default;
        if(grip!=null)grip.Move(pt,watch.Elapsed.TotalSeconds);
    }
    protected override void OnMouseUp(MouseEventArgs e){
        if(demo||e.Button!=MouseButtons.Left)return;
        PointF p=art.mouse=At(e);
        int id=art.Hit(p);
        if(grip!=null){
            grip.End(p,watch.Elapsed.TotalSeconds,pressed==21&&id==21);
            grip=null;Capture=false;
        }else if(id==pressed&&id!=20&&id!=21)art.Click(id);
        pressed=-1;
        if(gpu!=null)gpu.dirty=true;else Refresh();
    }
    protected override void OnKeyDown(KeyEventArgs e){
        if(demo){if(e.KeyCode==Keys.Escape)Close();else if(e.KeyCode==Keys.Left||e.KeyCode==Keys.Right)Preview(e.KeyCode==Keys.Left?-1:1);return;}
        if(art.page==17&&e.KeyCode==Keys.Escape){art.Click(650);return;}
        if(art.InMenu){
            if(e.KeyCode==Keys.Escape){art.Click(art.page>=14&&art.page<=15?604:603);if(gpu!=null)gpu.dirty=true;}
            return;
        }
        if(e.KeyCode==Keys.Escape){CancelGesture();art.page=2;}
        if(e.Control&&e.KeyCode==Keys.S)art.SaveNow(true);
        if(e.KeyCode==Keys.E)art.game.Boost();
        if(e.KeyCode==Keys.Space&&!space&&art.page==2){space=true;nextTap=0;}
    }
    protected override void OnKeyUp(KeyEventArgs e){if(e.KeyCode==Keys.Space)space=false;}
    [DllImport("user32.dll")]static extern bool SetProcessDPIAware();
    [STAThread]public static void Main(){
        
        Thread.CurrentThread.CurrentCulture=CultureInfo.InvariantCulture;
        SetProcessDPIAware();Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
        bool created;
        using(var gate=new Mutex(true,"Local\\StarspinDesktop01",out created)){
            L.Read();if(!created){MessageBox.Show(L.Text("再转亿圈！已经在运行。"));return;}
            try{Application.Run(new StarWindow());}
            catch(Exception ex){MessageBox.Show(L.Pick("无法继续运行，原存档已保留。","Unable to continue. Save preserved.","続行できません。セーブは維持されます。")+"\n"+ex.Message,"Starspin");}
        }
    }
}
