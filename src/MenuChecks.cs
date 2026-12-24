using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
class MenuChecks {
    static void Check(bool ok,string what){if(!ok)throw new Exception(what);Console.WriteLine("PASS "+what);}
    static void Render(PanelArt a,string name){
        using(var b=new Bitmap(540,960)){
            using(var gr=Graphics.FromImage(b))a.Paint(gr);
            b.Save(name+".png",ImageFormat.Png);
        }
    }
    public static void Main(){
        Storage.root=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"test-"+Guid.NewGuid());
        PanelArt ui=new PanelArt{game=new Game()};
        ui.Home();ui.Click(601);ui.Click(620);Check(ui.page==13,"empty slot");
        ui.Click(603);
        for(int i=0;i<3;i++){
            ui.Click(608);ui.Click(610+i);Render(ui,"options"+i);ui.Click(650);L.id=0;L.Read();Check(L.id==i,"language persistence");
            Render(ui,"menu"+i);
            ui.Click(600);ui.Click(620+i);Check(ui.page==2&&ui.slot==i+1,"new game");
            ui.s.level=3+i;ui.s.coins=100+i;
            ui.Click(7);ui.Click(602);Check(ui.page==11,"save and return");
        }
        for(int i=0;i<3;i++){
            ui.Click(608);ui.Click(610+i);Render(ui,"options"+i);ui.Click(650);ui.Click(601);Render(ui,"slots"+i);
            ui.Click(620+i);Check(ui.page==2&&ui.s.level==3+i&&ui.s.coins.Small==100+i,"resume isolated save");
            for(int j=0;j<=10;j++){ui.page=j;Render(ui,"page"+i+"-"+j);}
            ui.page=7;ui.Click(602);
        }
        ui.Click(608);ui.Click(611);ui.Click(650);ui.Click(600);ui.Click(621);
        Check(ui.page==14,"first warning");ui.Click(605);Render(ui,"warning");
        Check(ui.page==15,"second warning");ui.Click(604);
        Check(Storage.Read(Storage.FilePath("progress2")).level==4,"cancel intact");
        ui.Click(621);ui.Click(605);ui.Click(606);
        Check(ui.page==2&&ui.s.level==1,"confirmed reset");
        Check(Storage.Read(Directory.GetFiles(Storage.root,"progress2.star.*.backup")[0]).level==4,"archived save");
        Check(Storage.Read(Storage.FilePath("progress")).level==3&&Storage.Read(Storage.FilePath("progress3")).level==5,"other slots intact");
        ui.Click(7);ui.Click(51);Check(ui.page==17&&!ui.InMenu,"in-game options");
        ui.Click(630);ui.Click(641);ui.Click(642);ui.Click(643);ui.Click(644);ui.Click(650);
        L.rate=2;L.Read();Check(ui.page==7&&L.rate==0&&!L.sparks&&!L.numbers&&!L.coins&&!L.showFPS,"graphics options saved");
        ui.Click(607);ui.Click(620);ui.Click(605);Check(ui.page==15,"copy warning");ui.Click(606);
        Check(ui.page==7&&ui.slot==2&&Storage.Read(Storage.FilePath("progress")).level==1,"copy leaves current slot active");
    }
}
