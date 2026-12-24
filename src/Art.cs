using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.InteropServices;

partial class PanelArt {
    public Graphics g;
    public Game game;
    public Save s{get{return game.s;}}
    public double time;
    public int page,tab,mode=1,selected;
    public PointF mouse=new PointF(-1,-1);
    public static Color C(int rgb,int a=255){return Color.FromArgb(a,(rgb>>16)&255,(rgb>>8)&255,rgb&255);}
    public static Color A(Color c,double v){return Color.FromArgb((int)Math.Min(255,Math.Max(0,v)),c);}
    public static Color white=C(0xf5fbff),sub=C(0x9ab3d3),muted=C(0x647fa4),cyan=C(0x52eaff),blue=C(0x368dff),violet=C(0xb18aff),pink=C(0xff62ac),gold=C(0xffd16a),green=C(0x61efbf),dark=C(0x0a1229),stroke=C(0x2c4166);
    static float cos(double deg){return (float)Math.Cos(deg*Math.PI/180);}
    static float sin(double deg){return (float)Math.Sin(deg*Math.PI/180);}
    public void Disc(float x,float y,float r,Color c){using(var b=new SolidBrush(c))g.FillEllipse(b,x-r,y-r,r*2,r*2);}
    public void Orb(float x,float y,float r,Color c,Color d,float angle=70){
        using(var b=new LinearGradientBrush(new RectangleF(x-r-1,y-r-1,r*2+2,r*2+2),c,d,angle))g.FillEllipse(b,x-r,y-r,r*2,r*2);
    }
    public void Ring(float x,float y,float r,Color c,float w=1,float start=0,float len=360){
        if(r<.01||len==0)return;
        using(var p=new Pen(c,w)){if(Math.Abs(len)>=360)g.DrawEllipse(p,x-r,y-r,r*2,r*2);else g.DrawArc(p,x-r,y-r,r*2,r*2,start,len);}
    }
    public void Line(float x,float y,float a,float b,Color c,float w=1){
        using(var p=new Pen(c,w)){p.StartCap=p.EndCap=LineCap.Round;g.DrawLine(p,x,y,a,b);}
    }
    static PointF[] Points(float[] coords){var pts=new PointF[coords.Length/2];for(int i=0;i<pts.Length;i++)pts[i]=new PointF(coords[i*2],coords[i*2+1]);return pts;}
    public void Poly(Color c,params float[] v){using(var b=new SolidBrush(c))g.FillPolygon(b,Points(v));}
    public void Path(Color c,float w,params float[] v){using(var p=new Pen(c,w)){p.StartCap=p.EndCap=LineCap.Round;p.LineJoin=LineJoin.Round;g.DrawLines(p,Points(v));}}
    public void Rect(float x,float y,float w,float h,Color c){using(var b=new SolidBrush(c))g.FillRectangle(b,x,y,w,h);}
    public void Box(float x,float y,float w,float h,float r,Color c,Color edge,Color end=default(Color),float width=1){
        if(w<.4f||h<.4f)return;
        float d=Math.Min(r*2,Math.Min(w,h));
        using(var p=new GraphicsPath()){
            p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);p.CloseFigure();
            if(end.IsEmpty){using(var b=new SolidBrush(c))g.FillPath(b,p);}
            else using(var b=new LinearGradientBrush(new RectangleF(x-1,y-1,w+2,h+2),c,end,83))g.FillPath(b,p);
            if(edge.A>0)using(var pen=new Pen(edge,width))g.DrawPath(pen,p);
        }
    }
    public void Bar(float x,float y,float w,float h,double value,Color c){
        Box(x,y,w,h,h/2,C(0x060d20),A(stroke,180));float len=(float)(w*Math.Max(0,Math.Min(1,value)));
        if(len>1)Box(x,y,len,h,h/2,c,Color.Empty,A(white,195));
    }
    static Dictionary<string,Font> fonts=new Dictionary<string,Font>();
    public void T(string str,float x,float y,int size,Color c,int align=0,bool bold=true,bool digit=false,float max=0){
        str=L.Text(str);
        if(max==0&&L.id!=0)max=align<0?530-x:align>0?x-10:Math.Max(30,Math.Min(518,Math.Min(x,540-x)*2-8));
        string key=L.id+(digit?"D":"F")+size+bold;
        Font f;
        if(!fonts.TryGetValue(key,out f))fonts[key]=f=new Font(digit?"Bahnschrift":L.id==2?"Yu Gothic UI":L.id==1?"Segoe UI":"Microsoft YaHei UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);
        using(var brush=new SolidBrush(c))using(var fmt=new StringFormat(StringFormat.GenericTypographic)){
            fmt.Alignment=align<0?StringAlignment.Near:align>0?StringAlignment.Far:StringAlignment.Center;
            fmt.LineAlignment=StringAlignment.Center;fmt.FormatFlags|=StringFormatFlags.NoWrap;
            if(max>0){
                float width=g.MeasureString(str,f,3000,fmt).Width;
                if(width>max){var st=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(max/width,1);g.DrawString(str,f,brush,0,0,fmt);g.Restore(st);return;}
            }
            g.DrawString(str,f,brush,x,y,fmt);
        }
    }
    static Dictionary<int,Bitmap> bloom=new Dictionary<int,Bitmap>();
    public void Glow(float x,float y,float r,Color c,int strength=180){
        int alpha=Math.Min(255,Math.Max(0,strength))/16*16;
        if(alpha==0)return;
        int k=A(c,alpha).ToArgb();
        Bitmap map;
        if(!bloom.TryGetValue(k,out map)){
            map=new Bitmap(128,128,PixelFormat.Format32bppPArgb);
            var data=map.LockBits(new Rectangle(0,0,128,128),ImageLockMode.WriteOnly,PixelFormat.Format32bppPArgb);
            int[] ar=new int[16384];
            for(int j=0;j<128;j++)for(int i=0;i<128;i++){
                double v=Math.Max(0,1-Math.Sqrt((i-63.5)*(i-63.5)+(j-63.5)*(j-63.5))/63.5);
                int a=(int)(alpha*v*v);ar[j*128+i]=(a<<24)|((c.R*a/255)<<16)|((c.G*a/255)<<8)|(c.B*a/255);
            }
            Marshal.Copy(ar,0,data.Scan0,ar.Length);map.UnlockBits(data);bloom[k]=map;
        }
        g.DrawImage(map,x-r,y-r,r*2,r*2);
    }
    public void Spark(float x,float y,float r,Color c){
        Poly(c,x-r,y,x-r*.18f,y-r*.17f,x,y-r*1.3f,x+r*.18f,y-r*.17f,x+r,y,x+r*.18f,y+r*.17f,x,y+r*1.3f,x-r*.18f,y+r*.17f);
    }
    public void Icon(int id,float x,float y,float radius,Color c){
        var state=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(radius/16,radius/16);
        switch(id){
            case 0: // 金币
                Orb(0,0,15,C(0xfff49e),C(0xe37a13));Ring(0,0,14,C(0xffdf68),2);
                Disc(0,0,11,C(0xf59818));Ring(0,0,10,C(0xffc840),1.5f);
                Poly(C(0xffef8c),0,-8,6,0,0,8,-6,0);Spark(-8,-10,4,white);break;
            case 1:
                Poly(C(0x228afb),-16,-4,-9,-12,9,-12,16,-4,0,14);
                Poly(C(0x80fafa),-16,-4,-9,-12,9,-12,16,-4);
                Poly(C(0x36ddff),-8,-4,0,-12,8,-4,0,14);
                Poly(C(0x99faff),-8,-4,0,14,0,-4);Path(white,1,-16,-4,16,-4);Spark(-9,-8,4,white);break;
            case 2: Poly(c,3,-16,-11,2,-3,2,-6,16,12,-4,3,-4,7,-16);break;
            case 3: for(int i=0;i<8;i++){Line(0,-11,0,-14,c,4);g.RotateTransform(45);}Ring(0,0,10,c,4);Ring(0,0,4,c,2);break;
            case 4: Path(c,2.6f,-10,-10,-15,-10,-13,-3,-7,0);Path(c,2.6f,10,-10,15,-10,13,-3,7,0);
                Poly(c,-10,-14,10,-14,9,-4,6,2,0,6,-6,2,-9,-4);Line(0,4,0,11,c,4);Line(-7,12,7,12,c,3);Spark(0,-6,4,dark);break;
            case 5: Path(c,3,-12,-14,-2,-7,0,0,-13,-8,-12,-14);Path(c,3,12,-14,2,-7,0,0,13,-8,12,-14);
                Line(-12,13,6,-7,c,3);Line(12,13,-6,-7,c,3);Line(-13,5,-5,12,c,3);Line(13,5,5,12,c,3);break;
            case 6: Ring(0,0,13,c,2.5f);Ring(0,0,7,c,2);Disc(0,0,3,c);Line(0,0,13,-13,c,2);break;
            case 7: Path(c,3,-11,9,-11,2,0,-6,11,2,11,9);Line(0,-7,0,7,c,2);
                Disc(0,-10,5,c);Disc(-11,10,4,c);Disc(11,10,4,c);Disc(0,9,3,c);break;
            case 8: for(int i=0;i<3;i++){Line(0,0,0,-10,c,8);Disc(0,-10,6,c);Disc(0,-10,3,dark);g.RotateTransform(120);}Disc(0,0,4,c);Disc(0,0,2,dark);break;
            case 9:
                Line(-11,11,5,-5,c,8);Disc(-10,10,5,c);Disc(-10,10,2,dark);
                Ring(6,-6,7,c,4,-8,286);Line(1,-10,7,-4,c,3);Line(6,-4,12,-4,c,3);break;
            case 10: Ring(0,0,12,c,3,-125,264);Poly(c,-15,-12,-4,-10,-13,-2);Spark(0,0,6,c);break;
            case 11: Ring(0,0,12,c,3);Ring(0,0,5,c,2);for(int i=0;i<6;i++){Disc(0,-8.5f,1.8f,c);g.RotateTransform(60);}break;
            case 12: Box(-9,-14,18,28,6,A(c,75),c,Color.Empty,3);Line(-14,-6,-14,6,c,2);Line(14,-6,14,6,c,2);Spark(0,0,6,c);break;
            case 13: Ring(0,2,13,c,3,155,230);Line(0,2,8,-7,c,3);Disc(0,2,4,c);Line(-8,11,8,11,c,3);break;
            case 14: Path(c,3,-13,0,-3,10,14,-10);break;
            case 15: Path(c,3,-5,-9,4,0,-5,9);break;
            case 16: Path(c,2,-13,6,-9,-5,-3,1,0,-10,5,1,11,-6,12,6,-13,6);Line(-10,11,10,11,c,2);break;
            case 17: Path(c,2.8f,-5,-9,-14,0,-5,9);Path(c,2.8f,5,-9,14,0,5,9);Line(-13,0,13,0,c,2);break;
            case 18: for(int i=0;i<4;i++){Poly(c,0,0,-5,-6,0,-16,5,-7);g.RotateTransform(90);}Disc(0,0,5,c);Disc(0,0,2,dark);break;
            case 19: Path(c,2.5f,-11,-10,11,10);Path(c,2.5f,11,-10,-11,10);break;
            default: Spark(0,0,15,c);break;
        }
        g.Restore(state);
    }
}
