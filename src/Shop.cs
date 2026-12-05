using System.Reflection;
using System.Text.Json;
using HarmonyLib;
using Il2Cpp;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Economy;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppMonomiPark.SlimeRancher.UI.Shop;
using MelonLoader;
using Starlight.Expansion;
using Starlight.Saving;
using Starlight.Storage;
using UnityEngine;

namespace MaterialShop;

public sealed class ShopSave : RootSave
{
    [StoreInSave] public string ShelfJson = "";
}

public sealed record Offer(string Key, int Price, int OpeningStock, int Left);
public sealed record Shelf(int Day, Offer[] Offers)
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public long Revision { get; set; }
    public Dictionary<string, OrderReceipt> Receipts { get; init; } = new();
    public TradeRecovery? Recovery { get; set; }
    internal static Shelf ForDay(string saveName, int day, List<Offer> common, List<Offer> rare,
        int commonSlots, int rareSlots)
    {
        int seed = day;
        foreach (char c in saveName) seed = unchecked(seed * 31 + c);
        void Limit(List<Offer> pool, int slots, int categorySeed)
        {
            pool.Sort((a, b) => string.CompareOrdinal(a.Key, b.Key));
            var random = new System.Random(categorySeed);
            while (pool.Count > slots)
                pool.RemoveAt(random.Next(pool.Count));
        }
        Limit(common, commonSlots < 0 ? 2 : commonSlots, seed);
        Limit(rare, rareSlots < 0 ? 1 : rareSlots, seed ^ 0x3adc);
        return new Shelf(day, common.Concat(rare).ToArray());
    }
}

[StarlightLoadExpansion]
public sealed partial class Shop : StarlightExpansionV01
{
    protected override StarlightPackageInfo info => new()
    {
        ID = "local.ranch.materialshop", Name = "Lab Supplies", Author = "Local Ranch",
        Version = "0.3.4", IconPath = "art/LabSuppliesIcon.png",
        Description = "Daily science materials at ProntoMart. Purchases go straight to your refinery."
    };

    internal static Material[] Goods => MaterialCatalog.All;

    private static Shop current = null!;
    private readonly Dictionary<string, IdentifiableType> items = new();
    private readonly Dictionary<string, MelonPreferences_Entry<int>> prices = new();
    private readonly Dictionary<string, MelonPreferences_Entry<int>> stockOverrides = new();
    private readonly HashSet<string> configWarnings = new();
    private MelonPreferences_Entry<float> multiplier = null!;
    private MelonPreferences_Entry<int> commonStock = null!, rareStock = null!;
    private MelonPreferences_Entry<int> commonSlots = null!, rareSlots = null!;
    private Shelf? shelf;
    private ShopUI? terminal;
    private ShopPanel? panel;
    private IntPtr owner;
    private bool invalidSave;
    private const string SavedShelfEvent = "local.ranch.materialshop.saved-shelf.v1";
    private bool readNativeShelf;
    private IntPtr eventOwner;
    private string? unreadableShelf;
    private bool buying;
    private float nextRecovery;
    private bool recoveryWarned;
    private float nextCheck;

