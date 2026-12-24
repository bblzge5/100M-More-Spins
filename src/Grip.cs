using System;
using System.Drawing;

// Screen-space angles increase clockwise. Keep the picked point under the pointer
// even when the cursor wraps past +/-180 degrees or the mouse leaves the window.
public sealed class Grip {
    public const int X=270,Y=398;
    const double centerRadius=17,window=.095,stop=.115;
    readonly PointF origin;
    readonly double down;
    readonly Game game;
    readonly int oldDir;
    double oldSpin;
    bool finished;
    double angle,lastMotion,arc,previous,clock,paidArc;
    bool anchored,moved,hasMovedArm;
    double offset;
    struct Sample { public double t,a; }
    readonly Sample[] samples=new Sample[128];
    int n;
    public bool Dragging{get{return moved;}}
    public bool Tap(double now){return !moved&&now-down<.30;}
    public Grip(Game owner,PointF p,double now){
        game=owner;origin=p;down=previous=clock=lastMotion=now;
        oldDir=game.dir;
        anchored=Polar(p,out angle);
        // A press remains a possible tap. Free rotation continues until a real drag.
        Remember(now);
    }
    static bool Polar(PointF p,out double result){
        double x=p.X-X,y=p.Y-Y;
        result=Math.Atan2(y,x)*180/Math.PI;
        return x*x+y*y>=centerRadius*centerRadius;
    }
    static double Wrap(double degrees){
        return degrees-360*Math.Floor((degrees+180)/360);
    }
    double Nearest(double a){
        double gap=360.0/Math.Max(3,game.Arms),best=Wrap(a-game.s.phase);
        for(int i=1;i<game.Arms;i++){
            double d=Wrap(a-game.s.phase-gap*i);
            if(Math.Abs(d)<Math.Abs(best))best=d;
        }
        return best;
    }
    void Pick(PointF p,double a){
        double dx=p.X-X,dy=p.Y-Y;
        double d=Nearest(a);
        offset=a-game.s.phase;
        if(dx*dx+dy*dy<42*42||Math.Abs(d)>=24)offset-=d;
    }
    void Remember(double now){
        samples[n%128]=new Sample{t=now,a=arc};n++;
    }
    double Velocity(double now){
        if(n<2||now-lastMotion>=stop)return 0;
        double target=lastMotion-window;
        Sample basePoint=samples[(n-1)%128];
        for(int j=n-2;j>=Math.Max(0,n-128);j--){
            Sample v=samples[j%128];
            if(v.t<target){
                if(basePoint.t>target&&basePoint.t>v.t){
                    basePoint.a=v.a+(basePoint.a-v.a)*(target-v.t)/(basePoint.t-v.t);
                    basePoint.t=target;
                }
                break;
            }
            basePoint=v;
        }
        double decay=Math.Max(0,Math.Min(1,(stop-(now-lastMotion))/.085));
        return (arc-basePoint.a)/(6*Math.Max(.016,lastMotion-basePoint.t))*decay;
    }
    public void Move(PointF p,double now){
        if(finished)return;
        double a;
        bool outside=Polar(p,out a);
        double dx=p.X-origin.X,dy=p.Y-origin.Y;
        if(!moved){
            if(!outside||dx*dx+dy*dy<36)return;
            if(!anchored){angle=a;anchored=true;n=0;Remember(now);return;}
            if(Math.Abs(Wrap(a-angle))<3)return;
            moved=true;
            oldSpin=game.s.spin;
            Pick(origin,angle);
            game.grabbed=true;game.s.spin=0;game.handRPM=0;game.handAge=0;
        }
        if(!outside){
            anchored=false;n=0;game.handRPM=0;
            return;
        }
        game.s.phase=Wrap(a-offset);
        if(!anchored){
            angle=a;previous=lastMotion=clock=now;anchored=true;Remember(now);return;
        }
        double delta=Wrap(a-angle);

        angle=a;
        if(Math.Abs(delta)<.00001)return;
        if(now-previous>stop&&n>1){n=0;Remember(now-.04);}
        if(hasMovedArm&&Math.Abs(delta)>.45&&Math.Sign(delta)!=game.dir&&n>1){
            n=0;Remember(Math.Max(now-.07,previous));
        }
        previous=lastMotion=now;
        arc+=delta;Remember(now);
        game.dir=delta<0?-1:1;
        game.handRPM=Math.Min(game.Limit.Small,Math.Abs(Velocity(now)));
        game.handAge=0;
        paidArc+=Math.Abs(delta);
        if(!hasMovedArm||paidArc>=120){
            hasMovedArm=true;
            game.Stroke(1);
            paidArc=0;
        }
        // Cap paid turns, not the pointer angle. A fast sweep still tracks 1:1.
        double duration=Math.Min(.1,Math.Max(0,now-clock));clock=now;
        double turns=Math.Min(Math.Abs(delta)/360,game.Limit.Small*duration/60);
        if(game.race>0)game.grippedTurns+=turns;
        game.Sweep(game.s.phase-delta,delta,turns,1,true);
    }
    public void End(PointF p,double now,bool buySocket){
        if(finished)return;
        Move(p,now);finished=true;
        if(!moved){
            if(Tap(now)){
                if(buySocket)game.Buy(0,1);else game.Kick(Game.TapForce,game.dir);
            }
            return;
        }
        game.grabbed=false;
        double v=anchored?Velocity(now):0;
        if(Math.Abs(v)<2){
            game.s.spin=now-lastMotion<stop&&Math.Abs(arc)<12?oldSpin:0;
            if(game.s.spin>0)game.dir=oldDir;
            return;
        }
        game.dir=v<0?-1:1;
        // A single starting flick is around 100 RPM. Better parts raise the launch speed.
        double rpm=Math.Abs(v);
        if(rpm>100)rpm=100+24*(1-Math.Exp(-(rpm-100)/55));
        double launch=rpm/122;
        if(game.dir==oldDir&&now-down<.35)launch+=oldSpin;
        game.s.spin=launch;
        game.ClampHand();
        game.Check();
    }
    public void Cancel(){
        if(finished)return;
        finished=true;
        if(!moved)return;
        game.grabbed=false;game.handRPM=0;
        game.s.spin=oldSpin;game.dir=oldDir;game.ClampHand();
    }
}
