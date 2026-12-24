using System;
using System.IO;
using System.Drawing;
partial class PanelArt {
    public int slot=1;
    int target;
    bool copyMode;
    bool optionsFromGame;
    public bool InMenu{get{return (page>=11&&page<=15)||(page==17&&!optionsFromGame);}}
    public static string SlotName(int n){return n==1?"progress":"progress"+n;}
    public string Active{get{return SlotName(slot);}}
    public Save[] slots=new Save[3];
    bool[] exists=new bool[3];
    string error="";
    public void Home(){
        page=11;copyMode=false;game=new Game();RefreshSlots();
    }
    void RefreshSlots(){
        error="";buttons.Clear();
        slots=new Save[3];exists=new bool[3];
        for(int i=0;i<3;i++){
            string path=Storage.FilePath(SlotName(i+1));
            foreach(string f in new[]{path,path+".bak"}){
                if(!File.Exists(f))continue;
                exists[i]=true;
                try{slots[i]=Storage.Read(f);break;}catch{}
            }
        }
    }
    string SlotTitle(int n){return L.Pick("存档槽 ","Slot ","スロット ")+n;}
    void Menu(){
        if(page==11){
            Glow(270,279,220,blue,103);
            for(int i=0;i<3;i++){
                Ring(270,279,145+i*12,A(cyan,35),1);
                for(int k=0;k<3;k++)Ring(270,279,145+i*12,A(i==0?cyan:violet,175-i*46),2,(float)time*(31-i*7)+120*k,42-i*7);
            }
            var m=g.Save();g.TranslateTransform(270,279);g.RotateTransform((float)(time*26-90));
            g.DrawImage(Rotor(3,0),-136,-136,272,272);g.Restore(m);
            T(L.Name,270,511,L.id==1?42:54,white,0,true,L.id==1,470);
            T(L.Pick("指尖陀螺   ·   无限增量","INCREMENTAL SPINNER","放置系ハンドスピナー"),270,565,17,cyan);
            Button(600,L.Pick("开始新游戏","New game","はじめから"),94,624,352,61,cyan);
            Button(601,L.Pick("加载游戏","Load game","つづきから"),94,702,352,61,violet);
            Button(608,L.Pick("设置  /  Settings","Settings  /  設定","設定  /  Settings"),94,780,352,55,sub);
            return;
        }
        if(page<=13){
            bool load=page==13;
            T(copyMode?L.Pick("复制存档","Copy save","データをコピー"):load?L.Pick("加载游戏","Load game","つづきから"):L.Pick("开始新游戏","New game","はじめから"),270,152,33,white);
            T(L.Pick("选择存档槽","Choose a save slot","スロットを選択"),270,207,17,sub);
            for(int i=0;i<3;i++){
                int y=268+i*145;
                Save info=slots[i];bool hot=Area(620+i,38,y,464,121);
                Color c=info!=null?cyan:sub;
                Box(38,y,464,121,18,hot?C(0x254561):C(0x162b41),hot?cyan:stroke);
                Badge(8,94,y+60,31,c);
                T(SlotTitle(i+1),148,y+37,20,white,-1);
                if(info==null)T(exists[i]?L.Pick("无法读取","Unreadable","読み込み不可"):L.Pick("空槽","Empty","空き"),148,y+81,17,sub,-1);
                else{
                    T("Lv."+S(info.level),450,y+37,19,c,1,true,false,143);
                    Icon(0,159,y+81,11,gold);T(info.coins.F(),178,y+81,16,gold,-1,true,false,101);
                    T(new DateTime(info.utc,DateTimeKind.Utc).ToLocalTime().ToString("yyyy-MM-dd HH:mm"),450,y+81,14,sub,1);
                }
                Icon(15,475,y+60,12,c);
            }
            T(error,270,732,16,gold,0,true,false,466);
            Button(603,copyMode?L.Pick("取消","Cancel","キャンセル"):L.Pick("返回主界面","Main menu","メインメニュー"),112,790,316,56,sub);
            return;
        }
        bool last=page==15;
        Badge(2,270,233,46,last?pink:gold);
        T(last?L.Pick("最后确认","Final warning","最終確認"):L.Pick("覆盖已有进度？","Replace this save?","上書きしますか？"),270,335,30,last?pink:gold);
        T(SlotTitle(target)+(slots[target-1]==null?"":"   ·   Lv."+S(slots[target-1].level)+"   ·   "+slots[target-1].coins.F()+" "+L.Pick("金币","coins","コイン")),270,402,20,white,0,true,false,456);
        T(last?L.Pick("将替换此槽的进度。旧档会独立备份。","This replaces your progress. A backup will be kept.","このデータを上書きします。旧データは別途保存されます。"):L.Pick("这个槽已有存档。继续将进入最终确认。","This slot is occupied. One more confirmation follows.","このスロットは使用中です。次は最終確認です。"),270,467,17,sub,0,false,false,463);
        Button(604,L.Pick("取消","Cancel","キャンセル"),45,last?676:584,208,60,cyan);
        Button(last?606:605,last?L.Pick("确认覆盖","Overwrite","上書きする"):L.Pick("继续","Continue","次へ"),287,last?676:584,208,60,last?pink:gold);
    }
    void MenuClick(int id){
        error="";
        if(id==603){if(copyMode){copyMode=false;page=7;}else Home();return;}
        if(page==11){
            if(id==608){optionsFromGame=false;page=17;}
            if(id==600||id==601)page=id-588;
            return;
        }
        if(id==604){page=12;return;}
        if(page==14&&id==605){page=15;return;}
        bool confirmed=page==15&&id==606;
        if(!confirmed){
            if(page>13||id<620||id>622)return;
            target=id-619;
            if(copyMode&&target==slot){error=L.Pick("请选择其他存档槽","Select another slot","他のスロットを選択してください");return;}
            if(page==12&&exists[target-1]){page=14;return;}
            if(page==13&&slots[target-1]==null){error=L.Pick("没有可加载的进度","No readable save here","ロードできるデータがありません");return;}
        }
        string key=SlotName(target);
        try{
            Game next;
            if(page==13)next=Storage.Load(key);
            else{
                string path=Storage.FilePath(key);
                if(!confirmed&&(File.Exists(path)||File.Exists(path+".bak"))){RefreshSlots();return;}
                if(confirmed)Backup(key);
                if(copyMode){Storage.Write(s.Clone(),key);copyMode=false;page=7;game.Say(L.Pick("已复制到 ","Copied to ","コピー先 ")+SlotTitle(target));return;}
                next=new Game();Storage.Write(next.s,key);
            }
            if(L.configured)next.s.low=L.light;else L.light=next.s.low;
            slot=target;game=next;page=2;buttons.Clear();
        }catch{page=page==13?13:12;error=L.Pick("操作失败，请检查存档和文件权限","Check save data and folder permissions","データと書き込み権限を確認してください");}
    }
    void Options(){
        T(L.Pick("设置","Settings","設定"),36,97,31,white,-1);
        T("LANGUAGE",36,173,15,sub,-1);
        for(int i=0;i<3;i++)Button(610+i,new[]{"简体中文","English","日本語"}[i],36+160*i,201,148,49,cyan,L.id==i,17);
        T(L.Pick("游戏帧率上限","Gameplay FPS limit","ゲームの最大 FPS"),36,300,17,white,-1);
        for(int i=0;i<4;i++)Button(630+i,L.rates[i].ToString(),36+120*i,330,108,46,cyan,L.rate==i,17);
        string[] labels={L.Pick("特效强度","Effect intensity","エフェクト強度"),L.Pick("飞溅火花","Spark trails","火花"),L.Pick("收益飘字","Floating rewards","獲得額の表示"),L.Pick("飞币动画","Flying coins","コイン演出"),L.Pick("标题栏显示帧率","Show FPS in title bar","FPS を表示")};
        bool[] active={!L.light,L.sparks,L.numbers,L.coins,L.showFPS};
        for(int j=0;j<5;j++){
            int y=428+j*65;
            bool muted=j==1&&L.light;
            T(labels[j],36,y,18,muted?sub:white,-1);
            string label=j==0?(active[j]?L.Pick("标准","Normal","標準"):L.Pick("精简","Reduced","軽量")):
                active[j]&&!muted?L.Pick("开","On","オン"):L.Pick("关","Off","オフ");
            Button(640+j,label,380,y-21,124,42,cyan,active[j]&&!muted);
            Line(36,y+32,504,y+32,stroke);
        }
        T(L.failed?L.Pick("偏好保存失败","Could not save settings","設定の保存に失敗"):L.Pick("设置自动保存，适用于所有存档","Settings are saved for all slots","設定は全スロット共通で自動保存されます"),270,772,16,L.failed?gold:sub);
        Button(650,L.Pick("返回","Back","戻る"),36,817,468,56,cyan);
    }
    void OptionClick(int id){
        if(id==650){page=optionsFromGame?7:11;return;}
        if(id>=610&&id<613)L.id=id-610;
        else if(id>=630&&id<634)L.rate=id-630;
        else if(id==640)L.light=!L.light;
        else if(id==641){if(L.light){L.light=false;L.sparks=true;}else L.sparks=!L.sparks;}
        else if(id==642)L.numbers=!L.numbers;
        else if(id==643)L.coins=!L.coins;
        else if(id==644)L.showFPS=!L.showFPS;
        else return;
        s.low=L.light;L.Write();
    }
    static void Backup(string key){
        string path=Storage.FilePath(key),copy=path+"."+DateTime.UtcNow.Ticks;
        foreach(string ext in new[]{"",".bak"})if(File.Exists(path+ext))File.Copy(path+ext,copy+ext+".backup");
    }
}
