using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Security;
using System.Windows.Forms;
using System.Threading;
using System.Diagnostics;

[SuppressUnmanagedCodeSecurity]
partial class Gpu : IDisposable {
    const string gl="opengl32.dll";
    [DllImport("user32.dll")]static extern IntPtr GetDC(IntPtr w);
    [DllImport("user32.dll")]static extern int ReleaseDC(IntPtr w,IntPtr dc);
    [DllImport("gdi32.dll")]static extern int ChoosePixelFormat(IntPtr dc,byte[] p);
    [DllImport("gdi32.dll")]static extern bool SetPixelFormat(IntPtr dc,int idx,byte[] p);
    [DllImport("gdi32.dll")]static extern bool SwapBuffers(IntPtr dc);
    [DllImport(gl)]static extern IntPtr wglCreateContext(IntPtr dc);
    [DllImport(gl)]static extern bool wglMakeCurrent(IntPtr dc,IntPtr rc);
    [DllImport(gl)]static extern bool wglDeleteContext(IntPtr rc);
    [DllImport(gl)]static extern IntPtr wglGetProcAddress(string name);
    delegate int Interval(int n);
    [DllImport(gl)]static extern IntPtr glGetString(int param);
    [DllImport(gl)]static extern void glEnable(int e);
    [DllImport(gl)]static extern void glEnableClientState(int e);
    [DllImport(gl)]static extern void glVertexPointer(int n,int t,int stride,IntPtr mem);
    [DllImport(gl)]static extern void glColorPointer(int n,int t,int stride,IntPtr mem);
    [DllImport(gl)]static extern void glTexCoordPointer(int n,int t,int stride,IntPtr mem);
    [DllImport(gl)]static extern void glDrawArrays(int mode,int start,int count);
    [DllImport(gl)]static extern void glViewport(int x,int y,int w,int h);
    [DllImport(gl)]static extern void glOrtho(double left,double right,double bottom,double top,double near,double far);
    [DllImport(gl)]static extern void glClearColor(float r,float g,float b,float a);
    [DllImport(gl)]static extern void glClear(int mask);
    [DllImport(gl)]static extern void glBlendFunc(int src,int dst);
    [DllImport(gl)]static extern void glBindTexture(int target,int texture);
    [DllImport(gl)]static extern void glTexParameteri(int target,int name,int val);
    [DllImport(gl)]static extern void glTexImage2D(int target,int n,int components,int w,int h,int border,int fmt,int type,IntPtr pixels);
    [DllImport(gl)]static extern void glTexSubImage2D(int target,int n,int x,int y,int w,int h,int fmt,int type,IntPtr pixels);
    [DllImport(gl)]static extern void glReadPixels(int x,int y,int w,int h,int format,int type,IntPtr ptr);
    const int tex=3553;
    IntPtr hwnd,dc,rc;
    [StructLayout(LayoutKind.Sequential)]
    struct Vertex{
        public float x,y,u,v;
        public uint rgba;
    }
    Vertex[] data=new Vertex[65536];
    GCHandle pin;
    int count,current=-1;
    bool add;
    PanelArt art;
    public string renderer;
    public Gpu(IntPtr window,PanelArt ui){
        hwnd=window;art=ui;dc=GetDC(hwnd);
        try{
            byte[] fmt=new byte[40];fmt[0]=40;fmt[2]=1;fmt[4]=37;fmt[9]=32;fmt[16]=8;
            int idx=ChoosePixelFormat(dc,fmt);
            if(idx==0||!SetPixelFormat(dc,idx,fmt))throw new Exception("pixel format");
            rc=wglCreateContext(dc);
            if(rc==IntPtr.Zero||!wglMakeCurrent(dc,rc))throw new Exception("OpenGL");
            renderer=Marshal.PtrToStringAnsi(glGetString(0x1F01));
            var addr=wglGetProcAddress("wglSwapIntervalEXT");
            if(addr!=IntPtr.Zero)((Interval)Marshal.GetDelegateForFunctionPointer(addr,typeof(Interval)))(0);
            glOrtho(0,540,960,0,-1,1);glClearColor(.05f,.09f,.15f,1);
            glEnable(3042);glEnable(tex);glBlendFunc(1,771);
            pin=GCHandle.Alloc(data,GCHandleType.Pinned);
            var p=pin.AddrOfPinnedObject();
            glEnableClientState(32884);glEnableClientState(32888);glEnableClientState(32886);
            glVertexPointer(2,5126,20,p);glTexCoordPointer(2,5126,20,p+8);glColorPointer(4,5121,20,p+16);
            using(var b=new Bitmap(2,2)){using(var g=Graphics.FromImage(b))g.Clear(Color.White);Upload(1,b,false);}
            using(var b=new Bitmap(128,128)){
                for(int j=0;j<128;j++)for(int i=0;i<128;i++){
                    double d=((i-63.5)*(i-63.5)+(j-63.5)*(j-63.5))/400;
                    b.SetPixel(i,j,Color.FromArgb((int)(255*Math.Exp(-d)),255,255,255));
                }
                Upload(2,b,false);
            }
            using(var b=new Bitmap(512,512,PixelFormat.Format32bppPArgb)){
                var ui2=new PanelArt();
                using(Graphics g=Graphics.FromImage(b)){
                    ui2.g=g;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.TranslateTransform(256,256);g.ScaleTransform(2,2);
                    for(int i=0;i<16;i++)ui2.Ring(0,0,45,PanelArt.A(PanelArt.sub,112),1.5f,22.5f*i,11);
                    ui2.Line(-9,0,9,0,PanelArt.sub,2);ui2.Line(0,-9,0,9,PanelArt.sub,2);
                }
                Upload(3,b,false);
            }
            using(var b=new Bitmap(80,112,PixelFormat.Format32bppPArgb)){
                var z=new PanelArt();
                using(Graphics g=Graphics.FromImage(b)){
                    z.g=g;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;g.ScaleTransform(2,2);
                    z.Box(10,9,20,38,9,PanelArt.C(0xffee9c),PanelArt.C(0x971e07),PanelArt.C(0xff7e00),2);
                    z.Box(16,16,8,24,4,PanelArt.C(0xa34712),PanelArt.gold);
                    z.Line(20,20,20,36,Color.White,2);
                }
                Upload(4,b,false);
            }
            PrepareRewards();for(int n=1;n<=6;n++)Prepare(n,ui.s.skin);
            RefreshHUD(true);worker=new Thread(HudWorker);worker.IsBackground=true;worker.Start();
        }catch{Dispose();throw;}
    }
    bool[] ready=new bool[90];
    int Prepare(int arms,int skin){
        int id=10+arms+skin*6+24*art.game.Shell;
        if(!ready[id]){Upload(id,art.Texture(arms,skin),false);ready[id]=true;}
        return id;
    }
    void Upload(int id,Bitmap image,bool update){
        Flush();glBindTexture(tex,id);current=id;
        var r=new Rectangle(0,0,image.Width,image.Height);
        var bits=image.LockBits(r,ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);
        if(update)glTexSubImage2D(tex,0,0,0,r.Width,r.Height,32993,5121,bits.Scan0);
        else{
            glTexParameteri(tex,10241,9729);glTexParameteri(tex,10240,9729);
            glTexParameteri(tex,10242,33071);glTexParameteri(tex,10243,33071);
            glTexImage2D(tex,0,6408,r.Width,r.Height,0,32993,5121,bits.Scan0);
        }
        image.UnlockBits(bits);
    }
    void Flush(){if(count>0){glDrawArrays(7,0,count);count=0;}}
    void Use(int id,bool additive){
        if(id==current&&add==additive&&count<65000)return;
        Flush();if(id!=current)glBindTexture(tex,id);
        if(add!=additive)glBlendFunc(1,additive?1:771);
        add=additive;current=id;
    }
    static uint Col(Color c,double amount){
        int a=(int)Math.Min(255,Math.Max(0,amount*255));
        return (uint)(a<<24|c.B*a/255<<16|c.G*a/255<<8|c.R*a/255);
    }
    void V(float x,float y,float u,float v,uint c){
        if(count==data.Length)Flush();data[count].x=x;data[count].y=y;data[count].u=u;data[count].v=v;data[count++].rgba=c;
    }
    static float Cos(double d){return (float)Math.Cos(d*.017453292519943);}
    static float Sin(double d){return (float)Math.Sin(d*.017453292519943);}
    void Sprite(int id,float x,float y,float w,float h,double deg,uint color,bool glow=false){
        Use(id,glow);
        float u=Cos(deg),v=Sin(deg),a=u*w/2,b=v*w/2,c=-v*h/2,d=u*h/2;
        V(x-a-c,y-b-d,0,0,color);V(x+a-c,y+b-d,1,0,color);
        V(x+a+c,y+b+d,1,1,color);V(x-a+c,y-b+d,0,1,color);
    }
    void Beam(float x,float y,float x2,float y2,float width,uint c,uint end){
        float dx=x2-x,dy=y2-y,f=width*.5f/(float)Math.Sqrt(.0001+dx*dx+dy*dy);
        float a=-dy*f,b=dx*f;
        Use(1,true);
        V(x-a,y-b,0,0,c);V(x+a,y+b,0,1,c);V(x2+a,y2+b,1,1,end);V(x2-a,y2-b,1,0,end);
    }
    Bitmap surface=new Bitmap(540,960,PixelFormat.Format32bppPArgb);
    AutoResetEvent wake=new AutoResetEvent(false);
    Thread worker;
    volatile bool stop;
    volatile int state;
    PanelArt pending;
    int lastPage=-1;
    double nextHud;
    int shown=-1;
    public bool dirty=true;
    void HudWorker(){
        while(true){
            wake.WaitOne();if(stop)return;
            using(var gr=Graphics.FromImage(surface)){
                gr.Clear(Color.Transparent);pending.Paint(gr);
            }
            state=2;
        }
    }
    void RefreshHUD(bool first){
        if(first){
            using(var gr=Graphics.FromImage(surface)){
                gr.Clear(Color.Transparent);art.overlay=true;art.Paint(gr);art.overlay=false;
            }
            Upload(5,surface,false);shown=art.page;return;
        }
        if(state==2){
            if(pending.page==art.page){
                Upload(5,surface,true);shown=art.page;
                art.buttons=pending.buttons;
            }
            state=0;
        }
        if(art.page!=lastPage){lastPage=art.page;dirty=true;}
        if(state==0&&(dirty||art.page!=shown||art.time>=nextHud)){
            dirty=false;nextHud=art.time+.055;
            pending=art.Snapshot();state=1;wake.Set();
        }
    }
    public void Draw(int w,int h,string capture){
        RefreshHUD(false);
        int width=Math.Min(w,(int)Math.Round(h*.5625)),height=Math.Min(h,(int)Math.Round(w/.5625));
        int x=(w-width)/2,y=(h-height)/2;
        glViewport(x,y,width,height);glClear(16384);
        Use(1,false);
        uint top=Col(PanelArt.C(0x192d43),1),bottom=Col(PanelArt.C(0x0d192a),1);
        V(0,0,0,0,top);V(540,0,1,0,top);V(540,960,1,1,bottom);V(0,960,0,1,bottom);
        if(shown==2)Scene();
        Sprite(5,270,480,540,960,0,0xffffffff);if(shown==2)Flights();Flush();
        if(capture!=null){
            using(var b=new Bitmap(width,height,PixelFormat.Format32bppRgb)){
                var map=b.LockBits(new Rectangle(0,0,width,height),ImageLockMode.WriteOnly,PixelFormat.Format32bppRgb);
                glReadPixels(x,y,width,height,32993,5121,map.Scan0);
                b.UnlockBits(map);b.RotateFlip(RotateFlipType.RotateNoneFlipY);b.Save(capture,ImageFormat.Png);
            }
        }
        SwapBuffers(dc);
    }
    public void Dispose(){
        stop=true;wake.Set();if(worker!=null&&worker.IsAlive)worker.Join();
        wake.Dispose();surface.Dispose();
        if(rc!=IntPtr.Zero){wglMakeCurrent(IntPtr.Zero,IntPtr.Zero);wglDeleteContext(rc);}
        if(pin.IsAllocated)pin.Free();
        if(dc!=IntPtr.Zero)ReleaseDC(hwnd,dc);
    }
}
partial class PanelArt {
    public PanelArt Snapshot(){
        var copy=(PanelArt)MemberwiseClone();copy.game=game.Copy();
        copy.game.strikes=(long[])game.strikes.Clone();copy.game.payouts=(N[])game.payouts.Clone();
        copy.buttons=new List<KeyValuePair<RectangleF,int>>();copy.overlay=true;return copy;
    }
}