    public override void OnInitialize()
    {
        // 将本存档货架的价格和销量默认值登记到 MelonPreferences。
        current = this;
        var category = MelonPreferences.CreateCategory("MaterialShop", "Lab Supplies");
        multiplier = category.CreateEntry("PriceMultiplier", 2f, "Price multiplier");
        commonSlots = category.CreateEntry("CommonSlots", 2, "Common types per day");
        rareSlots = category.CreateEntry("RareSlots", 1, "Rare types per day");
        commonStock = category.CreateEntry("CommonStock", 4, "Units per common material");
        rareStock = category.CreateEntry("RareStock", 1, "Units per rare material");
        var priceSettings = MelonPreferences.CreateCategory("MaterialShop_Prices", "Lab Supplies base prices");
        var stockSettings = MelonPreferences.CreateCategory("MaterialShop_StockOverrides", "Lab Supplies daily stock (-1 = default, 0 = off)");
        foreach (var good in Goods)
        {
            prices[good.Key] = priceSettings.CreateEntry(good.Key, good.Price);
            stockOverrides[good.Key] = stockSettings.CreateEntry(good.Key, -1, dont_save_default: true);
        }
        CheckPreferenceTypes(Path.Combine(MelonLoader.Utils.MelonEnvironment.UserDataDirectory, "MelonPreferences.cfg"));
        MelonPreferences.OnPreferencesLoaded.Subscribe(CheckPreferenceTypes);

        // 仅跟随原版 ShopUI 的打开和关闭事件显示入口。
        HarmonyInstance.Patch(AccessTools.Method(typeof(ShopUIBase), "OnDisplayOpen"),
            postfix: new HarmonyMethod(typeof(Shop), nameof(OnTerminalOpened)));
        HarmonyInstance.Patch(AccessTools.Method(typeof(ShopUIBase), "OnDisplayClose"),
            prefix: new HarmonyMethod(typeof(Shop), nameof(OnTerminalClosed)));
        HarmonyInstance.Patch(AccessTools.Method(typeof(ShopUI), "Start"),
            postfix: new HarmonyMethod(typeof(Shop), nameof(OnTerminalOpened)));
        HarmonyInstance.Patch(AccessTools.Method(typeof(ShopUI), "OnDestroy"),
            prefix: new HarmonyMethod(typeof(Shop), nameof(OnTerminalClosed)));
        ShopPanel.Install(HarmonyInstance);
        HarmonyInstance.Patch(AccessTools.Method(typeof(ShopHomePage), nameof(ShopHomePage.Repopulate)),
            postfix: new HarmonyMethod(typeof(Shop), nameof(PopulatedHome)));
        HarmonyInstance.Patch(AccessTools.Method(typeof(EventRecordModel), nameof(EventRecordModel.Pull)),
            prefix: new HarmonyMethod(typeof(Shop), nameof(KeepShelfInSave)));
        MelonLogger.Msg("[MaterialShop] 单机商店已初始化");
    }

    internal static ShopPanel? Panel => current?.panel;

    private static void OnTerminalOpened(ShopUIBase __instance)
    {
        var shop = __instance.TryCast<ShopUI>();
        if (shop != null)
        {
            current.terminal = shop;
            MelonLogger.Msg($"[MaterialShop] 终端已载入 {shop.gameObject.scene.name}");
        }
    }

    private static void OnTerminalClosed(ShopUIBase __instance)
    {
        if (current.terminal && current.terminal!.Pointer == __instance.Pointer)
            current.CloseTerminal();
    }

    private void CloseTerminal()
    {
        if (panel != null) MelonLogger.Msg("[MaterialShop] 材料入口已关闭");
        panel?.Dispose();
        panel = null;
        terminal = null;
    }

    private static void PopulatedHome(ShopHomePage __instance)
    {
        var terminal = __instance.GetComponentInParent<ShopUI>(true);
        if (!terminal || terminal!._runtimeData == null) return;
        current.terminal = terminal;
        current.RefreshPanel();
    }

    public override void OnPlayerCoreUnload()
    {
        CloseTerminal();
        ResetNetwork();
        owner = IntPtr.Zero;
        eventOwner = IntPtr.Zero;
        shelf = null;
        items.Clear();
    }

    public override void OnEarlyCustomSaveDataReceived(RootSave data, LoadingGameSessionData session)
        => Bind(session.GameModel, ((ShopSave)data).ShelfJson);

    public override void OnEarlyNoCustomSaveDataReceived(LoadingGameSessionData session)
        => Bind(session.GameModel, null);

