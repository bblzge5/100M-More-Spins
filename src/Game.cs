using System;
using System.Linq;
using B = System.Numerics.BigInteger;

public class Save {
    public N coins, run, total, turns, peak;
    public B[] up=new B[9], skill=new B[9];
    public B level=1, gems, breakthroughs, tier, arena, taps, comboBest, boosts, quests;
    public double spin, energy, turbo, phase=-120;
    public int title, medals, skin;
    public bool low, autoBuy;
    public long utc;
    public Save Clone(){
        var copy=(Save)MemberwiseClone();copy.up=(B[])up.Clone();copy.skill=(B[])skill.Clone();return copy;
    }
}
public class Game {
    public Save s=new Save();
    public Game Copy(){
        var copy=(Game)MemberwiseClone();copy.s=s.Clone();return copy;
    }
    public string notice="";
    public double eruption,kickFlash,toast, pulse, chainTime, race, gateLight;
    public B combo;
    public int dir=1;
    public N raceTurns,grippedTurns;
    public static string[] names={"旋臂","金币门","金币价值","拨动力度","磁悬轴承","自动拨动","合金锻造","涡轮引擎","转速上限"};
    public static string[] desc={"每转多扫一轮金币门","每臂每转多收一次","过门收益 ×1.22","提升轻点与甩动转速","降低摩擦，转速 ×1.06","持续驱动陀螺过门","过门收益 ×1.48","转速 ×1.17，充能加快","提高本轮最高转速"};
    public static int[] price={10,140,30,5,190,350,35000,160000,20};
    public static int[] slope={1950,1470,465,375,520,580,1140,1100,410};
    public static int[] req={1,2,1,1,3,3,5,7,1};
    public static string[] node={"点火","聚金","永动","连锁","炼金","磁轴","脉冲","奇点","回响"};
    public static string[] effect={"手动拨动强度 ×1.26","全部过门收益 ×1.20","自动转速 ×1.26","连击加成系数 +1%","旋臂总收益 ×1.23","离线收益 ×1.41","涡轮收益 ×1.51","全局产出 ×1.78","擂台过关奖励 +2 星晶"};
    public static string[] titles={"初航者","流光追手","赤焰之心","音障粉碎者","零界行者","亿万星尘","永夜冠军","星轨编织者","超新星","群星之主","极昼","时空领航员","无尽之环"};
    public static string[] goals={"完成 20 连击","达到 1,500 转/分","达到 6,000 转/分","通过第 1 层擂台","累计获得 1 亿金币","通过第 5 层擂台","投入 12 级技能","首次重生","累计获得 1e20 金币","累计启动 20 次涡轮","累计转动 1 亿圈","完成第 10 次重生"};
    public B[] U{get{return s.up;}}
    B[] K{get{return s.skill;}}
    public static readonly int[] stages={1,3,5,7,9,12,15,18};
    public static readonly string[] styles={"素色旋臂","金属轴承","流光轮毂","烈焰环","雷霆电弧","星裂光轨","脉冲波","日冕喷流"};
    public int Evolution{
        get{int i=0;while(i+1<stages.Length&&s.level>=stages[i+1])i++;return i;}
    }
    public int Shell{get{return Math.Min(Evolution,2);}}
    public string NextStyle{
        get{int i=Evolution+1;return i>=stages.Length?"已解锁全部旋转特效":stages[i]+" 级解锁"+styles[i];}
    }
    public void Say(string t){notice=t;toast=2.35;}
    public N Inflation{get{return N.Growth(940,B.Max(0,s.tier-1));}}
    public N Price(int i){
        if(i==0&&U[0]<2)return Inflation*(U[0]==0?10:65);
        return Inflation*(i==0?1800:price[i])*N.Growth(slope[i],i==0?U[i]-2:U[i]);
    }
    public N Cost(int i,B count){
        if(count<=0)return 0;
        if(i==0&&U[0]<2 && count>1) {
            N cost=Price(i);
            U[0]++;cost+=Cost(i,count-1);U[0]--;return cost;
        }
        if(count==1)return Price(i);
        return Price(i)*(N.Growth(slope[i],count)-1)/(N.Growth(slope[i],1)-1);
    }
    public B Can(int i,int mode){
        if(s.level<req[i]||s.coins<Price(i))return 0;
        if(mode==1)return 1;
        B lo=1,hi=mode==10?11:(s.coins.e+2)*4+5;
        while(hi>lo+1){B mid=(hi+lo)/2;if(Cost(i,mid)<=s.coins)lo=mid;else hi=mid;}
        return lo;
    }
    public bool Buy(int i,int mode,bool quiet=false){
        B n=Can(i,mode);
        if(n<=0){if(!quiet)Say(s.level<req[i]?"达到等级 "+req[i]+" 后解锁":"还差 "+(Price(i)-s.coins).F(2)+" 金币");return false;}
        s.coins-=Cost(i,n);U[i]+=n;
        if(i==8){
            eruption=1;
            if(!quiet)Say("转速上限突破  ·  "+Limit.F(0)+" 转 / 分");
        }
        else if(!quiet){Say(i==3?"拨力提升  ·  轻点 +"+TapRPM.F(0)+" 转 / 分":names[i]+"  +"+N.Short(n));pulse=1;}
        return true;
    }
    public B SkillPrice(int i){return (i/3+1)*(2+K[i]);}
    public bool Open(int i){return i<3||K[i-3]>0;}
    public void Learn(int i){
        if(!Open(i)){Say("先点亮上方的「"+node[i-3]+"」");return;}
        if(s.gems<SkillPrice(i)){Say("通过目标、成就与擂台获得星晶");return;}
        s.gems-=SkillPrice(i);K[i]++;Say(node[i]+"  ·  等级 "+N.Short(K[i]));pulse=1;Check();
    }
    public N Prestige{get{return N.Ten(s.tier);}}
    public N Need{get{return N.Growth(1120,s.tier)*1e8;}}
    public B Reward{get{return 12+3*B.Max(0,s.run.e-Need.e);}}
    public void Reset(){
        if(s.run<Need)return;
        s.gems+=Reward;s.tier++;s.up=new B[9];s.up[5]=1;s.run=s.coins=0;
        s.spin=s.energy=s.turbo=race=chainTime=cooldown=0;combo=0;pulse=1;
        Say("重生完成  ·  永久产出 ×"+Prestige.F());Check();
    }
    public double Drag{get{return .065+.505/(1+.24*Math.Min(1000,(double)U[4]));}}
    public N Motor{get{return U[5]==0?0:N.Growth(100,K[2])*(1.15+Math.Min(12,(double)U[5])*.21);}}
    public N BaseRPM{get{return 122*N.Growth(53,U[3])*N.Growth(26,U[4])*N.Growth(30,U[5])*N.Growth(68,U[7]);}}
    public N LimitAt(B level){
        if(level<6)return new int[]{240,360,540,810,1200,1800}[(int)level];
        N raw=2700*N.Growth(176,level-6);
        return raw<1e10?Math.Floor(raw.Small+.5):raw;
    }
    public N Limit{get{return LimitAt(U[8]);}}
    public bool AtLimit{get{return Speed>=Limit;}}
    N Raw(double momentum,bool turbo){
        return BaseRPM*(momentum*N.Growth(100,K[0])+Motor)*(turbo?2.5:1);
    }
    public N RPM(double momentum,bool turbo){
        N raw=Raw(momentum,turbo),cap=Limit;
        return raw>cap?cap:raw;
    }
    public bool grabbed;
    public double handRPM,handAge;
    public void ClampHand(){
        N scale=BaseRPM*N.Growth(100,K[0])*(s.turbo>0?2.5:1);
        s.spin=Math.Min(s.spin,((Limit-Raw(0,s.turbo>0))/scale).Small);
    }
    // The linear bearing drag reaches zero in finite time. Integrate the capped,
    // coasting and stopped parts independently so earnings do not depend on FPS.
    N Average(double dt,bool boost){
        N cap=Limit,idle=RPM(0,boost);
        if(idle>=cap||s.spin<=0)return idle;
        N factor=BaseRPM*N.Growth(100,K[0])*(boost?2.5:1);
        double ceiling=((cap-idle)/factor).Small;
        double atCap=Math.Max(0,Math.Min(dt,(s.spin-ceiling)/Drag));
        double moving=Math.Max(0,Math.Min(dt,s.spin/Drag)-atCap);
        double average=Math.Max(0,s.spin-Drag*(atCap+.5*moving));
        return idle+(cap-idle)*(atCap/dt)+factor*(average*moving/dt);
    }
    public N Speed{get{return grabbed?(N)(handRPM*Math.Max(0,Math.Min(1,(.115-handAge)/.085))):RPM(s.spin,s.turbo>0);}}
    public N Value{get{return Prestige*N.Growth(86,U[2])*N.Growth(170,U[6])*N.Growth(80,K[1])*N.Growth(90,K[4])*N.Growth(250,K[7]);}}
    static N Root(B b){
        N x=N.From(b);return new N(Math.Sqrt(x.m*(x.e.IsEven?1:10)),x.e/2);
    }
    public N PerTurn(bool turbo,B streak){
        return Value*N.From((U[0]+1)*(U[1]+1))*(1+N.From(K[3]+3)*Root(streak)*.01)*(turbo?N.Growth(180,K[6])*2:1);
    }
    public N Rate{get{return Speed*PerTurn(s.turbo>0,combo)/60;}}
    public static N LevelNeed(B l){return 10*N.Growth(850,l-1);}
    public N LevelTarget{get{return LevelNeed(s.level);}}
    public N Quest{get{return 10*N.Growth(620,s.quests);}}
    public B QuestGift{get{return 2+s.quests/5;}}
    public void Claim(){
        if(s.total<Quest){Say("继续旋转，累计赚取 "+Quest.F()+" 金币");return;}
        B reward=0,n=0;
        while(s.total>=Quest && n<100){reward+=QuestGift;s.quests++;n++;}
        s.gems+=reward;Say("目标达成  ×"+n+"    星晶 +"+N.Short(reward));pulse=1;
    }
    public const double TapForce=.50;
    public N TapRPM{get{return BaseRPM*TapForce*N.Growth(100,K[0])*(s.turbo>0?2.5:1);}}
    public double TapDelay{get{return .2/(1+.14*(double)U[3]);}}
    public double cooldown,elapsed;
    // Each gate publishes the exact amount credited and a sequence number for animation.
    public long[] strikes=new long[12];
    public N[] payouts=new N[12];
    public N PerGate(bool boost,B streak){
        return PerTurn(boost,streak)/(Arms*Gates);
    }
    public N Sweep(double start,double arc,N turns,N factor,bool animate){
        if(arc==0||turns<=0)return 0;
        int arms=Arms,gates=Gates;
        int sign=arc<0?-1:1;
        N value=PerGate(animate&&s.turbo>0,animate?combo:0)*factor;
        N total=0;
        // Split whole revolutions from the final arc, without looping over RPM.
        double span=Math.Abs(arc)/360;
        N laps=turns.e>=13?turns:Math.Floor(span);
        double part=turns.e>=13?0:span-Math.Floor(span);
        for(int i=0;i<gates;i++){
            int extra=0;
            for(int j=0;j<arms;j++){
                double from=sign*(start/360+j/(double)Math.Max(3,arms)-i/(double)gates);
                extra+=(int)(Math.Floor(from+part+1e-10)-Math.Floor(from+1e-10));
            }
            N hits=laps*arms+extra;
            if(hits<=0)continue;
            N award=value*hits;total+=award;
            if(animate){strikes[i]++;payouts[i]=award;gateLight=1;}
        }
        Credit(total,turns);
        return total;
    }
    N Rotate(N turns,N factor,bool animate){
        if(turns<=0)return 0;
        double arc=dir*(turns.e>=13?360:turns.Small*360);
        N gain=Sweep(s.phase,arc,turns,factor,animate);
        s.phase=(s.phase+arc%360)%360;
        return gain;
    }
    public void Kick(double force,int sign){
        if(grabbed||cooldown>1e-7)return;
        dir=sign;s.spin+=force;
        ClampHand();Stroke(force);
    }
    public void Stroke(double force){
        if(cooldown>1e-7)return;
        cooldown=TapDelay;
        s.taps++;
        combo=chainTime>0?combo+1:1;chainTime=1.45;
        s.comboBest=B.Max(combo,s.comboBest);
        s.energy=Math.Min(100,s.energy+1.5*force);
        kickFlash=1;
        Check();
    }
    public void Boost(){
        if(s.turbo>0)return;
        if(s.energy<100){Say("拨动陀螺或持续旋转，蓄满后启动");return;}
        s.turbo=9;s.boosts++;s.energy=0;if(!grabbed){s.spin+=3;ClampHand();}pulse=1;Check();
        Say("涡轮启动  ·  动力 ×2.5   每转收益翻倍");
    }
    public N ArenaNeed{get{return 85*N.Growth(255,s.arena);}}
    public B ArenaGift{get{return 5+s.arena+2*K[8];}}
    public void Race(){if(race>0)return;race=20;raceTurns=grippedTurns=0;Say("20 秒内转满 "+ArenaNeed.F(1)+" 圈");}
    public bool Has(int i){return i==0||(s.medals&(1<<(i-1)))!=0;}
    public N NextSpeed{get{return 12000*N.Ten(s.breakthroughs);}}
    public void Check(){
        N sp=Speed;
        if(sp>s.peak)s.peak=sp;
        if(s.peak>=NextSpeed){
            B old=s.breakthroughs;s.breakthroughs=s.peak.e-4+(s.peak.m>=1.2?1:0);
            if(s.breakthroughs<=old)s.breakthroughs=old+1;
            B gift=(s.breakthroughs-old)*6;s.gems+=gift;pulse=1;
            Say("突破转速纪录   ·   星晶 +"+N.Short(gift));
        }
        bool[] pass={s.comboBest>=20,s.peak>=1500,s.peak>=6000,s.arena>=1,s.total>=1e8,s.arena>=5,K.Aggregate(B.Zero,(a,b)=>a+b)>=12,s.tier>0,s.total>=N.Ten(20),s.boosts>=20,s.turns>=1e8,s.tier>=10};
        for(int i=0;i<pass.Length;i++)if(pass[i]&&!Has(i+1)){
            s.medals|=1<<i;s.gems+=4+i;pulse=1;Say("限定称号「"+titles[i+1]+"」  星晶 +"+(4+i));
        }
    }
    public void Credit(N coins,N turns){
        s.coins+=coins;s.total+=coins;s.run+=coins;s.turns+=turns;
        if(s.total>=LevelTarget){
            B old=s.level;int previous=Evolution;
            s.level=2+(s.total.e-1)*1000/850;
            while(s.total>=LevelTarget)s.level++;
            s.gems+=s.level-old;pulse=1;
            if(Evolution>previous){Say("Lv."+N.Short(s.level)+"   解锁「"+styles[Evolution]+"」  星晶 +"+N.Short(s.level-old));toast=3;}
            else Say("等级提升至 "+N.Short(s.level)+"   星晶 +"+N.Short(s.level-old));
        }
    }
    // 对衰减速度解析积分，帧率不会改变总收益。离线按自动驱动的 65% 结算。
    public N Offline(double seconds){
        N turns=RPM(0,false)*seconds/60;
        N income=Rotate(turns,.65*N.Growth(150,K[5]),false);
        s.spin=Math.Max(0,s.spin-Drag*seconds);s.turbo=Math.Max(0,s.turbo-seconds);
        Check();return income;
    }
    public int Arms{get{return (int)B.Min(6,U[0]+1);}}
    public int Gates{get{return (int)B.Min(12,U[1]+1);}}
    public double autoTime;
    public void Step(double dt){
        if(dt<=0)return;
        if(dt>5){cooldown=0;elapsed+=dt;Offline(dt);race=0;combo=0;chainTime=0;return;}
        if(s.turbo>0&&s.turbo<dt){double left=dt-s.turbo;Step(s.turbo);Step(left);return;}
        if(race>0&&race<dt){double left=dt-race;Step(race);Step(left);return;}
        if(chainTime>0&&chainTime<dt){double left=dt-chainTime;Step(chainTime);Step(left);return;}
        eruption=Math.Max(0,eruption-dt*.9);kickFlash=Math.Max(0,kickFlash-dt*3.5);
        cooldown=Math.Max(0,cooldown-dt);elapsed+=dt;
        pulse=Math.Max(0,pulse-dt*1.6);toast-=dt;gateLight=Math.Max(0,gateLight-dt*4);
        bool boost=s.turbo>0;
        handAge+=dt;
        N rpm=grabbed?0:Average(dt,boost);
        N turns=rpm*dt/60;
        Rotate(turns,1,true);
        if(!grabbed)s.spin=Math.Max(0,s.spin-Drag*dt);
        chainTime=Math.Max(0,chainTime-dt);if(chainTime==0)combo=0;
        s.turbo=Math.Max(0,s.turbo-dt);
        if(!boost&&rpm>1)s.energy=Math.Min(100,s.energy+dt*(1.25+Math.Min(30,(double)U[7])*.35));
        if(race>0){
            raceTurns+=turns+grippedTurns;grippedTurns=0;race-=dt;
            if(raceTurns>=ArenaNeed){
                race=0;B gift=ArenaGift;s.gems+=gift;s.arena++;pulse=1;Say("擂台胜利！  星晶 +"+N.Short(gift));
            }else if(race<=0)Say("本次完成 "+raceTurns.F()+" 圈，可再次挑战");
        }
        autoTime-=dt;
        if(s.autoBuy&&s.tier>0&&autoTime<=0){
            autoTime=1;
            if(AtLimit)Buy(8,0,true);
            for(int j=0;j<8;j++)Buy(j,0,true);
        }
        Check();
    }
}
