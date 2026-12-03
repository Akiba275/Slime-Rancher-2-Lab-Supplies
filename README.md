# Lab Supplies · 工坊补给

[中文使用说明](#中文使用说明) · [English](#english)

## 中文使用说明

做装置还差两份深层盐水？下次回温室，顺路到立购坊花点新币就能补齐。「工坊补给」是《史莱姆牧场 2》里的一家材料小店。0.2.3 版卖胶冻石、深层盐水和奇异钻石。

### 在哪儿买，什么时候有货？

立购坊开门后，在温室的终端首页往右翻。原版商店后面那张画着一簇水晶的卡片，就是「工坊补给」。

点亮**彩虹原野两个地图节点中的任意一个**，三种材料就都能进货。就算没在野外见过奇异钻石，也可以买到第一颗。

- **刚点亮地图？** 如果今天的货单已经定了，下一个游戏日再来。当天重新进店或读档都不会额外补货。
- **用的是单人旧档？** 如果安装前就已经点亮过其中一个节点，第一次载入旧档时就会按已有进度上货。

### 每天卖什么？

| 材料 | 类别 | 基础单价 | 默认售价（新币／件） | 每日库存 |
| --- | --- | ---: | ---: | ---: |
| 胶冻石（Jellystone） | 普通 | 40 | 80 | 4 件 |
| 深层盐水（Deep Brine） | 普通 | 40 | 80 | 4 件 |
| 奇异钻石（Strange Diamond） | 稀有 | 450 | 900 | 1 件 |

按默认设置，两种普通材料和一种稀有材料各有货位，所以解锁后三样每天都有。点一下商品，就能看到单价、今天还剩多少，以及精炼器里已经存了多少。选好数量付过新币，材料就直接进了精炼器，可以拿去做装置。比如刚补货时买两份深层盐水，要花 160 新币，架上还剩两份。

买材料不占背包格。还没发现过奇异钻石的话，在店里看看或买下一颗，都不会提前点亮图鉴。等你在野外亲手把它吸进背包，词条就会照常解锁。

### 想改售价，或让店里多卖几件？

在 Starlight 打开 **Mod Config**。如果今天的货已经上架，改价或调库存都从下次补货开始生效。

| 设置分组 | 配置项 | 默认值 | 用途 |
| --- | --- | ---: | --- |
| `MaterialShop` | `PriceMultiplier` | 2 | 全店售价倍率。基础单价乘以倍率后四舍五入，最低 1 新币。 |
| `MaterialShop` | `CommonSlots` / `RareSlots` | 2 / 1 | 每天最多上架几**种**普通／稀有材料。 |
| `MaterialShop` | `CommonStock` / `RareStock` | 4 / 1 | 上架的每种普通／稀有材料，每天各卖几**件**。 |
| `MaterialShop_Prices` | `Jellystone` / `DeepBrine` / `StrangeDiamond` | 40 / 40 / 450 | 分别调整胶冻石、深层盐水、奇异钻石的基础单价。 |

比如，只把 `CommonSlots` 调成 1，店里每天会从胶冻石和深层盐水里挑一样，卖 4 件。只把 `CommonStock` 调成 1，两样都卖，每样 1 件。想停卖某一类，把它的货位或件数设为 0 即可。多留货位也只会卖本版已有的材料。

### 安装与联机

1. 使用 Windows PC 版《史莱姆牧场 2》，先安装 [MelonLoader](https://github.com/LavaGang/MelonLoader/releases) 和 [Starlight Core Essentials](https://www.nexusmods.com/slimerancher2/mods/60)。本版验证过的组合为游戏 1.3.0、MelonLoader 0.7.3（x64）、Starlight 4.0.4。
2. 退出游戏，从 [0.2.3 发布页](https://github.com/Akiba275/Slime-Rancher-2-Lab-Supplies/releases/tag/v0.2.3) 下载 **Lab-Supplies-0.2.3.zip**，解压到含 `SlimeRancher2.exe` 的游戏目录。解压后应能找到 `Mods/MaterialShop.dll`。
3. 启动游戏，在 Starlight 的 **Mods** 列表里查找 **Lab Supplies**，然后载入单人存档。中文游戏界面的商店名为「工坊补给」。

SR2MP 可以选装。一个人玩时，店里照常营业。自己开房、正在连接或已经加入别人的房间时，工坊补给会暂停交易。

## English

Short on Deep Brine for your next gadget? Stop by ProntoMart next time you’re back at the Conservatory. Lab Supplies adds a little shop to *Slime Rancher 2* where you can spend Newbucks on crafting materials. In 0.2.3 it carries Jellystone, Deep Brine and Strange Diamonds.

### Finding the shop and unlocking stock

Once ProntoMart opens, use the terminal at the Conservatory and scroll right past the other shops. Look for the **Lab Supplies** card with a cluster of crystals on it.

Activate **either of the two map nodes in Rainbow Fields** to unlock all three materials. You can buy your first Strange Diamond even if you’ve never found one in the wild.

- **Just uncovered the map?** If today’s stock is already set, come back the next in-game day. Reopening the shop or reloading a save from the same day won’t restock it.
- **Playing an existing single-player save?** If you’d already activated either node before installing the mod, the shop will stock its shelves the first time you load that save.

### What’s for sale each day?

| Material | Rarity | Base unit price | Default price (Newbucks each) | Daily stock |
| --- | --- | ---: | ---: | ---: |
| Jellystone | Common | 40 | 80 | 4 |
| Deep Brine | Common | 40 | 80 | 4 |
| Strange Diamond | Rare | 450 | 900 | 1 |

With two common slots and one rare slot, there’s room for all three every day once you’ve unlocked them. Select a material to see the price, how many are left today and how many you already have in the refinery. Choose how many you want and pay with Newbucks. Your order goes straight to the refinery, ready for crafting. Buy two Deep Brine just after a restock, for instance, and you’ll spend 160 Newbucks with two left on the shelf.

Your order won’t take up a Vacpack slot. If you’ve never found a Strange Diamond, browsing the shop or buying one won’t unlock its Slimepedia entry. Vac one up in the wild to unlock it as usual.

### Adjusting prices and stock

Open **Mod Config** in Starlight. If today’s shelves are already stocked, changes to prices or stock take effect at the next daily restock.

| Section | Setting | Default | What it controls |
| --- | --- | ---: | --- |
| `MaterialShop` | `PriceMultiplier` | 2 | Multiplies every base price. Prices round to the nearest whole Newbuck (half up), with a minimum of 1. |
| `MaterialShop` | `CommonSlots` / `RareSlots` | 2 / 1 | How many **different** common or rare materials can go on sale each day. |
| `MaterialShop` | `CommonStock` / `RareStock` | 4 / 1 | How many **of each** common or rare material the shop gets per day. |
| `MaterialShop_Prices` | `Jellystone` / `DeepBrine` / `StrangeDiamond` | 40 / 40 / 450 | Base price for one Jellystone, Deep Brine or Strange Diamond. |

For example, change only `CommonSlots` to 1 and the shop picks either Jellystone or Deep Brine each day, with 4 for sale. Change only `CommonStock` to 1 and you’ll see both, with 1 of each. Set a category’s slots or stock to 0 to take it off the shelves. Extra slots can only draw from the materials in this version.

### Installation and multiplayer

1. On the Windows PC version of *Slime Rancher 2*, install [MelonLoader](https://github.com/LavaGang/MelonLoader/releases) and [Starlight Core Essentials](https://www.nexusmods.com/slimerancher2/mods/60). Version 0.2.3 was tested with game version 1.3.0, MelonLoader 0.7.3 (x64) and Starlight 4.0.4.
2. Close the game. Download **Lab-Supplies-0.2.3.zip** from the [0.2.3 release page](https://github.com/Akiba275/Slime-Rancher-2-Lab-Supplies/releases/tag/v0.2.3) and extract it into the game folder containing `SlimeRancher2.exe`. The installed file should be `Mods/MaterialShop.dll`.
3. Launch the game, look for **Lab Supplies** in Starlight’s **Mods** list and load your single-player save. In the Chinese game interface, the shop is called 工坊补给.

SR2MP is optional. If you have it installed, you can shop as usual when playing solo. Trading pauses while you’re hosting, connecting to a host or playing in someone else’s session.
