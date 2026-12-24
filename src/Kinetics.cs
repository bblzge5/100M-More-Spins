using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
partial class Gpu {
    const string alphabet="+0123456789.万亿億e()-";
    const int cell=64;
    void PrepareRewards(){
        using(var b=new Bitmap(64,64,PixelFormat.Format32bppPArgb)){
            using(var g=Graphics.FromImage(b)){
                g.SmoothingMode=SmoothingMode.AntiAlias;
                var z=new PanelArt{g=g};z.Disc(32,33,31,PanelArt.dark);z.Icon(0,32,31,31,PanelArt.gold);
            }
            Upload(6,b,false);
        }
        using(var b=new Bitmap(cell*alphabet.Length,cell,PixelFormat.Format32bppPArgb)){
            using(var g=Graphics.FromImage(b))
            using(var f=new FontFamily("Microsoft YaHei UI"))
            using(var pen=new Pen(PanelArt.C(0x100c19),8){LineJoin=LineJoin.Round})
            using(var brush=new LinearGradientBrush(new Point(0,12),new Point(0,54),PanelArt.C(0xfff487),PanelArt.C(0xffac06)))
            using(var fmt=new StringFormat(){Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center}){
                g.SmoothingMode=SmoothingMode.AntiAlias;
                for(int i=0;i<alphabet.Length;i++)using(var p=new GraphicsPath()){
                    p.AddString(alphabet[i].ToString(),f,1,45,new Point(i*cell+32,32),fmt);
                    g.DrawPath(pen,p);g.FillPath(brush,p);
                }
            }
            Upload(7,b,false);
        }
        using(var b=new Bitmap(256,256,PixelFormat.Format32bppPArgb)){
            using(var g=Graphics.FromImage(b)){
                g.SmoothingMode=SmoothingMode.AntiAlias;
                new PanelArt{g=g}.Ring(128,128,120,Color.White,5);
            }
            Upload(8,b,false);
        }
        using(var b=new Bitmap(512,512,PixelFormat.Format32bppPArgb)){
            using(var g=Graphics.FromImage(b)){
                g.SmoothingMode=SmoothingMode.AntiAlias;
                var z=new PanelArt{g=g};
                z.Orb(256,256,241,PanelArt.C(0x929aaf),PanelArt.C(0x546180));
                for(int j=0;j<240;j++){
                    double r=j*176.0/256;
                    double f=Math.Exp(-Math.Pow((r-143)/12,2))+.45*Math.Exp(-Math.Pow((r-86)/7,2));
                    z.Ring(256,256,j,PanelArt.A(Color.White,124*f),1.25f);
                }
                z.Ring(256,256,225,PanelArt.A(Color.White,130),3);
            }
            Upload(9,b,false);
        }
    }
    static float Width(char c){return c=='.'?5:c=='+'?14:c=='万'||c=='亿'||c=='億'?19:c=='('||c==')'?7:11;}
    void Number(string text,float x,float y,double alpha,float scale){
        float w=0;foreach(char c in text)w+=Width(c);
        scale=Math.Min(scale,100/w);w*=scale;
        x=Math.Max(6,Math.Min(534-w,x-w/2));
        float h=13*scale;
        uint tint=Col(Color.White,alpha);
        Use(7,false);
        foreach(char c in text){
            int k=alphabet.IndexOf(c);if(k<0)continue;
            float a=k/(float)alphabet.Length,b=(k+1)/(float)alphabet.Length;
            float dx=Width(c)*scale,m=x+dx/2;x+=dx;
            V(m-h,y-h,a,0,tint);V(m+h,y-h,b,0,tint);V(m+h,y+h,b,1,tint);V(m-h,y+h,a,1,tint);
        }
    }
    // Free sparks are integrated in screen space. Once emitted they no longer rotate with the rotor.
    struct Spark {
        public float x,y,vx,vy,age,life,size,shutter;
        public float white;
        public bool shard;
    }
    readonly Spark[] sparks=new Spark[1152];
    int writeSpark;
    uint seed=9483341;
    float Rnd(){seed=unchecked(seed*1664525u+1013904223u);return (seed>>8)/16777216f;}
    void Spray(double angle,int dir,float strength,Color color,int count,float radius){
        float u=Cos(angle),v=Sin(angle);
        double jet=angle+dir*(68+Rnd()*18);
        for(int j=0;j<count;j++){
            float scatter=Rnd()+Rnd()-1;
            double a=jet+scatter*(j%4==0?34:14);
            float speed=(275+Rnd()*730)*(.51f+strength*.82f);
            float offset=Rnd()*11-5;
            bool shard=Rnd()<.135*strength;
            float shine=Rnd()*(shard?.55f:.28f);
            sparks[writeSpark]=new Spark{x=X+u*radius-v*offset,y=Y+v*radius+u*offset,
                vx=Cos(a)*speed,vy=Sin(a)*speed,life=.077f+Rnd()*.18f,
                age=-Rnd()*.059f,white=shine,shard=shard,
                size=shard?1.8f+Rnd()*1.6f:.88f+Rnd()*.80f,shutter=.018f+Rnd()*.034f};
            writeSpark=(writeSpark+1)%sparks.Length;
        }
    }
    // Shared soft tapered stroke for orbiting wind and detached sparks.
    void Streak(float x,float y,float dx,float dy,float w,Color tint,double alpha,bool shard){
        float len=(float)Math.Sqrt(dx*dx+dy*dy+.00001);
        float u=-dy/len*w,v=dx/len*w;
        float ax=x-dx*.13f,ay=y-dy*.13f;
        uint head=Col(tint,alpha),point=Col(Color.White,alpha*(shard?.88:.52));
        uint tail=Col(tint,.12*alpha);
        Use(1,true);
        for(int side=-1;side<=1;side+=2){
            float ox=side*u,oy=side*v;
            V(x+dx*.13f,y+dy*.13f,0,0,0);V(ax+ox,ay+oy,0,0,0);V(ax,ay,0,0,point);V(x,y,0,0,head);
            V(ax,ay,0,0,head);V(ax+ox,ay+oy,0,0,0);V(x-dx+ox*.25f,y-dy+oy*.25f,0,0,0);V(x-dx,y-dy,0,0,tail);
        }
        if(shard||alpha>.48){
            Sprite(2,ax,ay,len*(shard?1.85f:1.5f),w*6.5f,Math.Atan2(dy,dx)*57.29578,Col(tint,.48*alpha),true);
            Light(x,y,w*6,tint,.8*alpha);
        }
    }
    double nextJet;
    void Sparks(Game game,double t,double dt,Color color){
        float k=(float)Math.Min(1,Math.Sqrt(game.Speed.Small/1550));
        if(t>=nextJet&&game.Evolution>=2&&k>.18f&&!game.s.low){
            double a=t*game.dir*213+Rnd()*75;
            Spray(a,game.dir,k,color,(int)(3+10*k),162);
            nextJet=t+.027+Rnd()*.035;
        }
        if(dt>.25||game.s.low||!L.sparks){Array.Clear(sparks,0,sparks.Length);return;}
        float step=(float)dt,drag=(float)Math.Exp(-2.45*dt);
        for(int j=0;j<sparks.Length;j++){
            Spark s=sparks[j];if(s.life==0||s.age>=s.life)continue;
            s.age+=step;
            if(s.age<0){sparks[j]=s;continue;}
            s.x+=s.vx*step;s.y+=s.vy*step;
            s.vx*=drag;s.vy=s.vy*drag+470*step;
            sparks[j]=s;
            float x=s.x,y=s.y;
            double fade=(1-Ramp(.32,1,s.age/s.life))*(1-Ramp(181,222,Math.Abs(y-Y)))*(1-Ramp(228,269,Math.Abs(x-X)));
            if(fade<.01)continue;
            float span=Math.Min(s.shutter,s.age+.005f);
            float dx=s.vx*span,dy=s.vy*span;
            Color tint=Mix(color,Color.White,s.white);
            Streak(x,y,dx,dy,s.size*(float)(.6+.4*fade),tint,fade*(.58+.42*k),s.shard);
        }
    }
    struct Event {
        public long seen;
        public double hit,launch;
        public float x,y,bend;
        public string label;
        public N pending;
    }
    Event[] gatesFX=new Event[12];
    Game owner;
    int previousGates;
    double previousTime;
    float blur;
    static double Ramp(double a,double b,double v){
        double k=Math.Max(0,Math.Min(1,(v-a)/(b-a)));return k*k*(3-2*k);
    }
    void GateEffects(Game game,double t,int gates,double speed,Color color){
        double dt=t-previousTime;
        bool reset=game!=owner||gates!=previousGates||t-previousTime>.3;
        previousTime=t;owner=game;previousGates=gates;
        for(int i=0;i<gates;i++){
            double a=360.0*i/gates;
            float u=Cos(a),v=Sin(a),x=X+175*u,y=Y+175*v;
            Event e=gatesFX[i];
            if(reset)e=new Event{hit=-5,launch=-5,seen=game.strikes[i]};
            if(e.seen!=game.strikes[i]){
                e.seen=game.strikes[i];e.pending+=game.payouts[i];
                if(t-e.hit>.114+i%3*.017){
                    e.hit=t;
                    if(!game.s.low){
                        float k=(float)Math.Min(1,Math.Sqrt(speed/1550));
                        int n=(game.Evolution<2?3:9)+(int)(k*10);
                        Spray(a,game.dir,k,color,Math.Max(4,n*4/Math.Max(4,gates)),165);
                    }
                }
                if(t-e.launch>(gates>6?.69:.445)&&(gates<=4||speed<540||((int)(t*7)+i)%3==0)){
                    e.launch=t;e.x=X+195*u;e.y=Y+192*v;
                    e.bend=(u>=0?1:-1)*(40+18*Sin(i*184+t*150));
                    e.label="+"+e.pending.F(2);e.pending=0;
                }
            }
            gatesFX[i]=e;
            double age=t-e.hit,flash=1-Ramp(.01,.29,age);
            float cx=X+117*u,cy=Y+117*v;
            if(!game.s.low){
                uint tip=Col(PanelArt.C(0xffeca5),.17+flash*.47);
                Use(1,true);V(x-7*v,y+7*u,0,0,tip);V(x+7*v,y-7*u,0,0,tip);V(cx+v,cy-u,0,0,0);V(cx-v,cy+u,0,0,0);
                Beam(x,y,cx,cy,2,Col(Color.White,.4+flash*.6),0);
            }
            if(flash<=0)continue;
            Light(x,y,82,color,.68*flash);
            if(game.s.low)continue;
            float r=(float)(27+67*Math.Sqrt(age/.29));
            Sprite(8,cx,cy,r,r,0,Col(Mix(color,Color.White,.65),.39*flash),true);
            Sprite(2,x,y,104,8,a,Col(Color.White,flash),true);
            for(int j=-2;j<=2;j++){
                float sx=cx+j*12*u,sy=cy+j*12*v;
                float travel=(float)(12+age*(169+52*Cos(j*200)));
                float tx=sx-v*travel*game.dir,ty=sy+u*travel*game.dir;
                Streak(tx,ty,-v*18*game.dir,u*18*game.dir,1.3f,Mix(color,Color.White,.60),flash*.8,false);
            }
        }
        Sparks(game,t,dt,color);
    }
    void Flights(){
        Game g=art.game;double t=art.time;
        double glint=0;
        for(int i=0;i<previousGates;i++){
            Event e=gatesFX[i];double age=t-e.launch;
            if(e.label==null||age<0||age>.85)continue;
            glint=Math.Max(glint,1-Ramp(0,.145,Math.Abs(age-.685)));
            if(L.coins&&age<.697){
                for(int j=4;j>=0;j--){
                    double k=Math.Max(0,(age-j*.019)/.695);
                    float z=(float)(k*k),arc=Sin(k*180);
                    float side=e.x>270?1:-1;
                    float bend=Math.Min(508,Math.Max(32,e.x+side*108+e.bend));
                    float x=e.x+(bend-e.x)*2*z*(1-z)+(211-e.x)*z*z;
                    float y=e.y+(39-e.y)*z-32*arc;
                    if(j>0){if(!g.s.low&&k>0)Sprite(2,x,y,23-j*3,23-j*3,0,Col(PanelArt.gold,1.2-.19*j),true);}
                    else{
                        float size=17+2*Sin(k*180);if(!g.s.low)Light(x,y,42,PanelArt.gold,.46);
                        Sprite(6,x,y,size*(.65f+.35f*Math.Abs(Cos(k*480))),size,12*Sin(k*430),0xffffffff);
                    }
                }
            }
            if(L.numbers&&age<(previousGates>8?.28:.445)&&(!g.s.low||i<2)){
                float y=e.y-(float)(9+age*74);
                if(e.y<238)y=e.y+23+(float)(age*39);
                Number(e.label,e.x,y,1-(previousGates>8?Ramp(.17,.28,age):Ramp(.27,.445,age)),(previousGates>8?.86f:1)+.14f*Sin(Math.Min(180,age*1120)));
            }
        }
        if(glint>0&&L.coins&&!g.s.low){Light(211,39,77,PanelArt.gold,.63*glint);Sprite(2,211,39,69,6,0,Col(Color.White,glint),true);}
    }
    // Clip the original center bearing from the same texture. It stays sharp as the blades blur.
    void Bearing(int id,float radius,double opacity){
        Use(id,false);uint c=Col(Color.White,opacity);
        for(int k=0;k<72;k++){
            float x=radius*Cos(k*5),y=radius*Sin(k*5),u=radius*Cos(k*5+5),v=radius*Sin(k*5+5);
            V(X,Y,.5f,.5f,c);V(X+x,Y+y,.5f+x/360,.5f+y/360,c);
            V(X+u,Y+v,.5f+u/360,.5f+v/360,c);V(X,Y,.5f,.5f,c);
        }
    }
    void Spin(int id,double p,double rpm,double t,int arms,int dir,int evo,Color tint){
        bool low=art.s.low;
        double dt=Math.Max(.001,Math.Min(.1,t-previousTime));
        float target=art.game.grabbed?0:(float)Ramp(164,520,rpm);
        blur+=(target-blur)*(float)(1-Math.Exp(-dt*(target>blur?16:32)));
        double mix=blur;
        if(art.game.grabbed||rpm<1)mix=blur=0;
        int samples=low?3:10;
        double smear=Math.Min(22,rpm*.035);
        double amount=(art.game.grabbed?0:Ramp(30,235,rpm))*.55;
        // Crossfade from a short shutter to a continuous disc to prevent high-speed aliasing.
        if(mix>.001){
            Color paint=Mix(PanelArt.C(0x828997),tint,.26);
            Sprite(9,X,Y,352,352,0,Col(paint,.74*mix));
            for(int j=0;j<3;j++){
                double a=j*120+dir*t*194;
                Ribbon(a,-dir*155,119,31,paint,.28*mix,0,t);
                Ribbon(a,-dir*114,145,4,Color.White,.18*mix,0,t);
            }
        }
        if(amount>0&&mix<.998){
            for(int j=samples;j>=1;j--){
                double offset=smear*j/samples;
                Sprite(id,X,Y,360,360,p-dir*offset,Col(Color.White,amount*(1-mix)/samples));
            }
        }
        Sprite(id,X,Y,360,360,p,Col(Color.White,(1-mix)*(1-amount*.67)));
        Bearing(id,evo<2?44:53,1);
        if(mix>.001){
            for(int i=0;i<4;i++){
                float d=155+i*43;
                Sprite(8,X,Y,d,d,0,Col(PanelArt.sub,mix*(i==3?.095:.055)),true);
            }
        }
    }
}
