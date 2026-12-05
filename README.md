# Lab Supplies · 工坊补给

[中文使用说明](#中文使用说明) · [English](#english)

## 中文使用说明

做传送器只差一颗奇异钻石？下次回温室，顺路看看立购坊今天卖什么。工坊补给一共能卖 21 种科技材料，每天只摆几样。揭开新区域的地图、发现特殊天气，往后就有机会见到新的货品。

立购坊开门后，在温室终端的商店首页往右翻，点开画着一簇水晶的「工坊补给」。选好数量，付过新币，材料就直接进精炼器，可以拿去做装置。你可以接着玩已有的存档，之前揭开的地图和发现的天气都算数。

### 安装

1. 先安装 MelonLoader 和 Starlight Core Essentials。Windows 版游戏 1.3.0 已验证可搭配 MelonLoader 0.7.3 x64、Starlight 4.0.4 使用。[MelonLoader](https://github.com/LavaGang/MelonLoader/releases) · [Starlight](https://www.nexusmods.com/slimerancher2/mods/60)
2. 退出游戏，将下载的 `Lab-Supplies` ZIP 解压到 `SlimeRancher2.exe` 所在目录，保留压缩包里的文件夹结构。升级时覆盖旧版文件。[下载最新版](https://github.com/Akiba275/Slime-Rancher-2-Lab-Supplies/releases/latest)

联机可使用 Ranching Together（SR2MP）0.3.9。房主和所有队友都要装同一版工坊补给，大家共用一份库存。SR2MP 会用房主进度替换客机的当前进度，加入前请备份或使用专用联机存档。

想知道哪片区域出哪种材料，或想多买几件？[查看材料表、价格和商店设置](docs/shop-guide.md#中文)

## English

One Strange Diamond short of a teleporter? Stop by ProntoMart the next time you’re back at the Conservatory. Lab Supplies carries 21 Slime Science resources, with just a few on the shelf each day. Uncover more of the map and discover special weather, and new materials can turn up on later visits.

Once ProntoMart opens, scroll right on the terminal’s shop screen and look for the Lab Supplies card with the cluster of crystals. Choose how many you want and pay in Newbucks. Your purchase goes straight to the refinery, ready for crafting. You can keep playing your existing save. The shop counts the maps and weather you’ve already discovered.

### Installation

1. Install MelonLoader and Starlight Core Essentials. The tested Windows setup is Slime Rancher 2 1.3.0 with MelonLoader 0.7.3 x64 and Starlight 4.0.4. [MelonLoader](https://github.com/LavaGang/MelonLoader/releases) · [Starlight](https://www.nexusmods.com/slimerancher2/mods/60)
2. Close the game and extract the downloaded `Lab-Supplies` ZIP into the folder containing `SlimeRancher2.exe`. Preserve the folder structure and replace the old files if you’re updating. [Download the latest release](https://github.com/Akiba275/Slime-Rancher-2-Lab-Supplies/releases/latest)

**Playing co-op?** Lab Supplies supports Ranching Together (SR2MP) 0.3.9. The host and every player need the same version of Lab Supplies, and everyone shops from the same stock. SR2MP replaces a joining player’s current progress with the host’s, so back up your save or use a dedicated co-op slot.

Looking for a particular material, or want a little more stock? [Browse the catalog, prices and shop settings](docs/shop-guide.md#english)

## 从源码构建 · Build from source

在 Windows 上准备能构建 `net6.0` 的 .NET SDK。在游戏目录安装 MelonLoader 和 Starlight，然后启动一次游戏，等 MelonLoader 生成 `Il2CppAssemblies`。将下方的 `<game-folder>` 替换成 `SlimeRancher2.exe` 所在目录。构建联机桥接前，还需在同一游戏目录安装 Ranching Together（SR2MP）。

Use a .NET SDK that targets `net6.0` on Windows. Install MelonLoader and Starlight in the game folder and launch the game once so MelonLoader generates `Il2CppAssemblies`. Replace `<game-folder>` below with the folder containing `SlimeRancher2.exe`. Install Ranching Together (SR2MP) in that same folder to build the multiplayer bridge.

```powershell
dotnet build MaterialShop.csproj -c Release -p:GameDir="<game-folder>"
dotnet build bridge/MaterialShop.SR2MP.csproj -c Release -p:GameDir="<game-folder>"
```
