using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

partial class PanelArt {
    static readonly Bitmap[] parts=new Bitmap[9];
    // Paint once at 3x resolution, then share the illustrated upgrade tiles.
    void Part(int id,float x,float y,float size){
        lock(parts){
            if(parts[id]==null){
                var b=new Bitmap(180,180,PixelFormat.Format32bppPArgb);
                using(var gr=Graphics.FromImage(b)){
                    gr.SmoothingMode=SmoothingMode.AntiAlias;
                    gr.TranslateTransform(90,90);gr.ScaleTransform(3,3);
                    new PanelArt{g=gr}.Illustrate(id);
                }
                parts[id]=b;
            }
            g.DrawImage(parts[id],x-size/2,y-size/2,size,size);
        }
    }
    void Bearing(float x,float y,float r){
        Disc(x,y,r+1,dark);Orb(x,y,r,white,C(0x7c93b6));
        Disc(x,y,r*.68f,C(0x13243c));Orb(x,y,r*.5f,C(0x99c4ed),C(0x364665));
    }
    void Stack(float x,float y,int n){
        for(int i=0;i<n;i++){
            Box(x-11,y-2,22,8,4,C(0xffdd39),C(0x702b0c),C(0xee7800),1.4f);
            Line(x-6,y+1,x-6,y+4,white,2);y-=6;
        }
        var st=g.Save();g.TranslateTransform(x,y+6);g.ScaleTransform(1,.44f);Icon(0,0,0,12,gold);g.Restore(st);
    }
    void Illustrate(int id){
        Color rim=new[]{violet,gold,green,cyan,sub,green,pink,violet,C(0xff6756)}[id];
        Color hot=C(0xff612a),sun=C(0xffd735),mint=C(0x95ff4d);
        Box(-28,-28,56,56,10,C(0x26354a),A(rim,223),C(0x080e1d),2.2f);
        Line(-18,-25,8,-25,A(white,70),1);
        switch(id){
            case 0:
                g.RotateTransform(54);
                Line(0,-14,0,14,dark,18);Line(0,-14,0,14,hot,15);Line(-3,-14,-3,14,gold,6);
                Bearing(0,-14,6);Bearing(0,14,6);Bearing(0,0,9);break;
            case 1:
                Poly(A(gold,156),-20,0,12,-9,12,9);
                Box(5,-18,14,36,6,sun,C(0x691c12),hot,2);Line(10,-13,10,12,white,3);
                Icon(0,-9,1,12,gold);Spark(-2,-12,5,white);break;
            case 2:
                Stack(-8,12,4);Stack(9,14,2);Path(C(0x155e3b),7,10,0,10,-15);
                Line(10,0,10,-14,mint,5);Poly(mint,10,-21,0,-10,20,-10);Spark(-14,-11,5,white);break;
            case 3:
                Ring(-7,-8,10,cyan,2,96,248);Ring(-7,-8,15,blue,2,135,196);
                g.RotateTransform(-32);
                for(int i=0;i<4;i++){float x=i*6-8;float y=i==0?-15:i*2-4;
                    Line(x,y,x,11,dark,9);Line(x,y,x,11,white,6);}
                Line(-15,5,-6,15,white,7);Box(-10,3,23,17,6,white,Color.Empty,C(0x81b6eb));break;
            case 4:
                Bearing(0,0,21);Disc(0,0,17,dark);Bearing(0,0,9);
                for(int i=0;i<9;i++){Orb(0,-13,3.4f,white,blue);g.RotateTransform(40);}
                Spark(-13,-13,5,white);break;
            case 5:
                Ring(0,0,17,mint,4,20,278);Poly(mint,21,-5,6,-6,16,-19);
                Icon(2,0,1,12,sun);break;
            case 6:
                g.RotateTransform(-39);Line(0,18,0,-9,dark,10);Line(0,18,0,-9,hot,7);
                Box(-17,-16,33,15,3,white,dark,C(0x6385b2),2);Line(-11,-12,10,-12,white,2);
                Line(-11,-15,-11,-3,blue,4);Spark(17,-6,6,sun);break;
            case 7:
                Orb(0,0,21,white,violet);Disc(0,0,18,C(0x2c1757));
                for(int i=0;i<7;i++){Poly(cyan,0,-3,-4,-10,1,-17,8,-14);g.RotateTransform(360f/7);}
                Bearing(0,0,7);Disc(0,0,4,hot);break;
            case 8:
                Disc(0,4,21,dark);
                for(int i=0;i<6;i++)Ring(0,5,16,i<3?sun:i==3?C(0xff9428):C(0xff422b),9,166+i*35,32);
                Poly(white,-3,2,15,-10,2,8);Bearing(0,5,6);Line(-9,16,9,16,cyan,3);break;
        }
    }
}
