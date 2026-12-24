using System;
using System.Drawing;

partial class Gpu {
    const float X=270,Y=398;
    void Light(float x,float y,float size,Color c,double alpha){
        Sprite(2,x,y,size,size,0,Col(c,alpha),true);
    }
    // A continuous, tapered strip with soft falloff either side of a white-hot core.
    void Ribbon(double start,double sweep,float radius,float half,Color color,double opacity,double wave,double time){
        Use(1,true);
        int slices=(int)(Math.Abs(sweep)/2)+4;
        float px=0,py=0,pdx=0,pdy=0;
        uint prev=0;
        for(int k=0;k<=slices;k++){
            double q=(double)k/slices,deg=start+sweep*q;
            float u=Cos(deg),v=Sin(deg);
            float r=radius+(float)(wave*(Sin(3*deg+time*245)+.58*Sin(7*deg-time*336)));
            float width=half*(float)(1-q*.8);
            float x=X+r*u,y=Y+r*v,dx=u*width,dy=v*width;
            uint next=Col(color,opacity*(1-q)*(1-q*.6)*Math.Min(1,q*11));
            if(k>0){
                V(px-pdx,py-pdy,0,0,0);V(px,py,0,0,prev);V(x,y,0,0,next);V(x-dx,y-dy,0,0,0);
                V(px,py,0,0,prev);V(px+pdx,py+pdy,0,0,0);V(x+dx,y+dy,0,0,0);V(x,y,0,0,next);
            }
            px=x;py=y;pdx=dx;pdy=dy;prev=next;
        }
    }
    void Band(float u,float v,float a,float b,float r,float s,float h,float k,uint c,uint d){
        V(X+u*r,Y+v*r,0,0,c);V(X+a*s,Y+b*s,0,0,c);
        V(X+a*k,Y+b*k,0,0,d);V(X+u*h,Y+v*h,0,0,d);
    }
    float Flow(double a,double t){
        return 5*Sin(a*7-t*668)+3*Sin(a*13-t*1140)+2*Sin(a*21-t*1780)+Sin(a*39+t*1450);
    }
    void Corona(double time,Color color,double weight,double fire){
        if(weight<.004)return;
        Use(1,true);
        Color amber=PanelArt.C(0xff6421);
        float wide=(float)fire;
        float u=1,v=0,noise=Flow(0,time),r=160+noise*.3f;
        uint core=Col(Color.White,weight*(.40+.38*fire)),hot=Col(color,weight*.85);
        uint flame=Col(amber,weight*fire*.94);
        for(int i=1;i<=240;i++){
            double angle=i*1.5;float a=Cos(angle),b=Sin(angle),f=Flow(angle,time),s=160+f*.3f;
            Band(u,v,a,b,r-41,s-41,r-2,s-2,0,Col(color,.54*weight));
            Band(u,v,a,b,r-2,s-2,r+2,s+2,core,core);
            Band(u,v,a,b,r+2,s+2,r+14,s+14,hot,0);
            float l=r+10+wide*(8+noise),m=s+10+wide*(8+f);
            Band(u,v,a,b,r+3,s+3,l,m,hot,flame);
            Band(u,v,a,b,l,m,l+19+noise,m+19+f,flame,0);
            u=a;v=b;r=s;noise=f;
        }
    }
    void Atmosphere(double t,double rpm,int dir,int evo,float power,Color color){
        double glow=Ramp(10,170,rpm),fast=Ramp(135,680,rpm);
        if(glow==0)return;
        Color white=Color.White;
        // Acceleration builds a field of tangential wind streaks, with no per-frame random jitter.
        for(int i=0;i<(evo<2?17:44);i++){
            double age=(i*.618034+t*(.71+i%9*.083))%1;
            double a=i*137.507+dir*(age*(49+power*94)+t*37);
            float r=(float)(177+i%8*5+age*12);
            double shine=glow*Math.Sin(age*Math.PI)*(.15+fast*.58);
            if(i%4==0)Ribbon(a,-dir*(26+27*power),r,1.8f,color,shine,0,t);
            else{
                float x=X+r*Cos(a),y=Y+r*Sin(a);
                double b=a-dir*(74+i%4*6);
                float len=12+i%7*3+(float)fast*15;
                Streak(x,y,-Cos(b)*len,-Sin(b)*len,1.45f,Mix(color,white,.24),shine,false);
            }
        }
        if(evo<2)return;
        double heat=evo<3?0:Ramp(1150,1550,rpm);
        double electric=evo<4?0:Ramp(2790,3170,rpm);
        double blast=evo<5?0:Ramp(5480,6130,rpm);
        double weight=(.39*fast+.61*heat)*(1-.43*electric);
        double fire=heat*(1-electric);
        Corona(t*dir,color,weight,fire);
        for(int j=0;j<5;j++){
            double a=j*72+t*dir*(139+power*90);
            Ribbon(a,-dir*116,165,10,color,weight*.79,3,t*dir);
            Ribbon(a,-dir*96,161,3,white,weight*.73,3,t*dir);
            if(fire>.01){
                Ribbon(a,-dir*87,173,18,PanelArt.C(0xff7821),fire,6,t*dir);
                Ribbon(a+8,-dir*78,168,7,PanelArt.gold,fire,6,t*dir);
            }
        }
        if(electric>.01){
            for(int j=0;j<5;j++){
                double a=j*72+dir*t*187;
                float x=X+Cos(a)*161,y=Y+Sin(a)*161;
                for(int k=1;k<=26;k++){
                    double b=a-dir*k*1.9;
                    float r=161+Sin(k*137+j*241+t*945)*5+Sin(k*39-t*891)*3;
                    float nx=X+Cos(b)*r,ny=Y+Sin(b)*r;
                    double op=electric*(1-k/27.0);
                    Beam(x,y,nx,ny,8,Col(color,.47*op),Col(color,.44*op));
                    Beam(x,y,nx,ny,1.8f,Col(white,op),Col(white,op));
                    x=nx;y=ny;
                }
            }
        }
        if(blast>.005)for(int i=0;i<3;i++){
            double age=(t*.82+i/3.0)%1;
            float d=(float)(333+145*age);
            Sprite(8,X,Y,d,d,0,Col(color,blast*.32*(1-age)),true);
            Ribbon(i*120-dir*t*221,dir*163,190,5,white,blast*.9,3,t);
        }
        if(evo>=6&&rpm>12000)for(int i=0;i<3;i++){
            double a=i*120-dir*t*123;
            Ribbon(a,dir*126,195,10,color,.8,11,t);
            Ribbon(a,dir*119,195,3,white,.95,11,t);
        }
    }
    static Color Mix(Color a,Color b,double f){
        return Color.FromArgb((int)(a.R+(b.R-a.R)*f),(int)(a.G+(b.G-a.G)*f),(int)(a.B+(b.B-a.B)*f));
    }
    void Scene(){
        Game game=art.game;Save s=game.s;
        double t=art.time,p=s.phase,rpm=game.Speed.Small;
        int evo=game.Evolution,arms=game.Arms,gates=game.Gates,dir=game.dir;
        float power=(float)Math.Min(1,Math.Log10(1+rpm/23)/1.52);
        Color white=Color.White,fx=evo<2?PanelArt.sub:PanelArt.edges[s.skin];
        if(evo>=3)fx=Mix(fx,PanelArt.C(0xff8227),Ramp(1100,1500,rpm));
        if(evo>=4)fx=Mix(fx,PanelArt.C(0x38beff),Ramp(2790,3170,rpm));
        if(evo>=5)fx=Mix(fx,PanelArt.C(0xc3e7ff),Ramp(5480,6130,rpm));
        if(evo>=6)fx=Mix(fx,PanelArt.violet,Ramp(10100,12000,rpm));
        if(evo>=7)fx=Mix(fx,s.turbo>0?PanelArt.pink:PanelArt.gold,Ramp(85000,100000,rpm));
        int rotor=Prepare(arms,s.skin);
        Sprite(2,X,Y+12,620,620,0,Col(Color.Black,.48));
        double fade=1-Ramp(180,635,rpm);
        if(arms<3)for(int i=arms;i<3;i++){
            double a=p+120*i;
            Sprite(3,X+115*Cos(a),Y+115*Sin(a),256,256,0,Col(white,fade));
        }
        if(!s.low&&rpm>3){
            Light(X,Y,642,fx,power*(evo<2?.14:.34));
            for(int j=0;j<arms&&fade>.01;j++){
                double a=p+j*360.0/Math.Max(3,arms);
                double len=-dir*(44+power*106),alpha=power*fade;
                Ribbon(a,len,137,evo==0?7:18,fx,alpha*(evo==0?.54:1),1,t);
                Ribbon(a,len,157,2.4f,white,alpha*.92,0,t);
                if(evo>=1)Ribbon(a,len*.71,115,4,white,alpha*.63,1,t);
                if(evo>=2)Ribbon(a,len,88,26,fx,alpha*.78,3,t);
            }
        }
        Spin(rotor,p,rpm,t,arms,dir,evo,fx);
        if(!s.low){
            Atmosphere(t,rpm,dir,evo,power,fx);
            if(game.kickFlash>0){
                float r=(float)(102+165*(1-game.kickFlash));
                Sprite(8,X,Y,r,r,0,Col(fx,game.kickFlash*.35),true);
            }
            double flash=Math.Max(game.eruption,game.pulse);
            if(flash>0){
                float d=120+321*(float)Math.Sqrt(1-flash);
                Sprite(8,X,Y,d,d,0,Col(fx,flash*.68),true);
                for(int j=0;j<32;j++){
                    double a=j*137.51+dir*(1-flash)*29;
                    float r=d*.5f+j%5*4;
                    Sprite(2,X+Cos(a)*r,Y+Sin(a)*r,66,7,a,Col(j%3==0?white:fx,flash*.72),true);
                }
            }
        }
        for(int i=0;i<gates;i++){
            double a=360.0*i/gates;
            Sprite(4,X+175*Cos(a),Y+175*Sin(a),40,56,a,0xffffffff);
        }
        GateEffects(game,t,gates,rpm,fx);
    }
}
