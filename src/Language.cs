using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
static class L {
    public static volatile int id;
    public static string Name{get{return Pick("再转亿圈！","100M More Spins!","あと1億回転！");}}
    static Dictionary<string,string[]> words=new Dictionary<string,string[]>();
    static Regex lookup;
    static L(){
        var keys=new List<string>();
        foreach(string row in table.Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries)){
            var lang=row.Split('|');words[lang[0]]=lang;keys.Add(lang[0]);
        }
        keys.Sort((a,b)=>b.Length.CompareTo(a.Length));
        lookup=new Regex(string.Join("|",keys.ConvertAll(Regex.Escape)),RegexOptions.Compiled);
    }
    public static string Pick(string zh,string en,string ja){return id==1?en:id==2?ja:zh;}
    public static string Text(string s){
        int lang=id;
        if(lang==0||string.IsNullOrEmpty(s))return s;
        string[] v;if(words.TryGetValue(s,out v))return v[lang];
        return lookup.Replace(s,m=>words[m.Value][lang]);
    }
    public static int[] rates={60,90,120,144};
    public static int rate=2;
    public static bool light,sparks=true,numbers=true,coins=true,showFPS=true,failed;
    public static bool configured;
    static string Config{get{return Path.Combine(Storage.root,"language.txt");}}
    public static void Read(){
        try{
            var fields=File.ReadAllText(Config).Split(',');
            int n;if(int.TryParse(fields[0],out n)&&n>=0&&n<3)id=n;
            if(fields.Length!=7||!int.TryParse(fields[1],out n)||n<0||n>=rates.Length)return;
            rate=n;light=fields[2]=="1";sparks=fields[3]=="1";numbers=fields[4]=="1";coins=fields[5]=="1";showFPS=fields[6]=="1";configured=true;
        }catch(IOException){}catch(UnauthorizedAccessException){}
    }
    public static void Write(){
        failed=false;configured=true;
        try{
            Directory.CreateDirectory(Storage.root);
            string data=id+","+rate;
            foreach(bool v in new[]{light,sparks,numbers,coins,showFPS})data+=v?",1":",0";
            File.WriteAllText(Config,data);
        }catch(IOException){failed=true;}catch(UnauthorizedAccessException){failed=true;}
    }
    const string table=@"目标|Goals|目標
