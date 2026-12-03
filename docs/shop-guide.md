# 工坊补给参考手册 · Lab Supplies reference

[中文](#中文) · [English](#english) · [设置 / Settings](#设置--settings) · [材料表 / Catalog](#材料表--catalog)

## 中文

### 货源与每日补货

激活地图节点、揭开迷雾后，当地产出的材料从下一次补货起就有机会上架。只揭开彩虹原野、还没有发现特殊天气时，默认可以买到胶冻石、深层盐水和奇异钻石。天气材料看天气图鉴，在任何地区发现「闪电」都能解锁风暴玻璃和闪电微粒，发现「旋风」能解锁飘浮水晶。普通风和雷暴各有自己的词条。

全表有 15 种普通材料、6 种稀有材料。每个游戏日从两个类别中分别等概率抽取，默认上架 2 种普通材料、每种 4 件，以及 1 种稀有材料、1 件。一种材料即使有多个产地，也只参与一次抽选。候选少于货位时全部上架。当天售罄的货位留到换日，余量不累计。重开商店、同日读档和联机重连都会沿用当天的商品、单价和余量。

抽选前，商店会按材料配置键排序，再用存档名和游戏日确定当天的随机种子。普通与稀有货位分别抽选。生成后的货单会记录每项商品的单价、初始库存和剩余件数。

### 购买与存档

付款前会检查整单金额、货架余量和精炼器空间。以默认价购买两件胶冻石花 160 新币，买一颗奇异钻石花 900 新币。买来的材料可直接用于制造。即使此前还没采到过这种材料，也可以买第一件。浏览和购买都会保留原来的图鉴状态。

首次在原版旧档启用时，商店会按这个存档已经揭开的地图和发现的天气生成货架。从 0.2.3 升级时会保留已保存的当日货架，次日采用扩充后的货源。

从 0.3.1 起，交货失败时，钱包退款和精炼器数量分别核对。待处理的差额随存档保存，读档后继续处理，核对期间暂停购买。如果已有的货架记录损坏，商店会暂停销售，保留原记录，避免重置当天的余量。栏目标题和图标可以单独加载，当天入选的某项材料还没就绪时，其他已就绪的商品仍可购买。

### 联机

房主和所有客机安装同版工坊补给。全队共用房主的货源、配置、货架、钱包和精炼器。SR2MP 会用房主进度替换客机当前的进度，加入前请备份客机存档，或使用专用联机档。

在 0.3.1 中，房主核对订单并保存成交回执。客机等待确认时会重新登记并用原订单号查询，所以已成交的订单即使跨过游戏午夜，也能返回原结果。针对旧货架发起的新订单会被拒绝。

## English

### Supply and daily stock

Activate a map node to clear the fog. Materials from that area join the pool for the next restock. With only Rainbow Fields uncovered and no special weather discovered, the default shelf holds Jellystone, Deep Brine and Strange Diamond. Weather supplies use the Slimepedia wherever the discovery happens. Lightning Strike unlocks Storm Glass and Lightning Mote, and Cyclone unlocks Drift Crystal. Wind and Thunderstorm have separate entries.

The catalog has 15 common and 6 rare materials. Each in-game day the shop draws from the two groups separately, with equal odds within each group. By default it offers two common materials with four units each and one rare material with one unit. Each material enters the draw once, even if you’ve unlocked several of its sources. If there are fewer candidates than slots, all of them appear. Sold-out listings stay until the next day and leftover stock doesn’t carry over. Reopening the shop, reloading a save on the same day or reconnecting keeps the same items, prices and remaining stock.

Before the daily draw, the shop sorts eligible materials by their configuration keys. The save name and in-game day determine the random seed, with separate draws for common and rare slots. The saved shelf records each selected material’s unit price, opening stock and remaining units.

### Purchases and saves

The shop checks the cost, stock and refinery space for the entire order before taking payment. At the default prices, two Jellystone cost 160 Newbucks and one Strange Diamond costs 900. Purchases go straight to the refinery, ready for crafting. You can buy your first unit of a material before collecting it yourself. Browsing and buying leave its Slimepedia discovery status intact.

When you first install the mod on a vanilla save, the shop uses the maps and weather you’ve already discovered. Saves upgraded from 0.2.3 keep their saved shelf for the rest of that day. The expanded selection takes effect at the next restock.

As of 0.3.1, if delivery fails, the shop checks the wallet refund and the refinery adjustment independently. Outstanding adjustments are saved and resume on reload, with purchases paused until the counts are settled. A damaged shelf record also pauses sales and preserves the record so the day’s stock doesn’t refill. The category title and icon load independently of the items. If one of today’s materials is still loading, other available items can be bought in the meantime.

### Co-op

The host and all clients need the same version of Lab Supplies. The team shares the host’s supply pool, settings, shelf, wallet and refinery. SR2MP replaces a joining client’s current progress with the host’s, so back up the client save or use a dedicated co-op slot.

In 0.3.1 the host checks orders and keeps receipts for completed purchases. A client waiting for confirmation checks back in using its original order ID. A completed order returns its original result even after in-game midnight. A new order placed against an old shelf is declined.

## 设置 / Settings

在 Starlight 的 **Mod Config** 中修改，或退出游戏后编辑 `UserData/MelonPreferences.cfg`。联机时采用房主的设置，已生成的货架到下个游戏日才会采用改动。

Use **Mod Config** in Starlight, or close the game and edit `UserData/MelonPreferences.cfg`. The host’s settings apply in co-op. Changes take effect at the next daily restock.

| 分组 / Section | 配置键 / Key | 默认 / Default | 用途 / Effect |
| --- | --- | --- | --- |
| `MaterialShop` | `PriceMultiplier` | 2 | 每种材料的基础单价乘以此值，四舍五入至整数，最低 1 新币。 Multiplies each base price, rounded half-up to a whole Newbuck, with a minimum of 1. |
| `MaterialShop` | `CommonSlots` / `RareSlots` | 2 / 1 | 每天上架的普通／稀有材料种数，0 关闭该类别。 Daily common / rare varieties. Set to 0 to disable that category. |
| `MaterialShop` | `CommonStock` / `RareStock` | 4 / 1 | 每种入选材料的默认件数。 Default units of each common / rare material on the shelf. |
| `MaterialShop_Prices` | 单品配置键 / Material key | 见下表 / See catalog | 应用倍率前的单件基础价。 Unit price before the multiplier. |
| `MaterialShop_StockOverrides` | 单品配置键 / Material key | -1 | -1 沿用类别件数，0 移出货源，正整数指定上架件数。 Use -1 for category stock, 0 to remove the material, or a positive number for its stock when selected. |

例如，`RareSlots = 2` 在货源充足时每天可上架两种稀有材料。若只想在抽到奇异钻石那天多买一颗，在 `MaterialShop_StockOverrides` 下设置 `StrangeDiamond = 2` 即可。

Set `RareSlots = 2` to see two different rare materials a day once enough are unlocked. To buy a second Strange Diamond on days it appears, set `StrangeDiamond = 2` under `MaterialShop_StockOverrides`.

## 材料表 / Catalog

默认售价按两倍基础价计算，单位为新币。「首个节点」指该区域内任一符合条件的节点。只揭开 Sanctuary 不增加货源。

Prices are in Newbucks. The default unit price uses the 2× multiplier. “First node” means any qualifying map node in that area. Uncovering the Sanctuary node alone adds no materials.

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
