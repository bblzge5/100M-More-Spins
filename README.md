# 再转亿圈！ · 100M More Spins! · あと1億回転！

**Windows 指尖陀螺增量游戏 · Incremental spinner · 放置系ハンドスピナー**

[下载 Windows 版 / Download / ダウンロード](./downloads/Starspin-Windows.zip) · [中文说明](./游戏说明.md) · [MIT](./LICENSE)

<p>
<img src="./screens/menu.png" width="30%" alt="中文主菜单">
<img src="./screens/fire.png" width="30%" alt="Fire ring and gate sparks">
<img src="./screens/arc.png" width="30%" alt="稲妻エフェクト">
</p>

### 简体中文

解压后在可写目录运行 **Starspin.exe**。轻点加速，按住绕轴拖动，松手后惯性旋转。旋臂经过金币门才获得金币。改装旋臂、轴承和驱动，逐步解锁技能、称号与重生。无广告、充值或签到要求。**Showcase.exe** 单独预览特效。

主菜单的设置中可以选择语言、帧率上限及各项粒子和收益显示效果。游戏提供三个存档槽。已有进度的槽位需要两次确认才能被新游戏替换。每 10 秒和正常退出时自动保存到游戏旁的 `存档` 文件夹。升级版本时请保留此文件夹。

### English

Extract the ZIP to a writable folder and run **Starspin.exe**. Open **设置 / Settings** on the title screen, choose **English**, then select **Back**. Tap to accelerate, drag around the hub and release to coast. Earn coins only when arms cross gates. Upgrade the rotor, unlock automatic drive, build a skill tree and collect titles. No ads or purchases.

Hold **Space** for repeated boosts, press **E** for turbo and **Ctrl+S** to save. Three local slots auto-save every ten seconds and on exit. Keep the `存档` folder when updating. Launch **Showcase.exe** to preview effects without changing your saves.

### 日本語

ZIP を書き込み可能なフォルダーに展開し、**Starspin.exe** を起動し、「设置 / Settings」から「日本語」を選びます。タップで加速し、軸の周りをドラッグして離すと回転が続きます。アームがゲートを通過するとコインを獲得します。自動回転、スキル、称号、転生を解放できます。広告や課金はありません。

**スペース** 長押しで連続加速、**E** でターボ、**Ctrl+S** で保存。3 つのスロットがあり、10 秒ごとと終了時に自動保存します。更新時は `存档` フォルダーを残してください。**Showcase.exe** で演出を確認できます。

### Build and test

Windows 10/11, .NET Framework 4.8, Windows Forms and OpenGL. The renderer defaults to 120 FPS (60, 90, 120 or 144 selectable) with a slower GDI+ fallback. No package manager or external asset downloads are required. The Windows executables are unsigned.

Run from the repository root in PowerShell.

```powershell
.\src\build.cmd
.\src\test.ps1
```

The build creates Starspin.exe and Showcase.exe. Tests use an isolated directory under src. They cover gate crossings, gesture direction, progression, save recovery, slot isolation and overwrite confirmation.

### Source and assets

The game draws its own rotor, icons, particles and interface in C# and uses installed system fonts. The icon generator is in [Checks.cs](./src/Checks.cs). Screenshots use test progress. No emulator recordings, reference-game assets, font files or third-party music are distributed.

The source, original artwork and documentation are released under the [MIT License](./LICENSE). External links are provided for reference only. This independent project is unaffiliated with similarly named games.
