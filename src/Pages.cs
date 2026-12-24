using System;
using System.Drawing;
using B=System.Numerics.BigInteger;

partial class PanelArt {
    string[] headings={"航行目标","技能树","陀螺","改装工坊","星核重生","成就与称号","外观收藏","设置与存档","极速擂台","确认重生","恢复存档"};
    void Pages(){
        Rect(0,94,540,768,C(0x070e20,168));
        T(headings[page==16?10:page],26,131,25,white,-1,true,false,260);
        if(page!=3) {
            Icon(19,491,132,15,Area(2,458,103,65,55)?white:sub);
        }
        switch(page){
            case 0:Targets();break;
            case 1:Tree();break;
            case 3:Workshop();break;
            case 4:case 9:Prestige();break;
            case 5:Medals();break;
            case 6:StylePage();break;
            case 7:case 10:case 16:Settings();break;
            case 8:Arena();break;
        }
    }
    void Info(int y,string left,string right,Color c){
        T(left,44,y,17,sub,-1,false);T(right,496,y,18,c,1,true,false,285);
    }
    void Workshop(){
        for(int j=0;j<3;j++){
            int m=j==0?1:j==1?10:0;
            Button(40+j,m==0?"最大":"×"+m,286+j*80,111,72,40,cyan,mode==m,16);
        }
        for(int row=0;row<9;row++){
            int j=row==0?8:row-1;
            int y=161+row*70;
            B amount=game.Can(j,mode);bool open=s.level>=Game.req[j];
            bool ready=amount>0;
            bool hover=Area(110+j,21,y,498,65);
            Box(21,y,498,65,14,hover?C(0x253e5d):C(0x182944),ready?A(cyan,110):stroke,C(0x0f1932));
            Part(j,56,y+32,56);
            T(Game.names[j],93,y+22,18,open?white:sub,-1,true,false,140);
            T((j<2?"数量 ":"Lv. ")+S(game.U[j]+(j<2?1:0)),331,y+22,14,colUp[j],1,true,false,140);
            T(j==5?(game.U[5]==0?"持续驱动，过门获利":"自动转速 "+game.RPM(0,false).F(0)+" 转/分"):j==3?"轻点 +"+game.TapRPM.F(0)+" → +"+(game.TapRPM*N.Growth(53,B.Max(1,amount))).F(0)+" 转/分":j==8?game.Limit.F(0)+" → "+game.LimitAt(game.U[8]+B.Max(1,amount)).F(0)+" 转/分":Game.desc[j],93,y+48,14,sub,-1,false,false,241);
            if(!open)T("等级 "+Game.req[j]+" 解锁",428,y+35,16,muted);
            else{
                N cost=ready?game.Cost(j,amount):game.Price(j);
                Box(350,y+6,158,53,11,ready?green:C(0x243556),Color.Empty);
                Icon(0,372,y+35,12,gold);
                T(cost.F(2),442,y+25,17,ready?dark:gold,0,true,false,116);
                T(ready?"升级  +"+S(amount):"金币不足",442,y+46,13,ready?dark:sub,0,true,false,116);
            }
        }
        Button(43,s.tier<1?"重生后开放自动改装":s.autoBuy?"自动改装   开":"自动改装   关",24,800,238,39,green,s.autoBuy,15);
        T("当前  +"+game.Rate.F()+" / 秒",510,819,16,green,1,true,false,235);
    }
    void Targets(){
        Box(22,174,496,186,18,C(0x1a3151),stroke,C(0x0f1932));
        Badge(6,67,219,26,cyan);
        T("目标 "+S(s.quests+1)+"   ·   累计赚取 "+game.Quest.F()+" 金币",111,203,18,white,-1,true,false,385);
        T(s.total.F()+"  /  "+game.Quest.F(),111,233,16,sub,-1);
        Bar(46,263,448,9,s.total.Fraction(game.Quest),cyan);
        Icon(1,64,313,16,cyan);T("星晶  +"+S(game.QuestGift),93,313,17,cyan,-1);
        Button(30,s.total>=game.Quest?"领取已完成奖励":"进行中",290,290,202,46,gold,s.total>=game.Quest);
        T("飞行记录",26,401,21,white,-1);T("重生 "+S(s.tier)+" 次",505,402,16,violet,1);
        Box(22,431,496,253,16,C(0x101e39),stroke);
        Info(459,"累计旋转",s.turns.F()+" 圈",white);
        Info(498,"最高转速",s.peak.F()+" RPM",cyan);
        Info(537,"最长连击",S(s.comboBest),gold);
        Info(576,"下一等级",game.LevelTarget.F()+" 金币",white);
        Info(615,"手速上限",(1/game.TapDelay).ToString("0.#")+" 次 / 秒",gold);
        Info(654,"下次转速奖励",game.NextSpeed.F()+" RPM   +6 星晶",violet);
        T(game.NextStyle,270,796,15,sub);Button(5,"成就与限定称号",22,718,240,59,gold);Button(8,"挑战擂台",278,718,240,59,cyan);
    }
    void Tree(){
        string[] paths={"动 能","财 富","自 动"};
        Color[] cs={pink,gold,cyan};
        T("每条路线从上往下解锁，重生保留全部技能",26,172,15,sub,-1,false);
        for(int j=0;j<3;j++){
            int x=99+171*j;
            T(paths[j],x,214,18,cs[j]);
            Line(x,262,x,568,A(cs[j],80),3);
            for(int r=0;r<3;r++){
                int i=j+3*r,y=286+143*r;
                Color c=cs[j];
                if(r>0&&game.Open(i)){Line(x,y-72,x,y-32,c,3);Spark(x,y-56,5,c);}
                bool hot=Area(200+i,x-68,y-45,136,115);
                bool on=s.skill[i]>0;
                if(selected==i||hot||on)Glow(x,y-4,69,c,selected==i?175:88);
                if(selected==i)Ring(x,y,41,c,2);
                Badge(new[]{2,0,10,13,18,11,2,20,5}[i],x,y,33,game.Open(i)?c:muted);
                Box(x-63,y+43,126,27,11,C(0x131f39),selected==i?c:stroke);
                T(Game.node[i]+"  "+(game.Open(i)?"Lv."+S(s.skill[i]):"未解锁"),x,y+56,14,on||selected==i?c:sub,0,true,false,114);
            }
        }
        Box(22,671,496,119,17,C(0x182842),stroke,C(0x101a32));
        T(Game.node[selected]+"  ·  "+(game.Open(selected)?"永久技能":"需先点亮"+Game.node[selected-3]),42,699,18,cs[selected%3],-1);
        T(Game.effect[selected],42,742,15,white,-1,false,false,262);
        Button(44,"升级   "+S(game.SkillPrice(selected))+" 星晶",317,705,181,52,cs[selected%3],game.Open(selected)&&s.gems>=game.SkillPrice(selected),16);
    }
    void Medals(){
        Button(6,"切换外观",316,111,123,42,violet,true,16);
        T("达成即获得星晶和专属称号，点击已解锁的称号佩戴",25,174,15,sub,-1,false);
        for(int j=0;j<6;j++){
            int i=tab*6+j+1,y=203+92*j;bool on=game.Has(i);
            bool hot=Area(300+i,23,y,494,82);
            Box(23,y,494,82,15,hot?C(0x263a5a):C(0x182842),s.title==i?gold:stroke,C(0x101a32));
            Badge(16,65,y+41,25,on?gold:muted);
            T(Game.titles[i],106,y+25,19,on?gold:white,-1);
            T(Game.goals[i-1],106,y+55,15,sub,-1,false,false,237);
            if(on)T(s.title==i?"佩戴中":"佩戴",447,y+41,16,s.title==i?gold:green);
            else{Icon(1,423,y+41,14,cyan);T("+"+(3+i),466,y+41,17,cyan);}
        }
        Button(45,"星轨篇",90,773,164,45,cyan,tab==0);Button(46,"超越篇",286,773,164,45,violet,tab==1);
    }
    bool Unlocked(int i){return i==0||game.Has(new[]{0,2,4,5}[i]);}
    void StylePage(){
        Button(5,"称号",315,111,120,42,gold);
        T(Game.styles[game.Evolution]+"    ·    "+game.NextStyle,27,179,16,sub,-1,false,false,489);
        for(int i=0;i<4;i++){
            int x=22+i%2*256,y=214+i/2*268;
            bool on=Unlocked(i);bool over=Area(320+i,x,y,240,252);
            Box(x,y,240,252,18,over?C(0x223459):C(0x172643),s.skin==i?cyan:stroke,C(0x0c1530));
            Glow(x+120,y+101,125,skins[i]);
            var st=g.Save();g.TranslateTransform(x+120,y+103);g.RotateTransform((float)time*13);g.DrawImage(Rotor(3,i),-95,-95,190,190);g.Restore(st);
            T(new[]{"星云紫","极地蓝","玫瑰脉冲","太阳风"}[i],x+120,y+194,18,white);
            T(on?(s.skin==i?"已装配":"点击装配"):new[]{"","达到 1500 转/分","擂台首胜","累计获得 1 亿金币"}[i],x+120,y+225,15,on?cyan:sub);
        }
        Button(47,"恢复初始称号",150,768,240,45,sub);
    }
    void Showcase(int id,Color c){
        Glow(270,300,185,c,140);
        for(int i=0;i<3;i++){
            Ring(270,300,101+i*12,A(c,135),2);
            for(int j=0;j<3;j++)Ring(270,300,101+i*12,c,4,(float)time*(20+i*11)+j*120,30);
        }
        Badge(id,270,300,79,c);
    }
    void Prestige(){
        Showcase(10,violet);
        T("第 "+S(s.tier+1)+" 次重生",270,459,24,white);
        Info(509,"本轮金币",s.run.F()+" / "+game.Need.F(),gold);
        Bar(44,538,452,10,s.run.Fraction(game.Need),violet);
        Info(580,"永久产出","×"+game.Prestige.F()+"   →   ×"+(game.Prestige*10).F(),violet);
        Info(621,"星晶奖励","+"+S(game.Reward),cyan);
        T("金币和工坊重置，赠送一级自动拨动。首次解锁自动改装。",270,667,16,white,0,true,false,480);
        T("保留等级、技能、星晶、称号、外观和擂台进度。",270,699,16,sub,0,false,false,482);
        T("下轮工坊价格系数 ×"+N.Growth(940,s.tier).F(2)+"    ·    涡轮与手动转速清零",270,725,14,sub);
        if(page==4)Button(48,s.run>=game.Need?"准备重生":"本轮金币不足",85,742,370,60,violet,s.run>=game.Need);
        else{Button(4,"取消",36,744,210,57,sub);Button(49,"确认重生",271,744,232,57,gold);}
    }
    void Arena(){
        Showcase(5,pink);
        T("星环擂台   ·   第 "+S(s.arena+1)+" 层",270,462,24,white);
        T("在 20 秒内累计转动 "+game.ArenaNeed.F()+" 圈",270,511,20,gold);
        Info(566,"所需平均转速",(game.ArenaNeed*3).F()+" RPM",cyan);
        Info(612,"首胜奖励",S(game.ArenaGift)+" 星晶",cyan);
        T(game.ArenaNeed*3>game.Limit?"当前转速上限不足，请先在工坊提升。":"挑战期间可随时拨动和使用涡轮。失败可立即再试。",270,679,16,sub,0,false,false,490);
        Button(50,game.race>0?"返回挑战":"开始挑战",85,738,370,60,pink);
    }
    void Settings(){
        if(page==16){
            T(L.Pick("确定覆盖当前存档？","Overwrite the active slot?","上書きしてもよろしいですか？"),270,355,24,pink);
            T(SlotTitle(slot)+"   ·   Lv."+S(s.level),270,421,19,white);
            Button(7,"取消",42,632,205,54,sub);Button(55,L.Pick("确认覆盖","Overwrite","上書きする"),290,632,205,54,pink);return;
        }
        if(page==10){
            T("恢复最近导出的存档？",270,336,24,white);
            T("当前进度会先备份到存档文件夹。",270,405,17,sub);
            Button(7,"取消",42,532,205,54,sub);Button(54,"确认恢复",290,532,205,54,gold);return;
        }
        T(L.Name+"    v1.0.1",26,189,22,cyan,-1);Button(602,L.Pick("保存并返回主界面","Save & return to menu","保存してメニューへ"),25,780,490,52,sub);
        string[] how={"按住旋臂绕圈，松手甩出。轻点加速，空格连拨。","只有旋臂扫过金币门才得金币，反向旋转同样有效。","用金币改装，用星晶升级技能。按 E 释放涡轮。","解锁自动拨动后，离线可获其基础产出的 65%。","每 10 秒及退出时自动存档。按 Esc 回到陀螺。"};
        for(int i=0;i<how.Length;i++)T(how[i],26,236+i*38,16,sub,-1,false,false,488);
        Button(51,L.Pick("语言与画面设置  /  Settings","Language & graphics","言語と画面設定"),25,455,490,55,violet);
        Button(52,"立即保存  ·  "+SlotTitle(slot),25,527,235,55,cyan);Button(607,L.Pick("复制存档","Copy save","データをコピー"),280,527,235,55,sub);
        Button(53,"导出进度",25,599,235,55,green);Button(10,"恢复导出进度",280,599,235,55,gold);
        T("导出文件位于游戏目录的「存档 / transfer.star」。",26,708,16,sub,-1,false,false,495);
        T("把它复制到另一台电脑同一位置后，选择恢复。",26,748,16,sub,-1,false);
    }
}