    private void Bind(GameModel model, string? serialized)
    {
        ResetNetwork();
        // 将货架绑定到这次加载的 model，包括回滚到同日较早存档的情况。
        owner = model.Pointer;
        eventOwner = model.eventRecordModel?.Pointer ?? IntPtr.Zero;
        readNativeShelf = string.IsNullOrEmpty(serialized);
        items.Clear();
        shelf = null;
        invalidSave = false;
        nextRecovery = 0;
        recoveryWarned = false;
        unreadableShelf = null;
        if (!string.IsNullOrEmpty(serialized)) RestoreShelf(serialized);
    }

    private void RestoreShelf(string serialized)
    {
        try
        {
            var saved = JsonSerializer.Deserialize<Shelf>(serialized);
            if (saved?.Offers == null || saved.Day < 0 || saved.Id == Guid.Empty || saved.Revision < 0 || saved.Receipts == null ||
                saved.Offers.Length > Goods.Length ||
                saved.Offers.Select(o => o.Key).Distinct().Count() != saved.Offers.Length ||
                saved.Offers.Any(o => !Goods.Any(g => g.Key == o.Key) || o.Price < 1 ||
                    o.OpeningStock < 1 || o.Left < 0 || o.Left > o.OpeningStock) ||
                saved.Receipts.Any(pair => !ValidReceipt(pair.Key, pair.Value, saved.Day)) ||
                saved.Recovery is { } r && (r.Wallet?.IsValid != true || r.Refinery?.IsValid != true ||
                    !saved.Offers.Any(o => o.Key == r.Key && r.Refinery.Limit <= o.Left &&
                        r.Wallet.Limit <= (long)o.Left * o.Price)))
                throw new InvalidDataException("货架记录无效");
            shelf = saved;
            MelonLogger.Msg($"[MaterialShop] Restored day {shelf.Day}, {shelf.Offers.Length} offers.");
        }
        catch (Exception ex)
        {
            unreadableShelf = serialized;
            invalidSave = true;
            MelonLogger.Error($"[MaterialShop] 货架读取失败，已关闭购买。{ex.Message}");
        }
    }

    private static void KeepShelfInSave(EventRecordModel __instance)
    {
        if (current.eventOwner != __instance.Pointer || current.shelf == null || current.invalidSave) return;
        var json = JsonSerializer.Serialize(current.shelf);
        var rows = new Il2CppSystem.Collections.Generic.Dictionary<string, EventRecordModel.Entry>();
        rows.Add(json, new EventRecordModel.Entry { eventKey = SavedShelfEvent, dataKey = json, count = 1 });
        __instance.table[SavedShelfEvent] = rows;
    }

    public override RootSave OnSaveCustomSaveData(SavingGameSessionData session)
    {
        // Starlight 把 ShelfJson 写入与钱包、精炼器相同的一代原版存档。
        var save = new ShopSave();
        if (owner == session.GameModel.Pointer)
            save.ShelfJson = unreadableShelf ?? (shelf == null ? "" : JsonSerializer.Serialize(shelf));
        return save;
    }

    public override void OnLateUpdate() => panel?.IconGlitch.Sync();

    public override void OnUpdate()
    {
        if (Time.unscaledTime < nextCheck)
            return;
        nextCheck = Time.unscaledTime + .25f;
        LoadNetworkSupport();
        if (!SceneContext.TryGet(out var scene) || scene.GameModel == null ||
            !scene.TimeDirector || !scene.PlayerState || scene.PlayerState._model == null)
            return;

        // 游戏日变化时即固定货架，避免揭雾后反复开店重抽。
        if (owner != scene.GameModel.Pointer)
            Bind(scene.GameModel, null);
        if (!invalidSave && !IsGuest)
            EnsureDay(scene);
        UpdateNetwork();
        if (!terminal || !terminal!.isActiveAndEnabled)
        {
            if (panel != null) CloseTerminal();
            return;
        }
        if (terminal._homePage?._buttons == null) return;
        if (!terminal._hasMultipleCategories && terminal._currentCategory != null &&
            !terminal._homePage.isActiveAndEnabled && terminal.LoadingScreenGameObject?.activeInHierarchy == false)
        {
            terminal._hasMultipleCategories = true;
            terminal.GoToHomePage();
        }
        RefreshPanel();
    }

