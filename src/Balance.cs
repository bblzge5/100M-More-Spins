using System;
using System.Linq;
using B=System.Numerics.BigInteger;
class Balance {
    static void Assert(bool ok,string v){if(!ok)throw new Exception(v);}
    public static void Main(){
        foreach(int taps in new[]{0,1,3}){
            Game g=new Game();int first=0,auto=0,rebirth=0,hundred=0;
            for(int t=0;t<18000;t++){
                if(taps==0?t%15==0&&g.U[5]==0:t%(10/taps)==0)g.Kick(1,1);
                g.Step(.1);if(t%10==0){
                    if(g.s.total>=g.Quest)g.Claim();
                    if(taps>0&&g.s.energy>=100)g.Boost();
                    if(taps>0&&g.s.gems>=g.SkillPrice(1)&&g.s.skill[1]<5)g.Learn(1);
                    int cheapest=Enumerable.Range(0,9).Where(i=>g.Can(i,1)>0).OrderBy(i=>g.Price(i)).DefaultIfEmpty(-1).First();
                    if(cheapest!=-1)g.Buy(cheapest,1);
                    if(first==0&&g.U[0]>0)first=t/10;
                    if(auto==0&&g.U[5]>0)auto=t/10;
                    if(rebirth==0&&g.s.run>=g.Need)rebirth=t/10;
                    if(hundred==0&&g.s.total>=1e8)hundred=t/10;
                    if(new[]{600,1800,6000,12000,17990}.Contains(t))Console.WriteLine(t/10+"s "+g.s.total.F()+" rpm="+g.Speed.F()+" up="+string.Join(",",g.U));
                }
            }
            Console.WriteLine("taps/s="+taps+" first="+first+" auto="+auto+" prestige="+rebirth+" 1e8="+hundred);
        }
        var a=new Game();a.s.coins=N.Ten(5000);a.Buy(2,0);
        Assert(a.U[2]>10000&&a.Price(2)>a.s.coins,"large");
        a.s.tier=B.Parse("1000000000000000000000000000");a.s.run=a.Need;a.Reset();a.Kick(1,1);a.Step(1);
        Assert(a.s.coins>0 && a.s.coins.e>=a.s.tier,"infinite");
        Console.WriteLine(a.s.coins.F());
    }
}
