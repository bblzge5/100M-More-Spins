using System;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
class Bench {
 public static void Main(){
    var ui=new PanelArt{game=new Game(),page=2};
    using(var bmp=new Bitmap(540,960))using(var g=Graphics.FromImage(bmp)){
        for(int i=0;i<4;i++){
            ui.s.up[0]=i==0?0:i==1?2:5;ui.s.up[1]=i==0?0:i==1?3:11;
            ui.s.up[3]=i==0?0:i==1?23:99;ui.s.turbo=i==3?8:0;
            ui.s.spin=i==0?0:5;
            double[] times=new double[150];
            for(int n=-8;n<times.Length;n++){
                var sw=Stopwatch.StartNew();
                ui.time+=1.0/120;ui.game.Step(1.0/120);ui.Paint(g);g.Flush();
                if(n>=0)times[n]=sw.Elapsed.TotalMilliseconds;
            }
            Array.Sort(times);
            Console.WriteLine("Stage "+i+" mean "+times.Average().ToString("0.00")+" ms | p95 "+times[142].ToString("0.00")+" ms | max fps "+(1000/times.Average()).ToString("0.0"));
        }
    }
 }
}
