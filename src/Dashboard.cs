using System;
using System.Collections.Generic;
using System.Drawing;
using B=System.Numerics.BigInteger;

partial class PanelArt {
    public List<KeyValuePair<RectangleF,int>> buttons=new List<KeyValuePair<RectangleF,int>>();
    public int Hit(PointF p){
        for(int i=buttons.Count-1;i>=0;i--)if(buttons[i].Key.Contains(p))return buttons[i].Value;
        return -1;
    }
    bool Area(int id,float x,float y,float w,float h){
        var r=new RectangleF(x,y,w,h);
        buttons.Add(new KeyValuePair<RectangleF,int>(r,id));
        return r.Contains(mouse);
    }
    void Button(int id,string label,float x,float y,float w,float h,Color c,bool enabled=true,int font=17){
        bool hot=Area(id,x,y,w,h);
        if(enabled){
            Box(x,y,w,h,12,hot?white:c,A(white,140),c);
            T(label,x+w/2,y+h/2,font,dark,0,true,false,w-12);
        }else{
            Box(x,y,w,h,12,hot?C(0x283959):C(0x192740),stroke);
            T(label,x+w/2,y+h/2,font,sub,0,true,false,w-12);
        }
    }
    string S(B val){return N.Short(val);}
    void Badge(int ico,float x,float y,float r,Color c){
        Disc(x,y,r+1,C(0x080d23));Orb(x,y,r,A(c,86),A(c,17));Ring(x,y,r,A(c,135),1.2f);
        Icon(ico,x,y,r*.62f,c);
    }
    void Header(){
        T("Lv."+S(s.level),25,39,21,white,-1,true,true,63);
        T(Game.titles[s.title],96,39,16,sub,-1,false,false,89);
        Area(6,12,7,168,64);
        Icon(0,211,39,14,gold);T(s.coins.F(),233,39,20,white,-1,true,false,109);
        Icon(1,370,40,14,cyan);T(S(s.gems),392,39,20,white,-1,true,false,65);Area(1,354,14,109,46);
        Icon(3,499,39,16,Area(7,473,15,54,50)?white:sub);
        N prev=s.level>1?Game.LevelNeed(s.level-1):0;
        Bar(24,71,492,4,(s.total-prev).Fraction(game.LevelTarget-prev),cyan);
    }
    void Dock(){
        string[] labels={"目标","技能树","陀螺","工坊","重生"};
        int[] ids={6,7,8,9,10};
        Line(24,858,516,858,A(sub,50));
        for(int i=0;i<5;i++){
            int x=54+i*108;
            bool hot=Area(i,x-53,859,106,100);
            bool active=page==i;
            Color c=active?cyan:(hot?white:sub);
            Icon(ids[i],x,895,18,c);
            T(labels[i],x,930,16,c,0,active);
            if(i==0&&s.total>=game.Quest||i==4&&s.run>=game.Need)Disc(x+17,881,4,gold);
        }
    }
    void SmallAction(int id,int ico,int x,string label,Color c){
        bool over=Area(id,x-38,105,76,85);
        Icon(ico,x,135,17,over?white:sub);T(label,x,169,15,sub,0,false);
    }
    static Color[] colUp={violet,gold,gold,cyan,sub,green,pink,violet,cyan};
    void Quick(int i,int x){
        bool ready=game.Can(i,1)>0;
        bool hover=Area(100+i,x,732,154,94);
        Box(x,732,154,94,15,hover?C(0x314861):C(0x203349),Color.Empty);
        Part(i,x+30,774,48);
        T(Game.names[i],x+101,752,16,i==8&&game.AtLimit?gold:white,0,true,false,93);
        string stat=i==3?"+"+game.TapRPM.F(0)+" 转/分":game.Limit.F(0)+" 转/分";
        T(stat,x+101,776,13,sub,0,true,false,91);
        Icon(0,x+69,805,10,gold);T(game.Price(i).F(2),x+114,805,16,ready?green:sub,0,true,false,67);
    }
    public bool overlay;
    void Dash(){
        if(!overlay)DrawRotor();
        SmallAction(5,4,54,"成就",gold);SmallAction(8,5,486,"擂台",pink);
        var sp=game.Speed;
        string rpm=sp.F(0);
        bool max=game.AtLimit;
        T(rpm,259,123,43,max?gold:sp>=1500?Fx():white,1,true,sp<10000,137);
        T("/  "+game.Limit.F(0),272,128,23,max?gold:sub,-1,true,false,140);
        Bar(151,155,238,5,sp.Fraction(game.Limit),max?gold:cyan);
        T("转 / 分     ·     +"+game.Rate.F(1)+" 金币 / 秒",270,180,16,sub,0,false,false,300);
        if(game.combo>1){
            T("×"+S(game.combo),60,233,25,gold,0,true,true,92);
            T("连击",60,256,14,sub,0,false);
        }
        Area(20,0,202,540,441);
        if(game.Arms<3){
            for(int j=game.Arms;j<3;j++){
                float a=(float)s.phase+j*120;
                Area(21,270+cos(a)*115-29,398+sin(a)*115-29,58,58);
            }
        }
        string hint=s.taps==0?"轻点加速，按住绕圈，过金币门得金币":sp<2?"按住旋臂绕圈，松手甩出":("每门 +"+game.PerGate(s.turbo>0,game.combo).F(2)+"   ·   "+S(game.U[0]+1)+" 旋臂   /   "+S(game.U[1]+1)+" 金币门");
        if(game.U[5]==0&&s.coins>=game.Price(5)&&s.level>=3)hint="工坊可解锁自动拨动，离线也能赚金币";
        else if(game.U[0]==0&&s.coins>=game.Price(0))hint="在工坊加装旋臂，每圈收益翻倍";
        else if(max)hint="已满速    ·    提升上限至 "+game.LimitAt(game.U[8]+1).F(0)+" 转 / 分";
        if(game.grabbed)hint="沿转轴绕圈拖动    ·    快甩松手，停住刹车";
        if(game.race>0)hint="擂台  "+Math.Ceiling(game.race)+" 秒    "+game.raceTurns.F(0)+" / "+game.ArenaNeed.F()+" 圈";
        T(hint,270,624,17,game.race>0?gold:white,0,true,false,440);
        bool done=s.total>=game.Quest;
        Icon(6,41,680,14,sub);
        T("累计赚取 "+game.Quest.F()+" 金币",67,679,16,white,-1,false,false,234);
        if(done)Button(30,"领取  +"+S(game.QuestGift)+" 星晶",365,660,150,38,gold,true,15);
        else T(s.total.F(0)+" / "+game.Quest.F(),512,679,16,sub,1,false,false,182);
        Bar(25,705,490,4,s.total.Fraction(game.Quest),done?gold:cyan);
        Area(done?30:0,24,652,493,60);
        int first=3;
        int second=8;
        Quick(first,22);Quick(second,193);
        bool full=s.energy>=100;bool turbo=s.turbo>0;
        bool hot=Area(31,364,733,154,89);
        Box(364,732,154,94,15,full||turbo?cyan:hot?C(0x314861):C(0x203349),Color.Empty);
        Part(7,394,777,48);T(turbo?"爆发中":"涡轮爆发",463,760,16,full||turbo?dark:white);
        T(turbo?Math.Ceiling(s.turbo)+" 秒":full?"点击释放":Math.Floor(s.energy)+"%",463,794,16,full||turbo?dark:cyan);
    }
    public void Paint(Graphics graphics){
        g=graphics;buttons.Clear();
        g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.Bilinear;
        if(!overlay)Background();if(page==17){Options();return;}if(InMenu){Menu();return;}if(page==2)Dash();else Pages();
        Header();Dock();
        if(game.toast>0){
            int y=page==2?623:824;
            Box(64,y-20,412,40,18,C(0x101f33),A(cyan,160));
            T(game.notice,270,y,16,white,0,true,false,386);
        }
    }
}
