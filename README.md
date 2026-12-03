# Lab Supplies · 工坊补给

[中文使用说明](#中文使用说明) · [English](#english)

## 中文使用说明

「工坊补给」给《史莱姆牧场 2》温室里的立购坊添了一家材料商店。做装置时差几件材料，可以花新币补齐。0.2.3 版供应胶冻石、深层盐水和奇异钻石。

### 去哪里买？什么时候有货？

立购坊开放后，打开温室里的立购坊终端，在首页向右翻过已开放的原版商店，选择晶簇封面的「工坊补给」。点亮**彩虹原野两个地图节点中的任意一个**，揭开对应的地图迷雾，三种材料就都具备了上架条件。即使从未采过奇异钻石，也可以买到第一颗。

- **游玩中首次揭雾**：如果当天的货架已经生成，等到下一个游戏日才会到货。反复进出商店或读取同一天的存档都不会重新补货。
- **已有进度的单人存档**：直接安装即可。如果安装前已经揭雾，第一次载入这个存档就能按已有进度生成当天的货架。

### 每天卖什么？

| 材料 | 类别 | 基础单价 | 默认售价（新币／件） | 每日库存 |
| --- | --- | ---: | ---: | ---: |
| 胶冻石（Jellystone） | 普通 | 40 | 80 | 4 件 |
| 深层盐水（Deep Brine） | 普通 | 40 | 80 | 4 件 |
| 奇异钻石（Strange Diamond） | 稀有 | 450 | 900 | 1 件 |

默认每天上架两种普通材料和一种稀有材料，恰好涵盖本版的三种商品，所以每天都会见到这三样。选中材料可查看单价、架上余量和精炼器已有数量。选好件数并确认后，从钱包扣除新币，材料直接存入精炼器，可用于制造。例如，买两件深层盐水共花 160 新币，当天架上还剩两件。

购买不占背包格。浏览或买下第一颗奇异钻石时，钻石图鉴仍保持未发现状态。在野外亲自把它吸入背包，就会按原版规则点亮词条。

### 怎样调价格、上架种数和库存？

打开 Starlight 的 **Mod Config**，按下表中的英文名称找到对应设置。商店在每天补货时读取配置，已生成的当天货架会保留原有商品、价格和余量。

| 设置分组 | 配置项 | 默认值 | 用途 |
| --- | --- | ---: | --- |
| `MaterialShop` | `PriceMultiplier` | 2 | 所有材料共用的售价倍率。单件售价为该材料的基础单价乘以倍率，四舍五入为整数，最低 1 新币。 |
| `MaterialShop` | `CommonSlots` / `RareSlots` | 2 / 1 | 每天最多上架几**种**普通／稀有材料。 |
| `MaterialShop` | `CommonStock` / `RareStock` | 4 / 1 | 上架的每种普通／稀有材料，每天各卖几**件**。 |
| `MaterialShop_Prices` | `Jellystone` / `DeepBrine` / `StrangeDiamond` | 40 / 40 / 450 | 分别调整胶冻石、深层盐水、奇异钻石的基础单价。 |

例如，把 `CommonSlots` 调成 1，补货时会从胶冻石和深层盐水中抽一种，默认仍卖 4 件。把 `CommonStock` 调成 1 并保留两个普通货位，则两种都会上架，每种各卖 1 件。某类的种数或件数设为 0 即可关闭该类。种数调得再高，也只会从现有商品中选择。

### 安装与联机

1. 使用 Windows PC 版《史莱姆牧场 2》，先安装 [MelonLoader](https://github.com/LavaGang/MelonLoader/releases) 和 [Starlight Core Essentials](https://www.nexusmods.com/slimerancher2/mods/60)。本版验证过的组合为游戏 1.3.0、MelonLoader 0.7.3（x64）、Starlight 4.0.4。
2. 退出游戏，从 [0.2.3 发布页](https://github.com/Akiba275/Slime-Rancher-2-Lab-Supplies/releases/tag/v0.2.3) 下载 **Lab-Supplies-0.2.3.zip**，解压到含 `SlimeRancher2.exe` 的游戏目录。解压后应能找到 `Mods/MaterialShop.dll`。
3. 启动游戏，在 Starlight 的 **Mods** 列表里查找 **Lab Supplies**，然后载入单人存档。中文游戏界面的商店名为「工坊补给」。

SR2MP 是可选模组。装有 SR2MP 时仍可在单人存档购买。开启联机主机、正在连接或已加入他人房间时，工坊补给暂停交易。

## English

Lab Supplies adds a materials shop to ProntoMart in the Conservatory in *Slime Rancher 2*. If you’re a few materials short of crafting a gadget, you can buy the rest with Newbucks. Version 0.2.3 stocks Jellystone, Deep Brine and Strange Diamonds.

### Where is the shop, and when does stock unlock?

Once ProntoMart is open, use its terminal in the Conservatory. Scroll right past the unlocked shops and select the **Lab Supplies** card with the crystals on it. Reveal the map at **either of the two map nodes in Rainbow Fields** to unlock all three materials for sale. You can buy your first Strange Diamond even if you’ve never collected one.

- **Revealing the map during play.** If the shop has already generated today’s stock, the materials arrive the next in-game day. Reopening the shop or reloading a save from the same day won’t trigger another restock.
- **Installing on an existing single-player save.** You can keep playing the same save. If you had already revealed either node before installing the mod, the shop can stock its shelves the first day you load that save.

### What’s for sale each day?

| Material | Rarity | Base unit price | Default price (Newbucks each) | Daily stock |
| --- | --- | ---: | ---: | ---: |
| Jellystone | Common | 40 | 80 | 4 |
| Deep Brine | Common | 40 | 80 | 4 |
| Strange Diamond | Rare | 450 | 900 | 1 |

The default two common slots and one rare slot fit all three materials in this version, so you’ll see all three every day once unlocked. Select a material to see its unit price, how many are left on the shelf and how many you already have in the refinery. Choose a quantity and confirm to pay from your wallet and send the materials straight to the refinery for crafting. For example, buying two Deep Brine from a full shelf costs 160 Newbucks and leaves two for the rest of the day.

Purchases don’t use any Vacpack space. If you haven’t discovered the Strange Diamond yet, viewing it or buying your first one leaves its Slimepedia entry locked. Vac one up in the wild to unlock the entry as usual.

### How do I change prices, daily varieties and quantities?

Open **Mod Config** in Starlight and look for the settings below. The shop reads them at its daily restock. Once today’s stock has been generated, its selection, prices and remaining quantities are fixed for the day.

| Section | Setting | Default | What it controls |
| --- | --- | ---: | --- |
| `MaterialShop` | `PriceMultiplier` | 2 | Multiplier for all prices. The shop multiplies each material’s base price by this value and rounds to the nearest whole Newbuck (half up), with a minimum price of 1. |
| `MaterialShop` | `CommonSlots` / `RareSlots` | 2 / 1 | Maximum number of **different materials** offered each day in the common and rare categories, respectively. |
| `MaterialShop` | `CommonStock` / `RareStock` | 4 / 1 | Number of **units per material** stocked each day in the common and rare categories, respectively. |
| `MaterialShop_Prices` | `Jellystone` / `DeepBrine` / `StrangeDiamond` | 40 / 40 / 450 | Base unit price for each of the three materials, respectively. |

For example, set `CommonSlots` to 1 and each restock will pick either Jellystone or Deep Brine, with four units at the default stock setting. Keep both common slots and set `CommonStock` to 1 to offer one unit of each instead. Setting a category’s slots or stock to 0 disables it. Raising its slot count above the number of available materials still draws from the same selection.

### Installation and multiplayer

1. On the Windows PC version of *Slime Rancher 2*, install [MelonLoader](https://github.com/LavaGang/MelonLoader/releases) and [Starlight Core Essentials](https://www.nexusmods.com/slimerancher2/mods/60). Version 0.2.3 was tested with game version 1.3.0, MelonLoader 0.7.3 (x64) and Starlight 4.0.4.
2. Close the game. Download **Lab-Supplies-0.2.3.zip** from the [0.2.3 release page](https://github.com/Akiba275/Slime-Rancher-2-Lab-Supplies/releases/tag/v0.2.3) and extract it into the game folder containing `SlimeRancher2.exe`. The installed file should be `Mods/MaterialShop.dll`.
3. Launch the game, look for **Lab Supplies** in Starlight’s **Mods** list and load your single-player save. In the Chinese game interface, the shop is called 工坊补给.

SR2MP is optional. With it installed, you can still buy materials in single-player. Lab Supplies pauses trading while you host a multiplayer game, connect to a host or play in someone else’s session.