    private void RefreshPanel()
    {
        var template = terminal!._homePage?._buttons?.FirstOrDefault(b => b && b._category?.IsDoneLoading == true);
        if (template == null) return;
        panel ??= new ShopPanel(terminal, this);
        panel.Refresh(template);
    }

    private void EnsureDay(SceneContext scene)
    {
        var day = scene.TimeDirector.CurrDay();
        if (scene.GameModel.eventRecordModel?.table == null || scene.GameModel.pedia?.unlocked == null) return;
        eventOwner = scene.GameModel.eventRecordModel.Pointer;
        if (readNativeShelf)
        {
            readNativeShelf = false;
            if (scene.GameModel.eventRecordModel.table.TryGetValue(SavedShelfEvent, out var rows))
            {
                if (rows?.Count == 1)
                    foreach (var row in rows) RestoreShelf(row.Key);
                else
                {
                    var damaged = new List<string>();
                    if (rows != null)
                        foreach (var row in rows) damaged.Add(row.Key);
                    unreadableShelf = JsonSerializer.Serialize(new { DamagedNativeRows = damaged });
                    invalidSave = true;
                    MelonLogger.Error("[MaterialShop] 备用货架记录异常，已保留原记录并暂停购买。");
                }
            }
        }
        if (shelf?.Recovery != null)
        {
            if (buying || Time.unscaledTime < nextRecovery) return;
            nextRecovery = Time.unscaledTime + 4;
            RecoverTrade(scene);
            if (shelf.Recovery != null) return;
        }
        if (invalidSave || shelf?.Day == day) return;
        var sources = UnlockedSources(scene);
        var common = new List<Offer>();
        var rare = new List<Offer>();
        var scale = multiplier.Value;
        if (!float.IsFinite(scale) || scale <= 0)
        {
            WarnConfig("PriceMultiplier");
            scale = 2f;
        }
        foreach (var good in Goods)
        {
            if ((good.Sources & sources) == 0) continue;
            var stock = stockOverrides[good.Key].Value;
            if (stock < -1) WarnConfig("MaterialShop_StockOverrides." + good.Key);
            if (stock < 0)
                stock = good.Rare ? NonNegative(rareStock, 1) : NonNegative(commonStock, 4);
            if (stock == 0) continue;
            var basePrice = prices[good.Key].Value;
            if (basePrice < 1)
            {
                WarnConfig("MaterialShop_Prices." + good.Key);
                basePrice = good.Price;
            }
            var rawPrice = Math.Round(basePrice * (double)scale, MidpointRounding.AwayFromZero);
            if (rawPrice > int.MaxValue)
            {
                WarnConfig("MaterialShop_Prices." + good.Key + " × PriceMultiplier");
                rawPrice = good.Price * 2;
            }
            var price = Math.Max(1, (int)rawPrice);
            (good.Rare ? rare : common).Add(new(good.Key, price, stock, stock));
        }
        var previous = shelf;
        shelf = Shelf.ForDay(GameContext.Instance.AutoSaveDirector.CurrentSaveGameName() ?? "", day,
            common, rare, NonNegative(commonSlots, 2), NonNegative(rareSlots, 1));
        if (previous != null)
            foreach (var (id, receipt) in previous.Receipts)
                if (receipt.Accepted)
                    shelf.Receipts[id] = receipt.ShelfId.HasValue ? receipt :
                        receipt with { ShelfId = previous.Id, Day = previous.Day };
        MelonLogger.Msg($"[MaterialShop] Day {day}, sources {sources}, {shelf.Offers.Length} offers.");
    }

    private int NonNegative(MelonPreferences_Entry<int> entry, int fallback)
    {
        if (entry.Value >= 0) return entry.Value;
        WarnConfig(entry.Identifier);
        return fallback;
    }