技能树|Skills|スキル
陀螺|Spin|回転
工坊|Shop|工房
重生|Rebirth|転生
转/分|RPM|回/分
成就|Awards|実績
擂台|Arena|アリーナ
转 / 分     ·     +|RPM   ·   +|回/分   ·   +
金币 / 秒|coins/s|コイン/秒
连击|Combo|コンボ
轻点加速，按住绕圈，过金币门得金币|Tap to accelerate. Drag around the hub to earn at gates.|タップで加速、円を描いてゲートを通過
按住旋臂绕圈，松手甩出|Drag in a circle and release to spin|円を描いて指を離すと回転
每门 +|Per gate +|ゲートごとに +
旋臂   /|arms /|本 /
金币门|Gates|ゲート
工坊可解锁自动拨动，离线也能赚金币|Unlock Auto Spin in the shop to earn offline|工房で自動回転を解放するとオフラインでも稼げます
在工坊加装旋臂，每圈收益翻倍|Add a second arm in the shop for double earnings|工房でアームを追加して収益を倍に
已满速    ·    提升上限至|At limit  ·  Raise to|上限到達  ·  次の上限
转 / 分|RPM|回/分
沿转轴绕圈拖动    ·    快甩松手，停住刹车|Drag to steer, flick to spin, hold still to brake|ドラッグで回転、弾いて加速、止めてブレーキ
秒|s|秒
圈|turns|周
累计赚取|Earn|累計
金币|coins|コイン
领取  +|Claim +|受取 +
星晶|gems|結晶
爆发中|Active|発動中
涡轮爆发|Turbo|ターボ
点击释放|Activate|発動
旋臂|Arms|アーム
金币价值|Coin value|コイン価値
拨动力度|Tap force|弾く力
磁悬轴承|Maglev|磁気軸受
自动拨动|Auto spin|自動回転
合金锻造|Alloy|合金鍛造
涡轮引擎|Turbine|タービン
转速上限|RPM limit|回転上限
每转多扫一轮金币门|One more sweep per turn|毎周の通過数を増やす
每臂每转多收一次|One more gate per arm|各アームの通過数を増やす
过门收益 ×1.22|Gate value ×1.22|ゲート収益 ×1.22
提升轻点与甩动转速|Raise tap and flick speed|タップとフリックを強化
降低摩擦，转速 ×1.06|Less friction, speed ×1.06|摩擦軽減、回転 ×1.06
持续驱动陀螺过门|Keep spinning through gates|自動でゲートを通過
过门收益 ×1.48|Gate value ×1.48|ゲート収益 ×1.48
转速 ×1.17，充能加快|Speed ×1.17, faster charge|回転 ×1.17、充電加速
提高本轮最高转速|Raise the speed limit|回転上限を上げる
点火|Ignite|点火
聚金|Midas|集金
永动|Drive|永久機関
连锁|Chain|連鎖
炼金|Alchemy|錬金
磁轴|Magnet|磁軸
脉冲|Pulse|波動
奇点|Nova|特異点
回响|Echo|残響
手动拨动强度 ×1.26|Manual force ×1.26|手動の力 ×1.26
全部过门收益 ×1.20|Gate value ×1.20|ゲート収益 ×1.20
自动转速 ×1.26|Auto speed ×1.26|自動回転 ×1.26
连击加成系数 +1%|Combo factor +1%|コンボ係数 +1%
旋臂总收益 ×1.23|Arm income ×1.23|アーム収益 ×1.23
离线收益 ×1.41|Offline income ×1.41|オフライン収益 ×1.41
涡轮收益 ×1.51|Turbo income ×1.51|ターボ収益 ×1.51
全局产出 ×1.78|All income ×1.78|全収益 ×1.78
擂台过关奖励 +2 星晶|Arena reward +2 gems|勝利報酬 +2 結晶
初航者|Rookie|旅立ち
流光追手|Light Chaser|光の追跡者
赤焰之心|Emberheart|炎の心
音障粉碎者|Sonic Breaker|音速の破壊者
零界行者|Voidwalker|虚空の旅人
亿万星尘|Stardust|星屑の王
永夜冠军|Night Champion|夜の王者
星轨编织者|Orbit Weaver|星の織り手
超新星|Supernova|超新星
群星之主|Star Lord|星の主
极昼|Polar Day|白夜
时空领航员|Time Pilot|時の航海士
无尽之环|Infinite Loop|無限の輪
完成 20 连击|Reach a 20-hit combo|20 コンボ達成
达到 1,500 转/分|Reach 1,500 RPM|毎分 1,500 回転
达到 6,000 转/分|Reach 6,000 RPM|毎分 6,000 回転
通过第 1 层擂台|Clear arena 1|アリーナ 1 突破
累计获得 1 亿金币|Earn 100M coins|累計 1 億コイン
通过第 5 层擂台|Clear arena 5|アリーナ 5 突破
投入 12 级技能|Buy 12 skill levels|スキルを合計 12 回強化
首次重生|Rebirth once|初めての転生
累计获得 1e20 金币|Earn 1e20 coins|累計 1e20 コイン
累计启动 20 次涡轮|Activate turbo 20 times|ターボを 20 回発動
累计转动 1 亿圈|Spin 100M turns|累計 1 億周
完成第 10 次重生|Rebirth 10 times|10 回転生
素色旋臂|Classic|クラシック
金属轴承|Steel hub|金属軸
流光轮毂|Glow|光輪
烈焰环|Fire ring|炎の輪
雷霆电弧|Arc lightning|稲妻
星裂光轨|Star trail|星の軌跡
脉冲波|Shock wave|衝撃波
日冕喷流|Corona|コロナ
已解锁全部旋转特效|All effects unlocked|全エフェクト解放済み
级解锁| unlocks | レベルで解放 
达到等级|Requires level|必要レベル
后解锁||で解放
还差|Need|あと
转速上限突破  ·|New limit ·|新しい上限 ·
拨力提升  ·  轻点 +|Tap force · +|タップ強化 · +
先点亮上方的「|Unlock first · |先に解放「
通过目标、成就与擂台获得星晶|Earn gems from goals, awards and the arena|目標、実績、アリーナで結晶を獲得
·  等级|· Lv.|· レベル
重生完成  ·  永久产出 ×|Reborn · Income ×|転生完了 · 収益 ×
继续旋转，累计赚取|Keep spinning to earn|回転して累計
目标达成  ×|Goals cleared ×|目標達成 ×
星晶 +|Gems +|結晶 +
拨动陀螺或持续旋转，蓄满后启动|Charge by spinning first|回転して充電してください
涡轮启动  ·  动力 ×2.5   每转收益翻倍|Turbo · Power ×2.5, double coins|ターボ · 動力 ×2.5、収益 2 倍
20 秒内转满|20 seconds to spin|20 秒で
突破转速纪录   ·   星晶 +|Speed record · Gems +|最高速更新 · 結晶 +
限定称号「|Title · |限定称号「
」  星晶 +|  Gems +|」 結晶 +
解锁「|Unlocked · |解放「
等级提升至|Level up · |レベルアップ 
擂台胜利！  星晶 +|Arena won · Gems +|勝利 · 結晶 +
本次完成|Completed|今回
圈，可再次挑战|turns. Try again!|周、再挑戦できます
航行目标|Goals|航海目標
改装工坊|Workshop|改造工房
星核重生|Rebirth|転生
成就与称号|Awards & titles|実績と称号
外观收藏|Skins|外観一覧
设置与存档|Settings & saves|設定とセーブ
极速擂台|Speed arena|速度アリーナ
确认重生|Confirm rebirth|転生を確定
恢复存档|Restore save|セーブ復元
最大|Max|最大
数量|Qty|数量
持续驱动，过门获利|Spin automatically to earn|自動で回転して稼ぐ
自动转速|Auto speed|自動回転
轻点 +|Tap +|タップ +
等级|Lv.|レベル
解锁|unlock|解放
升级  +|Buy +|強化 +
金币不足|Need coins|コイン不足
重生后开放自动改装|Rebirth for auto-buy|転生で自動購入解放
自动改装   开|Auto-buy ON|自動購入 オン
自动改装   关|Auto-buy OFF|自動購入 オフ
当前  +|Rate +|現在 +
/ 秒|/s|/秒
·   累计赚取|· Earn|· 累計
星晶  +|Gems +|結晶 +
领取已完成奖励|Claim rewards|報酬を受け取る
进行中|In progress|進行中
飞行记录|Statistics|記録
次|times|回
累计旋转|Total turns|累計回転
最高转速|Top speed|最高速度
最长连击|Best combo|最大コンボ
下一等级|Next level|次のレベル
手速上限|Tap limit|タップ上限
次 / 秒|taps/s|回/秒
下次转速奖励|Next record|次の記録
RPM   +6 星晶|RPM   +6 gems|RPM   +6 結晶
成就与限定称号|Awards & titles|実績と限定称号
挑战擂台|Enter arena|アリーナへ
动 能|Power|動力
财 富|Wealth|財宝
自 动|Auto|自動
每条路线从上往下解锁，重生保留全部技能|Unlock from top to bottom. Skills survive rebirth.|上から順に解放。転生してもスキルは残ります
未解锁|Locked|未解放
永久技能|Permanent|永久スキル
需先点亮|Requires |必要 
升级|Upgrade|強化
切换外观|Skins|外観変更
达成即获得星晶和专属称号，点击已解锁的称号佩戴|Earn gems and titles. Select a title to equip it.|実績で結晶と称号を獲得。選んで装備できます
佩戴中|Equipped|装備中
佩戴|Equip|装備
星轨篇|Orbit|星軌編
超越篇|Beyond|超越編
称号|Titles|称号
星云紫|Nebula|星雲
极地蓝|Arctic|極地
玫瑰脉冲|Rose pulse|ローズ
太阳风|Solar wind|太陽風
已装配|Equipped|装備中
点击装配|Equip|装備する
达到 1500 转/分|Reach 1,500 RPM|毎分 1,500 回転
擂台首胜|Win an arena|アリーナ初勝利
恢复初始称号|Use default title|初期称号に戻す
第|Rebirth|第
次重生||回目の転生
本轮金币|Run coins|今回のコイン
永久产出|Income|永久収益
星晶奖励|Gems|結晶報酬
金币和工坊重置，赠送一级自动拨动。首次解锁自动改装。|Reset coins and parts. Gain Auto Spin I and auto-buy.|コインと工房をリセット。自動回転Ⅰと自動購入を解放
保留等级、技能、星晶、称号、外观和擂台进度。|Keep levels, skills, gems, titles, skins and arena progress.|レベル、スキル、結晶、称号、外観、アリーナは維持
下轮工坊价格系数 ×|Next costs ×|次回の価格 ×
·    涡轮与手动转速清零|· Reset turbo and momentum|· ターボと手動回転をリセット
准备重生|Rebirth now|転生する
本轮金币不足|Earn more coins|コイン不足
取消|Cancel|キャンセル
星环擂台   ·   第|Arena · Stage|アリーナ · 第
层||層
在 20 秒内累计转动|In 20 seconds, spin|20 秒以内に
所需平均转速|Average required|必要平均速度
首胜奖励|Clear reward|初回報酬
当前转速上限不足，请先在工坊提升。|Raise the RPM limit in the shop first.|工房で回転上限を上げてください
挑战期间可随时拨动和使用涡轮。失败可立即再试。|Use turbo anytime. Retry without penalty.|ターボ使用可。失敗しても再挑戦できます
返回挑战|Resume|挑戦に戻る
开始挑战|Start challenge|挑戦開始
恢复最近导出的存档？|Restore last export?|前回の書き出しを復元しますか？
当前进度会先备份到存档文件夹。|Current progress will be backed up first.|現在の進行状況を先にバックアップします
确认恢复|Restore|復元する
星旋    /    STARSPIN     v1.0.0|STARSPIN     v1.0.0|スター・スピン     v1.0.0
按住旋臂绕圈，松手甩出。轻点加速，空格连拨。|Drag and flick. Tap to speed up. Hold Space to repeat.|円を描いて弾く。タップで加速、スペース長押しで連続
只有旋臂扫过金币门才得金币，反向旋转同样有效。|Cross gates in either direction to earn coins.|ゲート通過でコイン獲得。逆回転も有効
用金币改装，用星晶升级技能。按 E 释放涡轮。|Spend coins on parts and gems on skills. E for turbo.|コインで改造、結晶でスキル強化。E でターボ
解锁自动拨动后，离线可获其基础产出的 65%。|Auto Spin earns 65% of base income offline.|自動回転はオフラインでも基本収益の 65% を獲得
每 10 秒及退出时自动存档。按 Esc 回到陀螺。|Auto-save every 10s and on exit. Esc returns to play.|10 秒ごとと終了時に保存。Esc でゲームに戻る
特效强度     低|Effects · Low|エフェクト 低
特效强度     高|Effects · High|エフェクト 高
立即保存|Save now|今すぐ保存
导出进度|Export|書き出し
恢复导出进度|Import|読み込み
导出文件位于游戏目录的「存档 / transfer.star」。|Export path: 存档 / transfer.star|保存先は 存档 / transfer.star
把它复制到另一台电脑同一位置后，选择恢复。|Copy to the same folder on another PC and import.|別の PC の同じ場所にコピーして読み込み
已佩戴「|Equipped · |装備「
外观已装配|Skin equipped|外観を装備
达成下方条件即可解锁|Meet the requirement below|下の条件を達成してください
首次重生后可自动购买工坊升级|Rebirth once for auto-buy|初転生で自動購入解放
已佩戴初始称号|Default title equipped|初期称号を装備
本轮再赚|Earn another|あと
已导出至 存档 / transfer.star|Exported to 存档 / transfer.star|存档 / transfer.star に書き出しました
导出失败，请检查文件权限|Export failed. Check permissions.|書き出し失敗。権限を確認してください
存档已恢复|Save restored|復元しました
恢复失败，请检查 transfer.star 和目录权限|Check transfer.star and folder permissions|transfer.star と権限を確認してください
已保存到本地|Game saved|保存しました
保存失败，请确认游戏目录可写|Save failed. Check folder permissions.|保存失敗。書き込み権限を確認してください
轻拨|Tap|軽快
流光|Glow|光輪
烈焰|Fire|炎
蓝电|Arc|稲妻
音爆|Sonic|音速
星裂|Rift|星裂
日冕|Corona|コロナ
星旋  ·  STARSPIN|STARSPIN|スター・スピン
未能写入存档。仍要退出吗？|Save failed. Exit anyway?|保存失敗。終了しますか？
星旋|STARSPIN|スター・スピン
兼容模式|Compatibility|互換モード
特效预览  ·|Preview ·|プレビュー ·
FPS    ← → 切换   Esc 退出|FPS   ← → Switch   Esc Exit|FPS   ← → 切替   Esc 終了
再转亿圈！已经在运行。|100M More Spins! is already running.|すでに起動しています
离线收益  +|Offline earnings +|オフライン収益 +
已从上一次自动备份恢复|Backup restored|バックアップから復元しました
」||」
亿|e8|億
万|e4|万";
}
