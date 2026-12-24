using System;
using System.Drawing;
class MotionChecks {
    static void Test(bool pass,string what){Console.WriteLine((pass?"PASS ":"FAIL ")+what);if(!pass)Environment.Exit(1);}
    static PointF Point(double deg){return new PointF((float)(270+115*Math.Cos(deg*Math.PI/180)),(float)(398+115*Math.Sin(deg*Math.PI/180)));}
    static bool Close(double a,double b){return Math.Abs(Math.IEEERemainder(a-b,360))<.02;}
    public static void Main(){
        Game g=new Game();g.s.phase=-20;g.s.spin=1;
        Grip tap=new Grip(g,Point(-20),0);
        Test(!g.grabbed&&g.Speed>=121,"mouse down preserves momentum");
        g.Step(.06);
        Test(g.s.phase>0&&g.strikes[0]==1,"continues crossing gates while pressed");
        double before=g.Speed.Small;
        tap.End(Point(-18),.06,false);
        Test(g.Speed.Small>before&&g.dir==1,"tap with jitter accelerates");
        tap=new Grip(g,Point(0),.07);g.Step(.05);tap.End(Point(0),.12,false);
        Test(g.Speed>150,"cooldown tap keeps inertia");
        tap=new Grip(g,Point(0),.2);g.Step(.45);before=g.Speed.Small;tap.End(Point(0),.65,false);
        Test(before>0&&Math.Abs(g.Speed.Small-before)<.001,"long stationary click coasts");
        g.dir=-1;tap=new Grip(g,Point(0),.7);g.Step(.02);tap.Cancel();
        Test(g.Speed>0&&g.dir==-1,"lost capture does not brake a tap");
        tap=new Grip(g,Point(0),.8);tap.End(Point(0),.84,false);
        Test(g.dir==-1&&g.Speed>before,"reverse tap keeps direction");
        g=new Game();g.s.spin=1.8;g.s.phase=0;
        tap=new Grip(g,Point(0),0);tap.End(Point(5),.07,false);
        Test(g.Speed>=215&&g.Speed<=g.Limit,"short same-direction flick preserves speed");
        g=new Game();g.s.phase=0;
        var hand=new Grip(g,Point(0),0);
        g.Step(.4);Test(g.s.taps==0&&Close(g.s.phase,0),"stationary press no kick");
        for(int i=1;i<=32;i++){
            hand.Move(Point(-i*30),.4+i*.04);g.Step(.04);
            Test(Close(g.s.phase,-30*i),"fixed pivot "+(-30*i));
        }
        Test(g.s.taps>1,"circles count as strokes");
        hand.Move(Point(-920),1.72);g.Step(.04);Test(Close(g.s.phase,-920)&&g.dir==1,"instant reverse");
        g.Step(.22);hand.End(Point(-920),1.98,false);g.Step(.4);
        Test(Close(g.s.phase,-920)&&g.Speed<=0,"stop and let go");
        g=new Game();g.s.phase=-45;
        hand=new Grip(g,Point(-45),0);hand.Move(Point(-5),.1);g.Step(.1);
        Test(g.s.coins<=0,"drag before gate earns zero");
        hand.Move(Point(10),.18);g.Step(.08);
        Test(g.s.coins>=1&&g.strikes[0]==1,"drag through gate earns once");
        double money=g.s.coins.Small;g.Step(.7);
        Test(g.s.coins.Small==money,"holding still cannot earn");
        hand.Move(Point(-8),1);Test(g.strikes[0]==2,"reverse drag earns once");
        g=new Game();g.s.phase=0;
        hand=new Grip(g,Point(0),0);
        for(int i=1;i<=15;i++){hand.Move(Point(-6*i),i*.01);g.Step(.01);}
        hand.End(Point(-90),.15,false);
        Test(g.dir==-1&&Close(g.s.phase,-90)&&Math.Abs(g.Speed.Small-100)<.02,"100 RPM quarter-turn");
        g.Step(.1);Test(g.s.phase< -90,"inertial direction");
        g.Step(1.8);Test(g.Speed<=0,"finite coast");
        hand=new Grip(g,Point(0),3);hand.End(Point(0),3.05,false);g.Step(.13);
        Test(g.Speed>=50&&g.Speed<=55,"tap adds speed");
        g.s.up[0]=2;g.s.up[5]=2;g.s.phase=15;
        hand=new Grip(g,Point(135),5);hand.Move(Point(175),5.1);g.Step(.5);
        Test(Close(g.s.phase,55)&&g.Speed<=0,"second arm locks even with motor");
        hand.Move(new PointF(270,398),5.7);hand.Move(Point(-25),5.8);
        Test(Close(g.s.phase,-145),"cross center keeps selected blade");
        hand.End(Point(-25),6.1,false);Test(g.Speed>0,"resume motor");
        g=new Game();hand=new Grip(g,Point(-120),0);hand.Move(Point(-30),.01);hand.End(Point(-30),.01,false);
        Test(g.Speed<=125&&g.Speed>=100,"fast single flick");
        hand=new Grip(g,Point(-30),.1);hand.Move(Point(60),.15);hand.End(Point(60),.15,false);
        Test(g.Speed<=g.Limit&&g.Speed>160,"repeat same-direction flick builds momentum");
        hand=new Grip(g,Point(-30),1);hand.Cancel();Test(!g.grabbed,"lost focus");
    }
}