    private void WarnConfig(string key)
    {
        if (configWarnings.Add(key))
            MelonLogger.Warning($"[MaterialShop] Invalid setting {key}. Using the default.");
    }

    private void CheckPreferenceTypes(string path)
    {
        if (!string.Equals(Path.GetFileName(path), "MelonPreferences.cfg", StringComparison.OrdinalIgnoreCase) ||
            !File.Exists(path)) return;
        Tomlet.Models.TomlDocument document;
        try { document = Tomlet.TomlParser.ParseFile(path); }
        catch (Exception) { return; }
        foreach (var group in new[] { "MaterialShop", "MaterialShop_Prices", "MaterialShop_StockOverrides" })
        {
            if (!document.TryGetValue(group, out var value) || value is not Tomlet.Models.TomlTable table) continue;
            foreach (var pair in table)
            {
                var entry = MelonPreferences.GetEntry(group, pair.Key);
                if (entry == null) continue;
                try { Tomlet.TomletMain.To(entry.GetReflectedType(), pair.Value); }
                catch (Exception)
                {
                    entry.ResetToDefault();
                    WarnConfig(group + "." + pair.Key);
                }
            }
        }
    }

    internal Shelf? Today => IsGuest ? remoteShelf : shelf;
    internal bool HasStockConfigured => Goods.Any(g => (g.Rare ? rareSlots.Value : commonSlots.Value) != 0 &&
        (stockOverrides[g.Key].Value < 0 ? (g.Rare ? rareStock.Value : commonStock.Value) : stockOverrides[g.Key].Value) != 0);
    internal static SupplySource UnlockedSources(SceneContext scene)
    {
        var sources = SupplySource.None;
        var events = scene.GameModel.eventRecordModel?.table;
        if (events != null && events.TryGetValue("fogRevealed", out var nodes))
            foreach (var pair in nodes)
                if (pair.Value.count > 0) sources |= MaterialCatalog.FromNode(pair.Key);
        var discovered = scene.GameModel.pedia?.unlocked;
        if (discovered != null)
            foreach (var entry in discovered)
                if (entry) sources |= MaterialCatalog.FromWeather(entry.name);
        return sources;
    }
    internal IdentifiableType? Item(string key)
    {
        if (items.TryGetValue(key, out var cached) && cached) return cached;
        // 原版对象的名称与配置键分开保存，使用精炼器认可的 IdentifiableType。
        foreach (var item in Resources.FindObjectsOfTypeAll<IdentifiableType>())
        {
            foreach (var good in Goods)
                if (item.name == good.Asset) items[good.Key] = item;
        }
        return items.GetValueOrDefault(key);
    }

    internal static ICurrency Currency() =>
        GameContext.Instance.LookupDirector.CurrencyList.GetDefaultCurrency().Cast<ICurrency>();

