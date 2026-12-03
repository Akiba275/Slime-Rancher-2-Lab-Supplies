# Lab Supplies · 工坊补给

[中文使用说明](#中文使用说明) · [English](#english) · [材料一览 / Material catalog](#材料一览-material-catalog)

## 中文使用说明

做装置还差两份胶冻石，或是迟迟等不到一缕闪电微粒？下次回温室，可以顺路去立购坊看看。工坊补给共有 **21 种科技材料**，其中普通材料 15 种，稀有材料 6 种。默认每天从你已解锁的货源里挑 **2 种普通材料，每种 4 件，再加 1 种稀有材料，只有 1 件**。

立购坊开门后，在温室终端首页往右翻，找那张画着一簇水晶的卡片。点选商品能看到单价、架上余量和精炼器里已有的数量。选好件数付新币，材料就会直接进精炼器，可以拿去做装置。买两件胶冻石花 160 新币。即使从没采到过奇异钻石，也可以买下第一颗，默认 900 新币。图鉴要等你在野外亲手吸进背包才会点亮。钱包或精炼器空间不够时，整单取消。

### 揭雾与补货

激活地图节点、揭开迷雾，当地材料就有机会在次日上架。只揭开彩虹原野、还没发现特殊天气时，货架上恰好是胶冻石、深层盐水和奇异钻石。同一种材料有多个产地，抽到它的机会仍和同类的其他材料相同。

天气材料在任何地区都能解锁。天气图鉴点亮「闪电」后，风暴玻璃和闪电微粒加入货源。点亮「旋风」后，飘浮水晶也会加入。普通的「风」和「雷暴」各有自己的词条。

每个游戏日只进一次货。候选少于货位时会全部上架，卖完就要等下一天。当天重开商店、读档或重连，价格和余量都照旧。新解锁的材料和改过的配置从下次补货生效，前一天剩下的库存不会累加。

**可以直接载入旧档。** 首次安装时，商店会按已有地图和天气进度上货。从 0.2.3 升级，如果当天已经进过货，就先保留原货单和余量，换日再从新货源里抽。

### 0.3.1 更新

如果交货失败，商店会先尝试退回新币。还有材料数量需要核对时，商店会暂时停购，把进度写进存档，读档后接着处理。如果已有的货架记录损坏，商店也会暂停销售，避免把当天卖掉的材料重新补满。首次安装模组的原版旧档可以照常开店。

联机购买时，即使房主暂时失去了访客登记，客机也会自动重新登记并找回原订单。哪怕确认时已过了游戏里的午夜，一单也只扣一次钱、交一次货。请房主和所有客机一起升级到 0.3.1。

工坊补给的标题和图标现在可以独立加载。如果当天选中的某种材料加载得慢，其他材料仍可购买，迟到的那一种准备好后会出现在同一张货架上。

### 联机

房主和每位客机都要安装同一版工坊补给。大家共用房主的货单、售价、钱包和精炼器，最后一件售出后，全队都能看到售罄。重连后能看到当前余量，等待同步时会暂停购买。SR2MP 会用房主进度替换客机当前的进度，加入前请备份或使用专用客机存档。

### 安装与配置

1. Windows 版先安装 MelonLoader 和 Starlight Core Essentials。验证组合为游戏 1.3.0、MelonLoader 0.7.3 x64 和 Starlight 4.0.4。联机另需 Ranching Together（SR2MP）0.3.9。[MelonLoader](https://github.com/LavaGang/MelonLoader/releases) · [Starlight](https://www.nexusmods.com/slimerancher2/mods/60)
2. 退出游戏，将 **Lab-Supplies-0.3.1.zip** 解压到 `SlimeRancher2.exe` 所在目录。升级时覆盖旧 DLL。解压后应有 `Mods/MaterialShop.dll` 和 `UserData/local.ranch.materialshop/MaterialShop.SR2MP.dll`。[下载 0.3.1](https://github.com/Akiba275/Slime-Rancher-2-Lab-Supplies/releases/tag/v0.3.1)
3. 启动游戏，在 Starlight 的 **Mods** 列表里找到 **Lab Supplies**。想改价格或库存，可以打开 **Mod Config**，也可以退出游戏编辑 `UserData/MelonPreferences.cfg`。联机时以房主设置为准。

| 设置分组 | 配置项 | 默认值 | 用途说明 |
| --- | --- | ---: | --- |
| `MaterialShop` | `PriceMultiplier` | `2` | 全店售价倍率。基础价乘以倍率后按四舍五入（半入）取整，最低 `1` 新币。 |
| `MaterialShop` | `CommonSlots` / `RareSlots` | `2` / `1` | 每天最多上架几**种**普通／稀有材料（品种货位数）。设为 `0` 则该类别整类不上架。 |
| `MaterialShop` | `CommonStock` / `RareStock` | `4` / `1` | 上架的每种普通／稀有材料，每天默认可售几**件**。 |
| `MaterialShop_Prices` | `<配置键>` | 见材料表 | 按材料配置键单独修改基础价（单位：新币，乘倍率前）。 |
| `MaterialShop_StockOverrides` | `<配置键>` | `-1` | 按材料配置键单独覆盖每日件数：`-1` 跟随类别默认件数，`0` 停卖该材料，正整数指定该材料上架时每天卖几**件**。 |

例如，把 `RareSlots` 调到 2，解锁足够货源后每天能买到两种稀有材料。只想在抽到奇异钻石那天多买一颗，就在 `MaterialShop_StockOverrides` 里把 `StrangeDiamond` 改成 2。

## English

Short on Jellystone for a gadget, or still waiting for a Lightning Mote? Stop by ProntoMart the next time you’re back at the Conservatory. Lab Supplies carries **21 Slime Science resources**: 15 common and 6 rare. By default, each day it picks **two common materials, four units of each, and one rare material with a single unit for sale** from the supplies you’ve unlocked.

Once ProntoMart opens, scroll right at the Conservatory terminal and look for the card with a cluster of crystals. Select a material to see its price, what’s left on the shelf and how much you already have in the refinery. Choose a quantity, pay in Newbucks and your order goes straight to the refinery, ready for crafting. Two Jellystone cost 160 Newbucks. You can even buy your first Strange Diamond for 900. Its Slimepedia entry will wait until you vac one up in the wild. If you’re short on funds or refinery space, the whole order is cancelled.

### Finding supplies and restocking

Activate a map node to clear the fog. Materials from that area can appear at the next daily restock. If you’ve only uncovered Rainbow Fields and haven’t discovered any special weather, you’ll find Jellystone, Deep Brine and Strange Diamond on the shelf. Resources found in several regions have the same odds as other materials in their rarity group.

Weather discoveries count wherever they happen. The **Lightning Strike** Slimepedia entry unlocks Storm Glass and Lightning Mote. **Cyclone** unlocks Drift Crystal. Ordinary Wind and Thunderstorm have their own entries.

The shop restocks once per in-game day. If there are fewer eligible materials than slots, all of them go on sale. Sold-out items stay sold out until tomorrow. Reopening the shop, reloading a save or reconnecting keeps today’s prices and remaining stock. New discoveries and settings take effect at the next restock. Leftovers don’t carry over.

**You can keep your existing save.** The first time you load it, the shop stocks its shelves using the maps and weather entries you’ve already discovered. Saves upgraded from 0.2.3 keep the rest of their current day’s stock. The larger pool comes into play the following day.

### What's new in 0.3.1

If a delivery fails, the shop can refund your Newbucks even while it’s still sorting out the refinery count. Purchases pause until the count is settled. If you save and quit, the shop picks up where it left off when you reload. A damaged shelf record also pauses sales so that items you’ve already bought don’t restock that day. Existing vanilla saves can still open the shop normally when you first install the mod.

In co-op, if the host loses track of a visitor, the client checks back in and follows up on the same order. Even if the receipt arrives after in-game midnight, you pay once and receive the items once. The host and all clients should update to 0.3.1 together.

The Lab Supplies title and icon now load on their own. If one of today’s materials takes longer to load, you can shop for the others right away. The missing material appears on the same shelf once it’s ready.

### Multiplayer

The host and every client need the same version of Lab Supplies. Everyone shares the host’s stock, prices, wallet and refinery. Once the last unit is sold, everyone sees it as sold out. Reconnecting brings back the current balance of stock, and purchases pause while the shop is waiting to sync. SR2MP replaces the client’s current progress with the host’s when joining a session, so back up your save or use a dedicated co-op slot.

### Installation and configuration

1. On Windows, install MelonLoader and Starlight Core Essentials. The tested versions are Slime Rancher 2 1.3.0, MelonLoader 0.7.3 x64 and Starlight 4.0.4. For co-op, also install Ranching Together (SR2MP) 0.3.9. [MelonLoader](https://github.com/LavaGang/MelonLoader/releases) · [Starlight](https://www.nexusmods.com/slimerancher2/mods/60)
2. Close the game. Extract **Lab-Supplies-0.3.1.zip** into the folder containing `SlimeRancher2.exe`, replacing the old DLL when upgrading. Check for both `Mods/MaterialShop.dll` and `UserData/local.ranch.materialshop/MaterialShop.SR2MP.dll`. [Download 0.3.1](https://github.com/Akiba275/Slime-Rancher-2-Lab-Supplies/releases/tag/v0.3.1)
3. Launch the game and look for **Lab Supplies** in Starlight’s **Mods** list. To adjust the shop, open **Mod Config** or close the game and edit `UserData/MelonPreferences.cfg`. In co-op, the host’s settings apply.

| Section | Setting | Default | What it controls |
| --- | --- | ---: | --- |
| `MaterialShop` | `PriceMultiplier` | `2` | Multiplies every base price. Final unit prices round half-up to the nearest whole Newbuck, with a minimum of `1` Newbuck. |
| `MaterialShop` | `CommonSlots` / `RareSlots` | `2` / `1` | How many **different varieties** of common or rare materials can appear each day. Set to `0` to take that entire category off the shelves. |
| `MaterialShop` | `CommonStock` / `RareStock` | `4` / `1` | Default daily quantity (**units** for sale) for **each** listed common or rare material. |
| `MaterialShop_Prices` | `<ConfigKey>` | See catalog | Base price in Newbucks (before `PriceMultiplier`) for each individual material key. |
| `MaterialShop_StockOverrides` | `<ConfigKey>` | `-1` | Per-material daily unit override: `-1` uses the category’s `CommonStock`/`RareStock`, `0` stops selling that material, and a positive integer sets how many **units** go on sale when it’s picked. |

For example, setting `RareSlots` to 2 gives you two different rare materials per day once you’ve unlocked enough of them. To buy a second Strange Diamond on days when it turns up, set `StrangeDiamond` to 2 under `MaterialShop_StockOverrides`.

## 材料一览 Material Catalog

单价单位为新币，默认售价按全店倍率 2 计算。「首个节点」指该区域任一符合条件的节点。单独揭开 Sanctuary 不增加货源。

Prices are in Newbucks and include the default 2× multiplier in the **Default** column. “First node” means any qualifying node in the area. The Sanctuary node alone adds no materials.

| 材料 / Material | 配置键 / Config Key | 类别 / Rarity | 基础价 / Base | 默认售价 / Default | 解锁条件 / Unlock Condition |
| --- | --- | --- | ---: | ---: | --- |
| 胶冻石 · Jellystone | `Jellystone` | 普通 / Common | 40 | 80 | 彩虹原野首个节点 / First node in Rainbow Fields |
| 深层盐水 · Deep Brine | `DeepBrine` | 普通 / Common | 40 | 80 | 彩虹原野首个节点 / First node in Rainbow Fields |
| 辉光矿石 · Radiant Ore | `RadiantOre` | 普通 / Common | 60 | 120 | 灰烬山谷或星光滨岸首个节点 / First node in Ember Valley or Starlight Strand |
| 嗡嗡蜂蜡 · Buzz Wax | `BuzzWax` | 普通 / Common | 60 | 120 | 灰烬山谷或星光滨岸首个节点 / First node in Ember Valley or Starlight Strand |
| 丝滑细沙 · Silky Sand | `SilkySand` | 普通 / Common | 80 | 160 | 灰烬山谷或星光滨岸首个节点 / First node in Ember Valley or Starlight Strand |
| 原油 · Primordy Oil | `PrimordyOil` | 普通 / Common | 80 | 160 | 灰烬山谷首个节点 / First node in Ember Valley |
| 天然蜂蜜 · Wild Honey | `WildHoney` | 普通 / Common | 100 | 200 | 星光滨岸首个节点 / First node in Starlight Strand |
| 熔岩粉尘 · Lava Dust | `LavaDust` | 普通 / Common | 100 | 200 | 灰烬山谷西侧火山区节点 / Western volcano node in Ember Valley |
| 完美雪花 · Perfect Snowflake | `PerfectSnowflake` | 普通 / Common | 80 | 160 | 落粉峭壁首个节点 / First node in Powderfall Bluffs |
| 史莱姆化石 · Slime Fossil | `SlimeFossil` | 普通 / Common | 100 | 200 | 落粉峭壁首个节点 / First node in Powderfall Bluffs |
| 锡花瓣 · Tin Petal | `TinPetal` | 普通 / Common | 120 | 240 | 灰色迷宫首个节点，任一入口均可 / First node in Grey Labyrinth (any entrance) |
| 岩浆蜂巢 · Magma Comb | `MagmaComb` | 普通 / Common | 100 | 200 | 灰色迷宫熔岩区（Lava Depths）节点 / Lava Depths node in Grey Labyrinth |
| 水绿玻璃 · Aqua Glass | `AquaGlass` | 普通 / Common | 100 | 200 | 灰色迷宫水利设施区（Waterworks，Aquarium 节点） / Waterworks (Aquarium node) in Grey Labyrinth |
| 梦幻泡泡 · Dream Bubble | `DreamBubble` | 普通 / Common | 120 | 240 | 灰色迷宫梦境区（Dream Land）节点 / Dream Land node in Grey Labyrinth |
| 黑靛蓝晶石 · Black Indigonium | `BlackIndigonium` | 普通 / Common | 100 | 200 | 灰色迷宫棱镜核心周边（Prismacore Surroundings）节点 / Prismacore Surroundings node in Grey Labyrinth |
| 奇异钻石 · Strange Diamond | `StrangeDiamond` | 稀有 / Rare | 450 | 900 | 彩虹原野、灰烬山谷、星光滨岸、落粉峭壁、灰色迷宫中任一区域的首个节点 / First node in any of Rainbow Fields, Ember Valley, Starlight Strand, Powderfall Bluffs or Grey Labyrinth |
| 太阳液 · Sun Sap | `SunSap` | 稀有 / Rare | 500 | 1000 | 落粉峭壁首个节点，或灰色迷宫生态园（Terrarium）任一节点 / First node in Powderfall Bluffs, or any Terrarium node in Grey Labyrinth |
| 蜂王浆 · Royal Jelly | `RoyalJelly` | 稀有 / Rare | 500 | 1000 | 灰色迷宫棱镜核心周边（Prismacore Surroundings）节点 / Prismacore Surroundings node in Grey Labyrinth |
| 风暴玻璃 · Storm Glass | `StormGlass` | 稀有 / Rare | 240 | 480 | 天气图鉴「闪电」已解锁 / Weather Slimepedia entry "Lightning Strike" unlocked |
| 闪电微粒 · Lightning Mote | `LightningMote` | 稀有 / Rare | 280 | 560 | 天气图鉴「闪电」已解锁 / Weather Slimepedia entry "Lightning Strike" unlocked |
| 飘浮水晶 · Drift Crystal | `DriftCrystal` | 稀有 / Rare | 240 | 480 | 天气图鉴「旋风」已解锁 / Weather Slimepedia entry "Cyclone" unlocked |
