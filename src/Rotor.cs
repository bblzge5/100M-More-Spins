using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Collections.Generic;

partial class PanelArt {
    const int CX=270,CY=398;
    public Bitmap Texture(int arms,int skin){return Rotor(arms,skin);}
    static Dictionary<int,Bitmap> rotors=new Dictionary<int,Bitmap>();
    public static Color[] skins={C(0x7852ff),C(0x008cd8),C(0xd73974),C(0xff9227)};
    public static Color[] edges={C(0x6afaff),C(0x89ffec),C(0xffc5de),C(0xfff793)};
    // 翼片、嵌件、滚珠轴承在独立的两倍分辨率图层上绘制。
    Bitmap Rotor(int arms,int skin){lock(rotors){return BuildRotor(arms,skin);}}
    Bitmap BuildRotor(int arms,int skin){
        int key=arms+skin*10+game.Shell*50;
        Bitmap b;
        if(rotors.TryGetValue(key,out b))return b;
        b=new Bitmap(720,720,PixelFormat.Format32bppPArgb);
        var old=g;g=Graphics.FromImage(b);g.SmoothingMode=SmoothingMode.AntiAlias;
        g.ScaleTransform(2,2);g.TranslateTransform(180,180);
        if(game.Shell<2){
            SimpleRotor(arms,skin,game.Shell==1);
            g.Dispose();g=old;rotors[key]=b;return b;
        }
        Color alloy=skins[skin],light=edges[skin];
        for(int i=0;i<arms;i++){
            var st=g.Save();
            g.RotateTransform(360*i/Math.Max(3,arms));
            using(var p=new GraphicsPath()){
                p.AddBezier(-12,-57,42,-62,54,-36,96,-48);p.AddArc(64,-51,102,102,-110,220);
                p.AddBezier(98,48,54,36,42,62,-12,57);p.CloseFigure();
                using(var pen=new Pen(C(0x05081c),9))g.DrawPath(pen,p);
                using(var pen=new Pen(alloy,5))g.DrawPath(pen,p);
                using(var fill=new LinearGradientBrush(new Rectangle(-20,-63,200,126),white,dark,90)){
                    fill.InterpolationColors=new ColorBlend{Colors=new[]{white,alloy,C(0x1d1847),alloy,C(0x181344),light},Positions=new[]{0f,.1f,.34f,.68f,.91f,1f}};
                    g.FillPath(fill,p);
                }
                using(var pen=new Pen(A(white,200),1.5f))g.DrawPath(pen,p);
            }
            Poly(C(0x111634),26,-40,85,-39,89,-21,75,21,34,44,17,20);
            Poly(alloy,28,-31,83,-34,70,1,80,32,46,35);
            for(int j=-1;j<=1;j+=2){
                Path(light,2.6f,26,49*j,61,39*j,96,43*j);
                Path(A(white,180),1,26,45*j,60,35*j,75,36*j);
            }
            for(int j=0;j<3;j++){Path(j==2?white:light,3.5f,45+j*8,-14,53+j*8,0,45+j*8,14);}
            Orb(115,0,49,C(0xb8c1ff),C(0x040821));
            Orb(115,0,46,alloy,C(0x0d1434));Ring(115,0,44,A(light,220),2,-66,170);
            Disc(115,0,40,C(0x070b24));Orb(115,0,37,white,C(0x454d7e),54);
            Orb(115,0,33,C(0x545282),white,65);Disc(115,0,30,C(0x101126));
            Ring(115,0,28,light,2.8f);Ring(115,0,23,C(0x6877a9),2);
            for(int j=0;j<12;j++){
                float x=115+cos(j*30)*20,y=sin(j*30)*20;
                Orb(x,y,2.5f,white,C(0x27345b));
            }
            Orb(115,0,17,C(0x05081e),C(0x323269));
            Ring(115,0,16,A(alloy,235),1.8f);
            Ring(115,0,13,A(light,175),1.2f,35,128);
            Glow(115,-30,32,light);Spark(115,-30,5,white);
            g.Restore(st);
        }
        Orb(0,0,62,alloy,C(0x161135));Ring(0,0,61,C(0x03071c),3);
        Orb(0,0,56,C(0xebffff),C(0x424976));Disc(0,0,53,C(0x101429));
        Orb(0,0,50,C(0x69719b),white);
        for(int i=0;i<12;i++){
            float x=45*cos(i*30),y=45*sin(i*30);Disc(x,y,3.2f,C(0x343658));Orb(x,y,2.2f,white,C(0x656e90));
        }
        Disc(0,0,40,dark);Ring(0,0,37,light,2);
        Orb(0,0,33,white,C(0xfb4815));Orb(0,0,30,C(0xffad23),C(0xe52209));
        Glow(-4,-7,42,gold,210);Icon(2,1,1,20,C(0xdb3a12));Icon(2,0,-1,20,white);
        Ring(0,0,28,A(white,170),2,203,103);Spark(-19,-20,5,white);
        g.Dispose();g=old;rotors[key]=b;return b;
    }
    void SimpleRotor(int arms,int skin,bool metal){
        Color[] body={C(0x9c78d2),C(0x5bacc9),C(0xd57495),C(0xfba447)};
        Color[] shade={C(0x64459b),C(0x276493),C(0x913c67),C(0xb7602a)};
        Color baseColor=body[skin],deep=shade[skin],rim=C(0x15172b);
        for(int i=0;i<arms;i++){
            var st=g.Save();g.RotateTransform(360*i/Math.Max(3,arms));
            using(var path=new GraphicsPath()){
                path.AddBezier(8,-56,45,-53,55,-30,96,-47);
                path.AddArc(64,-51,102,102,-112,224);
                path.AddBezier(96,47,55,30,45,53,8,56);
                path.CloseFigure();
                using(var edge=new Pen(rim,9))g.DrawPath(edge,path);
                using(var fill=new LinearGradientBrush(new Rectangle(-5,-60,188,120),baseColor,deep,90))g.FillPath(fill,path);
                using(var pen=new Pen(A(white,68),2))g.DrawPath(pen,path);
            }
            Disc(115,0,38,rim);
            Orb(115,0,35,white,metal?C(0x7c8499):C(0xabb8ce));
            if(metal){
                Ring(115,0,31,A(white,180),2);Disc(115,0,26,C(0x292943));
                for(int j=0;j<10;j++)Orb(115+cos(j*36)*21,sin(j*36)*21,3.4f,white,C(0x777893));
                Ring(115,0,16,sub,2);
                Path(A(white,135),2,56,-18,67,0,56,18);
            }else{
                Disc(115,0,23,C(0x68728c));Orb(115,0,19,C(0x283548),C(0x485268));
            }
            g.Restore(st);
        }
        Orb(0,0,58,baseColor,deep);Ring(0,0,57,A(white,78),2);
        Disc(0,0,45,rim);Orb(0,0,41,white,C(0xa3afc5));
        if(metal){
            for(int j=0;j<8;j++)Disc(35*cos(j*45),35*sin(j*45),2.6f,C(0x69768e));
            Disc(0,0,29,rim);Orb(0,0,26,C(0xffb760),C(0xe7592e));
            Ring(0,0,22,A(white,135),2,195,105);
        }else{
            Disc(0,0,28,deep);Orb(0,0,25,baseColor,deep);
            Ring(0,0,20,A(white,92),2,200,115);
        }
    }
    public Color Fx(){
        if(game.Evolution<2)return sub;
        if(game.Evolution==2)return edges[s.skin];
        if(game.Evolution==3)return C(0xff8033);
        if(game.Evolution==4)return cyan;
        if(s.turbo>0)return pink;
        if(game.Speed>=1e6)return gold;
        if(game.Speed>=1e5)return C(0x5bffba);
        if(game.Speed>=12000)return violet;
        if(game.Speed>=6000)return cyan;
        if(game.Speed>=3000)return C(0x58aaff);
        if(game.Speed>=1500)return C(0xff702a);
        if(game.Speed>=810)return C(0x68b6ff);
        if(game.Speed>=510)return C(0xb16cff);
        if(game.Speed>=300)return C(0x3cffa2);
        return edges[s.skin];
    }
    void ArcTail(float radius,float start,float len,float width,Color color){
        for(int j=0;j<20;j++){
            float t=(20-j)/20f;
            Ring(0,0,radius,A(color,220*t*t),width*t+.35f,start-len*(j+1)/20,len/20+.25f);
        }
        float x=cos(start)*radius,y=sin(start)*radius;
        Glow(x,y,26,color,235);Spark(x,y,4,white);
    }
    public void DrawRotor(){
        var st=g.Save();g.TranslateTransform(CX,CY);
        float p=(float)s.phase,clock=(float)time;
        N speed=game.Speed;
        Color fx=Fx();
        float power=(float)Math.Min(1,Math.Log10(1+speed.Small/80)/1.5);
        if(s.low)power*=.4f;
        if(game.Evolution<2)power=0;
        int count=game.Arms,n=game.Gates;
        if(power>.1f)Glow(0,0,230,fx,(int)(100*power));
        if(count<3)for(int i=count;i<3;i++){
            float a=p+120*i;float x=cos(a)*115,y=sin(a)*115;
            Line(0,0,x,y,A(violet,60),28);
            Disc(x,y,45,A(blue,32));
            for(int j=0;j<20;j++)Ring(x,y,45,A(cyan,155),1.6f,j*18,9);
            Ring(x,y,36,A(white,42),1);
            Line(x-10,y,x+10,y,A(cyan,180),3);Line(x,y-10,x,y+10,A(cyan,180),3);
        }
        for(int i=0;i<count;i++){
            float a=p+360*i/Math.Max(3,count);
            if(game.Evolution>=2)Glow(cos(a)*120,sin(a)*120,93,skins[s.skin],235);
            if(power>.04){
                ArcTail(164,a,game.dir*(30+power*85),4+power*9,fx);
                ArcTail(86,a,game.dir*(28+power*71),power*8,violet);
            }
        }
        var rot=g.Save();g.RotateTransform(p);
        g.DrawImage(Rotor(count,s.skin),-180,-180,360,360);g.Restore(rot);
        if(!s.low&&game.Evolution>=3&&speed>=1500){
            for(int j=0;j<6;j++){
                float r=170+sin(time*260+j)*3;
                Ring(0,0,r,A(fx,58),8+j*2,60*j+clock*155,66);
                Ring(0,0,r,A(white,184),2,60*j+clock*155,46);
            }
            // 高速时，沿切向拖曳发光粒子。不同相位持续重生，避免整圈同时闪烁。
            for(int k=0;k<44;k++){
                double t=(time*(1.22+.17*(k%7))+k*.618034)%1;
                float a=137.51f*k+game.dir*(clock*102+(float)t*77);
                float r=168+((k%7)-3)*2+(float)(t*t*31);
                float x=r*cos(a),y=r*sin(a);
                Glow(x,y,(float)(51-26*t),fx,(int)(194*(1-t)));
                Ring(0,0,r,A(k%3==0?white:fx,210*(1-t)),(float)(3.5-2*t),a-game.dir*13,game.dir*13);
            }
            if(game.Evolution>=4&&(speed>=810||s.turbo>0)){
                for(int j=0;j<4;j++){
                    float a=90*j+clock*48;
                    for(int k=0;k<16;k++){
                        float r=178+sin(Math.Floor(time*14)*26+87*k+12*j)*10;
                        float r2=178+sin(Math.Floor(time*14)*26+87*(k+1)+12*j)*10;
                        float b=a+k*4;
                        Line(cos(b)*r,sin(b)*r,cos(b+4)*r2,sin(b+4)*r2,fx,4);
                        Line(cos(b)*r,sin(b)*r,cos(b+4)*r2,sin(b+4)*r2,white,1.3f);
                    }
                }
            }
            if(game.Evolution>=6&&(speed>=1e5||s.turbo>0)){
                for(int orbit=0;orbit<3;orbit++){
                    var pos=g.Save();g.RotateTransform(orbit*60-clock*12);g.ScaleTransform(1,.53f);
                    Ring(0,0,220,A(fx,98),1.7f);
                    Ring(0,0,223,A(white,76),1);
                    ArcTail(220,clock*172+orbit*130,62,4,orbit==1?white:fx);
                    g.Restore(pos);
                }
            }
            if(game.Evolution>=7&&speed>=1e6){
                for(int k=0;k<2;k++){
                    float age=(float)((time*.65+k*.5)%1);
                    Ring(0,0,115+age*123,A(gold,112*(1-age)),5-4*age);
                }
            }
            if(game.Evolution>=5&&(speed>=12000||s.turbo>0)){
                for(int i=0;i<3;i++)ArcTail(210+i*3,-clock*112+i*120,90,4,i==1?cyan:pink);
            }
        }
        for(int i=0;i<n;i++){
            var gate=g.Save();g.RotateTransform(360*i/n);
            float gl=(float)game.gateLight;
            Glow(174,0,45+gl*24,gold,220);
            Box(160,-20,24,40,9,C(0x702411),C(0x230c0b),C(0xffac18),3);
            Box(162,-19,20,36,7,C(0xfff479),C(0xffee93),C(0xfc8117),2);
            Box(168,-13,7,26,3,C(0xb75212),gold);
            Line(172,-9,172,9,white,2+gl);
            Poly(A(gold,92+gl*88),160,-9,110,0,160,9);
            g.Restore(gate);
        }
        if(!s.low)for(int i=0;i<(int)(90*power);i++){
            float f=(float)((time*(.45+i%10*.087)+i*.618)%1);
            float a=i*137.5f+timeAngle(time)*game.dir+f*50;
            float r=152+f*(56+i%48);
            float x=cos(a)*r,y=sin(a)*r;
            Line(x,y,x+cos(a+55)*f*15,y+sin(a+55)*f*15,A(i%4==0?white:fx,230*(1-f)),1+i%3*.48f);
            if(i%11==0)Spark(x,y,3,white);
        }
        if(game.Evolution>=2&&speed>=1500&&!s.low){
            Glow(0,0,57,fx,160);
            Ring(0,0,35,A(fx,238),3);
            for(int k=0;k<3;k++)Ring(0,0,60,fx,2.5f,clock*240+120*k,60);
        }
        if(game.Evolution>=2&&game.pulse>0&&!s.low){
            float f=(float)game.pulse;
            Ring(0,0,230-170*f,A(fx,200*f),4*f);Glow(0,0,200,fx,(int)(f*160));
        }
        g.Restore(st);
    }
    static float timeAngle(double t){return (float)(t*56%360);}
    public void Background(){
        using(var b=new LinearGradientBrush(new Rectangle(0,0,540,960),C(0x192d43),C(0x0d192a),90))g.FillRectangle(b,0,0,540,960);
    }
}