    internal static bool IsMultiplayer()
    {
        // SR2MP 可选安装。网络端启动后交易立即停用，防止各客户端各扣一次。
        var main = AppDomain.CurrentDomain.GetAssemblies()
            .Select(a => a.GetType("SR2MP.Main", false)).FirstOrDefault(t => t != null);
        if (main == null) return false;
        foreach (var (role, flag) in new[] { ("Server", "IsRunning"), ("Client", "IsConnecting"),
                     ("Client", "IsConnected") })
        {
            var property = main.GetProperty(role, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
            if (property == null) return true;
            var instance = property.GetValue(null);
            if (instance != null && instance.GetType().GetProperty(flag)?.GetValue(instance) is not false)
                return true;
        }
        return false;
    }

    internal void LogDiamond(string action)
    {
        var item = Item("StrangeDiamond");
        if (item && SceneContext.TryGet(out var scene))
            MelonLogger.Msg($"[MaterialShop] {action} 奇异钻石图鉴={scene.PediaDirector.IsUnlocked(item)}");
    }

    internal string Buy(string key, int displayDay, int quantity)
    {
        if (!terminal || !terminal!.isActiveAndEnabled || !SceneContext.TryGet(out var scene) ||
            !TradingAvailable || panel?.IsVisiting != true)
            return "当前无法购买";
        if (IsGuest) return SendOrder(key, displayDay, quantity);
        var result = Settle(scene, key, displayDay, quantity);
        if (result == Delivered) BroadcastShelf();
        return result;
    }

    internal const string Delivered = "已送入精炼器";
    internal const string Submitted = "订单已提交";

    private void RecoverTrade(SceneContext scene)
    {
        var recovery = shelf!.Recovery!;
        void Report(Exception ex)
        {
            if (!recoveryWarned) MelonLogger.Warning($"[MaterialShop] 暂缓交易，等待恢复余额或材料数量。{ex.Message}");
            recoveryWarned = true;
        }
        try
        {
            var wallet = scene.PlayerState;
            var cash = Currency();
            recovery.Wallet.Restore(true, () => wallet.GetCurrency(cash),
                (before, after) => wallet.AddCurrency(cash, after - before, false, null));
        }
        catch (Exception ex) { Report(ex); }
        try
        {
            var item = Item(recovery.Key);
            if (item)
                recovery.Refinery.Restore(false, () => scene.GadgetDirector.GetItemCount(item),
                    (_, after) => SetRefineryCount(scene, item!, after));
        }
        catch (Exception ex) { Report(ex); }
        if (recovery.Wallet.Due == 0 && recovery.Refinery.Due == 0)
        {
            shelf.Recovery = null;
            recoveryWarned = false;
        }
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static void SetRefineryCount(SceneContext scene, IdentifiableType item, int count) =>
        scene.GameModel.gadgets.SetCount(item, count);

    private string Settle(SceneContext scene, string key, int displayDay, int quantity)
    {
        if (buying || invalidSave || IsGuest || scene.GameModel.Pointer != owner) return "当前无法购买";
        EnsureDay(scene);
        var row = shelf?.Offers.FirstOrDefault(o => o.Key == key);
        var item = Item(key);
        if (invalidSave || shelf?.Recovery != null || shelf?.Day != displayDay || row == null || quantity < 1 || row.Left < quantity || !item)
            return "货架已更新或此材料已售罄";

        // 在主线程重新读取钱包、精炼器容量和库存，按确认数量结算。
        var wallet = scene.PlayerState;
        var currency = Currency();
        var refinery = scene.GadgetDirector;
        int money = wallet.GetCurrency(currency), count = refinery.GetItemCount(item);
        long total = (long)quantity * row.Price;
        if (money < total) return "新币不足";
        if (!refinery.HasRefinerySpaceAvailable(item, quantity)) return "精炼器已满";
        buying = true;
        shelf!.Recovery = new(key, new(money, (int)total), new(count, quantity));
        try
        {
            wallet.SpendCurrency(currency, (int)total, null);
            // SetCount 更新原版制造读取的库存，避免经过背包拾取和商品图鉴详情。
            SetRefineryCount(scene, item!, checked(count + quantity));
            if (wallet.GetCurrency(currency) != money - total || refinery.GetItemCount(item) != count + quantity)
                throw new InvalidOperationException("原版余额或入库数量不符");
            shelf!.Offers[Array.IndexOf(shelf.Offers, row)] = row with { Left = row.Left - quantity };
            shelf.Revision++;
            shelf.Recovery = null;
        }
        catch (Exception ex)
        {
            RecoverTrade(scene);
            MelonLogger.Error($"[MaterialShop] 交易失败 {ex}");
            return "交易失败，请查看日志";
        }
        finally { buying = false; }
        MelonLogger.Msg($"[MaterialShop] {key} ×{quantity} 新币 {money}->{money-total} " +
            $"精炼器 {count}->{count+quantity} 余量 {row.Left}->{row.Left-quantity}");
        LogDiamond("交货后");
        return Delivered;
    }
}
