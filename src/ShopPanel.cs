using HarmonyLib;
using Il2Cpp;
using Il2CppMonomiPark.SlimeRancher.Economy;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppMonomiPark.SlimeRancher.Shop;
using Il2CppMonomiPark.SlimeRancher.Shop.Runtime;
using Il2CppMonomiPark.SlimeRancher.UI.Framework;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.CommonControls;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Components;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Interaction;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Interaction.Focus;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Layout;
using Il2CppMonomiPark.SlimeRancher.UI.Shop;
using Il2CppMonomiPark.SlimeRancher.UI.Shop.Pages;
using Il2CppMonomiPark.SlimeRancher.Util;
using Il2CppTMPro;
using MelonLoader;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using Object = UnityEngine.Object;
using NativeItems = Il2CppSystem.Collections.Generic.List<Il2CppMonomiPark.SlimeRancher.Shop.Runtime.ShopRuntimeItem>;
using ItemSequence = Il2CppSystem.Collections.Generic.IEnumerable<Il2CppMonomiPark.SlimeRancher.Shop.Runtime.ShopRuntimeItem>;

namespace MaterialShop;

internal sealed class ShopPanel : IDisposable
{
    private readonly ShopUI terminal;
    private readonly Shop shop;
    private readonly Dictionary<IntPtr, Offer> offers = new();
    private readonly Dictionary<string, LocalizedString> descriptions = new();
    private readonly Dictionary<string, string> details = new();
    private readonly NativeItems stock = new();
    internal ShopIconGlitch IconGlitch { get; } = new();
    private readonly Il2CppSystem.Collections.Generic.List<ShopItemButton> visibleButtons = new();
    private ShopHomeCategoryButton? card;
    private ShopItemCategoryDescription? definition;
    private ShopCategoryRuntime? category;
    private ShopCategoryStyleMapping.StyleMapping? mapping;
    private ScrollArea? carousel;
    private ChildCountPresetLayouts? presets;
    private Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<ChildCountPresetLayouts.LayoutSet>? originalSets;
    private StringTable? table;
    private ShopStyle? style;
    private Texture2D? cover;
    private Sprite? banner;
    private Texture2D? iconTexture;
    private Sprite? icon;
    private readonly HashSet<string> missingItems = new();
    private float nextAssetCheck;
    private TextMeshProUGUI? emptyLabel;
    private readonly List<GameObject> hiddenForEmptyShelf = new();
    private bool initialized, failed, visiting, returning, chinese;
    private string shownNotice = "";
    private int day = -1;
    private Guid shelfId;
    private string? restockedFocus;
    internal bool IsVisiting => visiting;
    private float savedScroll;
    private bool introSeen;
    private float restoreAfter;

    internal ShopPanel(ShopUI terminal, Shop shop)
    {
        this.terminal = terminal;
        this.shop = shop;
    }

    internal static void Install(HarmonyLib.Harmony harmony)
    {
        ShopIconGlitch.Install(harmony);
        // 仅对本栏目 category 和本日商品 offers 替换数据和成交处理。
        void Patch(Type type, string method, string handler) => harmony.Patch(AccessTools.Method(type, method),
            prefix: new HarmonyMethod(typeof(ShopPanel), handler));
        Patch(typeof(ShopCategoryRuntime), nameof(ShopCategoryRuntime.GetRuntimeItems), nameof(Items));
        Patch(typeof(ShopRuntimeItem), nameof(ShopRuntimeItem.ShouldUnlockPediaOnView), nameof(Pedia));
        Patch(typeof(ShopRuntimeItem), nameof(ShopRuntimeItem.TryPurchase), nameof(Buy));
        Patch(typeof(ShopRuntimeItem), "get_Description", nameof(Description));
        Patch(typeof(ShopRuntimeItem), nameof(ShopRuntimeItem.GetOwnedCount), nameof(Owned));
        Patch(typeof(ShopRuntimeItem), nameof(ShopRuntimeItem.GetAcquirableCount), nameof(Available));
        Patch(typeof(ShopRuntimeItem), nameof(ShopRuntimeItem.CanAcquireIgnoringCosts), nameof(CanAcquire));
        Patch(typeof(ShopRuntimeItem), nameof(ShopRuntimeItem.CanAcquireIgnoringCostsByRefId), nameof(CanAcquire));
        Patch(typeof(ShopRuntimeItem), "get_IsSoldOut", nameof(SoldOut));
        Patch(typeof(ShopItemLinkedIdentifiableDisplay), "TryShowRelatedIdentifiableFor", nameof(LinkedItem));
        Patch(typeof(ShopItemButton), "UpdateForegroundForItem", nameof(HasForeground));
        harmony.Patch(AccessTools.Method(typeof(ShopUIBase), "GoToHomePage"),
            prefix: new HarmonyMethod(typeof(ShopPanel), nameof(ReturningHome)));
        harmony.Patch(AccessTools.Method(typeof(ChildCountPresetLayouts), nameof(ChildCountPresetLayouts.ApplyLayoutToChildren)),
            postfix: new HarmonyMethod(typeof(ShopPanel), nameof(PlacedChildren)));
    }

    internal void Refresh(ShopHomeCategoryButton template)
    {
        if (failed) return;
        if (!initialized)
        {
            try
            {
                var title = template._category?.DisplayName;
                if (title == null || LocalizationSettings.SelectedLocale == null) return;
                table = LocalizationSettings.StringDatabase.GetTable(title.TableReference);
                if (!table) return;
                Attach(template);
                initialized = true;
            }
            catch (Exception ex)
            {
                failed = true;
                Dispose();
                MelonLogger.Error($"[MaterialShop] 无法创建材料栏目 {ex}");
                return;
            }
        }
        // 读入新的游戏日货架，保持打开中的原版商品列表和钱包同步。
        if (shop.Today is { } shelf && (shelf.Day != day || shelf.Id != shelfId))
            Restock(shelf);
        else if (missingItems.Count > 0 && shop.Today is { } current && Time.unscaledTime >= nextAssetCheck)
        {
            nextAssetCheck = Time.unscaledTime + 2;
            if (missingItems.Any(key => shop.Item(key))) Restock(current);
        }
        else if (shop.Today == null && day != -1)
            Restock(new Shelf(-1, Array.Empty<Offer>()) { Id = Guid.Empty });
        if (terminal._homePage.isActiveAndEnabled)
            PositionCard();
        if (visiting && terminal._currentCategory == null && terminal._homePage.isActiveAndEnabled &&
            !terminal.LoadingScreenGameObject.activeInHierarchy && !terminal._categoryBlurbDisplay._isShowing)
            ReturningHome(terminal);
        if (visiting)
        {
            RefreshNotice();
            RefreshDetails();
            if (restockedFocus != null && terminal._horizontalLayoutPage.isActiveAndEnabled &&
                !terminal._categoryBlurbDisplay._isShowing)
            {
                var focus = FocusManager.CurrentFocus;
                var rows = terminal._horizontalLayoutPage.GetComponentsInChildren<ShopItemButton>(false);
                if (!focus && rows.Length > 0)
                {
                    var target = rows.FirstOrDefault(b => b.Item != null && offers.TryGetValue(b.Item.Pointer, out var row) &&
                        row.Key == restockedFocus) ?? rows.FirstOrDefault(b => b.Item != null);
                    if (target) FocusManager.SetFocus(target!.gameObject, InteractionCause.PROGRAMMATIC);
                }
                if (FocusManager.CurrentFocus) restockedFocus = null;
            }
        }
        if (returning && terminal._homePage.isActiveAndEnabled && Time.unscaledTime >= restoreAfter &&
            !terminal.LoadingScreenGameObject.activeInHierarchy && card)
        {
            returning = false;
            FocusManager.SetFocus(card!.gameObject, InteractionCause.PROGRAMMATIC);
            carousel?.SetScrollPositionNormalized(savedScroll);
            MelonLogger.Msg("[MaterialShop] 已返回材料栏目");
        }
    }

    private void Attach(ShopHomeCategoryButton template)
    {
        // 从当前语言的游戏字符串表 table 注册本栏目的标题、说明及库存文字。
        chinese = LocalizationSettings.SelectedLocale.Identifier.Code.StartsWith("zh", StringComparison.OrdinalIgnoreCase);
        definition = ScriptableObject.CreateInstance<ShopItemCategoryDescription>();
        definition.name = "MaterialShop.Category";
        definition._assetGuid = "48ab16d970cb4dd4aa21e9af349288e3";
        definition._analyticsName = "MaterialShop";
        definition._displaySortOrder = int.MaxValue;
        definition._uiDisplayType = CategoryUIDisplayType.HORIZONTAL_ROW;
        string title = chinese ? "工坊补给" : "Lab Supplies";
        definition._displayName = Text("name", title);
        shownNotice = Notice();
        definition._description = Text("tagline", shownNotice);
        definition._displayNameSprite = new LocalizedSprite();
        category = new ShopCategoryRuntime(new ShopRuntimeDescriptionDirectProvider(definition).Cast<IShopRuntimeDescriptionProvider>(),
            template._category._config, new Il2CppSystem.Collections.Generic.List<IShopCategoryProvider>().Cast<Il2CppSystem.Collections.Generic.IEnumerable<IShopCategoryProvider>>(),
            new Il2CppSystem.Collections.Generic.List<IShopSchedule>().Cast<Il2CppSystem.Collections.Generic.IEnumerable<IShopSchedule>>());

        // 用独立封面 banner 和晶矿配色创建 style，原版分类继续使用各自的样式。
        cover = LoadTexture("MaterialShop.MineralCounter.bgra.gz", 864, 512);
        cover.wrapMode = TextureWrapMode.Clamp;
        banner = CreateCardBanner(cover);
        var source = terminal._runtimeData._dataProvider.TryCast<ShopRuntimeAddressablesDataProvider>()?._categories.ToArray()
            .FirstOrDefault(c => c.IsDoneLoading && c.UIDisplayType == CategoryUIDisplayType.HORIZONTAL_ROW);
        var sourceStyle = source != null ? terminal._styleMapping.GetStyleFor(source.DescriptionAsset) : terminal._defaultStyle;
        style = Object.Instantiate(sourceStyle ? sourceStyle : terminal._defaultStyle);
        style.name = "MaterialShop.Style";
        style.BannerImage = banner;
        iconTexture = LoadTexture("MaterialShop.Icon.bgra.gz", 128, 128);
        icon = Sprite.Create(iconTexture, new Rect(0, 0, iconTexture.width, iconTexture.height), new Vector2(.5f, .5f));
        style.LogoIcon = icon;
        var header = style.HeaderFooter;
        header.BackgroundColor = new Color32(22, 64, 77, 255);
        header.ForegroundColor = Color.white;
        style.HeaderFooter = header;
        var background = terminal._defaultStyle.Background;
        background.BackgroundColor = new Color32(225, 244, 222, 255);
        Color mint = new Color32(202, 232, 211, 255);
        background.BackgroundTint = new Color32(228, 246, 225, 255);
        background.AccentBackgroundColor = mint;
        style.Background = background;
        var content = style.Content;
        content.TitleColor = content.ContentColor = new Color32(22, 60, 68, 255);
        content.AccentColor = new Color32(21, 117, 111, 255);
        style.Content = content;
        mapping = new ShopCategoryStyleMapping.StyleMapping { Category = definition, Style = style };
        terminal._styleMapping._styles.Add(mapping);

        // 把独立卡片 card 放到原版横向容器中，保留七个原版按钮的顺序和绑定。
        var list = template.transform.parent;
        carousel = list.GetComponentInParent<ScrollArea>();
        presets = list.GetComponent<ChildCountPresetLayouts>();
        ExtendLayout();
        card = Object.Instantiate(template, list, false);
        card.name = "MaterialShop.CategoryButton";
        card.transform.SetAsLastSibling();
        card.SetData(category);
        var logo = card._textEvent.GetComponent<LocalizedLogoVisibilityEvent>();
        card._logoSpriteEvent.enabled = false;
        logo?.SetSprite(null);
        logo?.SetText(title);
        var label = card._textEvent.GetComponentInChildren<TextMeshProUGUI>(true);
        if (label) label!.text = title;
        card.Clicked = (Action<ShopCategoryRuntime>)(_ => Open());
        card.gameObject.SetActive(true);
        var splash = card._splashImage;
        splash.useSpriteMesh = true;
        list.GetComponent<LayoutManager>()?.ForceTreeRebuild();
        presets?.ApplyLayoutToChildren();
        MelonLogger.Msg("[MaterialShop] 材料入口已创建");
    }

    private static Sprite CreateCardBanner(Texture2D texture)
    {
        var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
            new Vector2(.5f, .5f), 100, 0, SpriteMeshType.FullRect);
        float radius = texture.width / 8f;
        var centers = new[] { new Vector2(radius, radius), new Vector2(radius, texture.height - radius),
            new Vector2(texture.width - radius, texture.height - radius), new Vector2(texture.width - radius, radius) };
        const int segments = 16;
        int perimeter = centers.Length * (segments + 1);
        var vertices = new Vector2[perimeter + 1];
        var triangles = new ushort[perimeter * 3];
        vertices[0] = new Vector2(texture.width, texture.height) * .5f;
        for (int i = 0; i < perimeter; i++)
        {
            int corner = i / (segments + 1);
            float angle = (-90 - 90 * corner - 90f * (i % (segments + 1)) / segments) * Mathf.Deg2Rad;
            vertices[i + 1] = centers[corner] + radius * new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            triangles[3 * i + 1] = (ushort)(i + 1);
            triangles[3 * i + 2] = (ushort)((i + 1) % perimeter + 1);
        }
        sprite.OverrideGeometry(vertices, triangles);
        return sprite;
    }

    private static Texture2D LoadTexture(string resource, int width, int height)
    {
        using var stream = typeof(ShopPanel).Assembly.GetManifestResourceStream(resource)!;
        using var unpack = new System.IO.Compression.GZipStream(stream, System.IO.Compression.CompressionMode.Decompress);
        using var bytes = new MemoryStream();
        unpack.CopyTo(bytes);
        var pixels = bytes.ToArray();
        if (pixels.Length != width * height * 4) throw new InvalidDataException(resource);
        var texture = new Texture2D(width, height, TextureFormat.BGRA32, false);
        var handle = System.Runtime.InteropServices.GCHandle.Alloc(pixels, System.Runtime.InteropServices.GCHandleType.Pinned);
        try { texture.LoadRawTextureData(handle.AddrOfPinnedObject(), pixels.Length); }
        finally { handle.Free(); }
        texture.Apply(false, true);
        return texture;
    }

    private static void PlacedChildren(ChildCountPresetLayouts __instance)
    {
        var panel = Shop.Panel;
        if (panel?.presets?.Pointer == __instance.Pointer)
            panel.PositionCard();
    }

    private void PositionCard()
    {
        if (!card || !card!.gameObject.activeInHierarchy || !presets) return;
        var buttons = terminal._homePage._buttons;
        int count = 1 + buttons.Count(b => b && b.gameObject.activeSelf);
        var set = presets!._layoutSets.FirstOrDefault(s => s?.LayoutEntries?.Length == count);
        if (set == null) return;
        var entry = set.LayoutEntries[count - 1];
        var rect = card.transform.Cast<RectTransform>();
        if (rect.anchorMin == entry.AnchorMin && rect.anchorMax == entry.AnchorMax &&
            rect.pivot == entry.Pivot && rect.sizeDelta == entry.SizeDelta &&
            rect.anchoredPosition == entry.AnchoredPosition) return;
        rect.anchorMin = entry.AnchorMin;
        rect.anchorMax = entry.AnchorMax;
        rect.pivot = entry.Pivot;
        rect.sizeDelta = entry.SizeDelta;
        rect.anchoredPosition = entry.AnchoredPosition;
    }

    private void ExtendLayout()
    {
        // 在最大预设之后再排一个槽，七个原生栏目同时可见时也能滚到第八张卡。
        if (!presets || presets!._layoutSets == null) return;
        var sets = presets._layoutSets;
        var largest = sets.LastOrDefault(s => s != null && s.LayoutEntries?.Length >= 2);
        if (largest == null || largest.LayoutEntries.Length > terminal._homePage._buttons.Length) return;
        var entries = largest.LayoutEntries.ToArray();
        var last = entries[^1];
        var next = new ChildCountPresetLayouts.LayoutEntry { AnchorMin = last.AnchorMin, AnchorMax = last.AnchorMax,
            Pivot = last.Pivot, SizeDelta = last.SizeDelta, AnchoredPosition = last.AnchoredPosition * 2 - entries[^2].AnchoredPosition };
        var more = new ChildCountPresetLayouts.LayoutSet { LayoutEntries = entries.Append(next).ToArray() };
        originalSets = sets;
        presets._layoutSets = sets.ToArray().Append(more).ToArray();
    }

    private LocalizedString Text(string key, string value)
    {
        var entry = table!.AddEntry("local.materialshop." + key, value);
        return new LocalizedString(table.TableCollectionName, entry.KeyId);
    }

    private void Restock(Shelf shelf)
    {
        // 为原版横排页建立真实的科技材料 ShopRuntimeItem，关联到本模组的日库存。
        var context = new ShopCategoryContext(category!, category!._config, terminal._eventDirector.Cast<IEventDirector>());
        var selected = visiting ? FocusManager.CurrentFocus?.GetComponentInParent<ShopItemButton>()?.Item : null;
        if (selected != null && offers.TryGetValue(selected.Pointer, out var selection)) restockedFocus = selection.Key;
        stock.Clear();
        offers.Clear();
        descriptions.Clear();
        details.Clear();
        day = shelf.Day;
        shelfId = shelf.Id;
        missingItems.RemoveWhere(key => !shelf.Offers.Any(o => o.Key == key));
        foreach (var offer in shelf.Offers)
        {
            var goodIndex = Array.FindIndex(Shop.Goods, g => g.Key == offer.Key);
            var item = shop.Item(offer.Key);
            if (goodIndex < 0 || !item)
            {
                if (missingItems.Add(offer.Key))
                    MelonLogger.Warning($"[MaterialShop] Waiting for material asset: {offer.Key}");
                continue;
            }
            missingItems.Remove(offer.Key);
            var reference = new ShopItemAssetReference { _assetInterface = new AssetInterface<IAcquirable>(Shop.Goods[goodIndex].Guid),
                _filterFlags = ShopItemFilterFlags.SCIENCE_RESOURCE,
                _identifiableReferenceId = item!.ReferenceId, _uniqueId = "local.materialshop." + offer.Key };
            var cost = PurchaseCost.CreateEmpty();
            cost.SetCurrencyCost(GameContext.Instance.LookupDirector.CurrencyList.GetDefaultCurrency(), offer.Price);
            var itemCost = new ShopItemCost { ShopItem = reference, PurchaseCost = cost, UnlockType = AcquireGadgetType.INDIVIDUAL_ITEM };
            var entry = new ShopCategoryItemEntry(ref itemCost, new Optional<int>(), goodIndex, 0);
            var runtime = new ShopRuntimeItem(context, entry.Cast<IShopItemEntry>(), null);
            offers.Add(runtime.Pointer, offer);
            stock.Add(runtime);
            descriptions.Add(offer.Key, Text(offer.Key, Detail(offer)));
        }
        category!._cachedItemList = stock;
        if (visiting) UpdateEmptyLabel();
        if (visiting) category.CategoryRepopulated?.Invoke(category);
    }

    private string Detail(Offer offer)
    {
        int count = Refinery(offer.Key);
        bool rare = Shop.Goods.Any(g => g.Key == offer.Key && g.Rare);
        string shelf = offer.Left == 0 ? (chinese ? "明天再来看看！" : "Check back tomorrow!") :
            chinese ? $"架上还剩　<b>{offer.Left}</b> / {offer.OpeningStock}" : $"On the shelf  <b>{offer.Left}</b> / {offer.OpeningStock}";
        if (rare && offer.Left > 0) shelf += chinese ? "　· 稀有" : "  · Rare";
        string stored = chinese ? $"精炼器里　<b>{count}</b> 件" : $"In your refinery  <b>{count}</b>";
        return $"<size=115%>{shelf}\n{stored}</size>";
    }

    private string Notice()
    {
        if (shop.SalesPaused)
            return chinese ? "货单待核对，购买暂时关闭。" : "Purchases are paused while the shop checks its records.";
        if (shop.IsGuest)
            return (shop.OrderNotice, shop.Today != null) switch
            {
                ("pending", _) => chinese ? "正在向房主确认订单……" : "Checking your order with the host…",
                ("delivered", _) => chinese ? "货到啦，去精炼器看看吧。" : "Delivered to your refinery.",
                ("declined", _) => chinese ? "这一单没买成，请查看余量和新币再试。" : "Order declined. Check stock and Newbucks, then try again.",
                (_, false) => chinese ? "等待房主的货单，请确认双方都已安装同版工坊补给。" : "Waiting for the host. Both players need the same version of Lab Supplies.",
                _ => chinese ? "全队共用一张货单，买下的材料直送精炼器。" : "One shelf for the whole ranch. Orders go straight to the refinery."
            };
        if (!shop.TradingAvailable && Shop.IsMultiplayer())
            return chinese ? "联机商店暂未就绪。" : "The co-op shop is unavailable.";
        return chinese ? "买下的材料，直送精炼器。" : "From our shelves straight to your refinery.";
    }

    private void RefreshNotice()
    {
        var notice = Notice();
        if (notice == shownNotice) return;
        shownNotice = notice;
        table!.GetEntry("local.materialshop.tagline").Value = notice;
        terminal._headerContent._descriptionLabel.RefreshString();
    }

    private int Refinery(string key) => SceneContext.TryGet(out var scene) && shop.Item(key) is { } item ?
        scene.GadgetDirector.GetItemCount(item) : 0;

    private void RefreshDetails()
    {
        foreach (var item in stock)
        {
            var offer = shop.Today?.Offers.FirstOrDefault(o => o.Key == offers[item.Pointer].Key);
            if (offer == null) continue;
            offers[item.Pointer] = offer;
            string summary = Detail(offer);
            if (details.GetValueOrDefault(offer.Key) == summary) continue;
            details[offer.Key] = summary;
            table!.GetEntry("local.materialshop." + offer.Key).Value = summary;
            item.ItemChanged?.Invoke(item);
            if (terminal._horizontalLayoutPage._description._item?.Pointer == item.Pointer)
                terminal._horizontalLayoutPage._description._descriptionLabel.RefreshString();
        }
        var page = terminal._horizontalLayoutPage;
        if (!page.isActiveAndEnabled) return;
        page.GetComponentsInChildren(false, visibleButtons);
        foreach (var button in visibleButtons)
        {
            if (button.Item is not { } item || !offers.TryGetValue(item.Pointer, out var offer)) continue;
            if (offer.Left == 0)
            {
                var icon = button._icon;
                if (!button._soldOutDisplay.activeSelf || button._priceContainer.activeSelf ||
                    icon && icon.material != button._disabledIconMaterial)
                    button.UpdateForItemSoldOut();
                if (!icon || icon.isActiveAndEnabled && icon.sprite &&
                    icon.color.a > 0 && icon.canvasRenderer.GetAlpha() > 0) continue;

                var thumbnail = item.SmallIcon;
                if (!thumbnail) thumbnail = shop.Item(offer.Key)?.Icon;
                if (!thumbnail) continue;
                icon.sprite = thumbnail;
                icon.gameObject.SetActive(true);
                icon.enabled = true;
                if (icon.color.a <= 0)
                {
                    var color = icon.color;
                    color.a = 1;
                    icon.color = color;
                }
                if (icon.canvasRenderer.GetAlpha() <= 0) icon.canvasRenderer.SetAlpha(1);
            }
            else if (offer.Left > 0 && button._soldOutDisplay.activeSelf)
                button.RepopulateDisplay();
        }
    }

    private void Open()
    {
        if (visiting || !terminal._homePage.isActiveAndEnabled) return;
        savedScroll = carousel?.GetScrollPositionNormalized() ?? 0;
        if (!float.IsFinite(savedScroll)) savedScroll = 0;
        visiting = true;
        returning = false;
        shop.LogDiamond("打开材料页前");
        try
        {
            terminal.GoToCategoryPage(category!, introSeen);
            foreach (var effect in terminal.GetComponentsInChildren<Il2CppMonomiPark.SlimeRancher.UI.Framework.Animation.MaterialSwapEffect>(false))
                IconGlitch.Track(effect, this);
            introSeen = true;
        }
        catch (Exception ex)
        {
            MelonLogger.Error($"[MaterialShop] 无法进入材料栏目 {ex}");
            terminal.GoToHomePage();
            return;
        }
        UpdateEmptyLabel();
        shop.LogDiamond("浏览后");
    }

    internal bool OwnsIconEffect(UnityEngine.UI.Image image)
    {
        if (image.type != UnityEngine.UI.Image.Type.Simple || image.activeSprite == banner) return false;
        if (card && image.transform.IsChildOf(card!.transform)) return true;
        if (!visiting) return false;
        if (image.transform.IsChildOf(terminal.transform) && !image.transform.IsChildOf(terminal._homePage.transform)) return true;
        var item = image.GetComponentInParent<ShopPurchasePopup>()?._itemToBuy;
        return item != null && offers.ContainsKey(item.Pointer);
    }

    private void UpdateEmptyLabel()
    {
        if (stock.Count == 0 && hiddenForEmptyShelf.Count == 0)
        {
            var page = terminal._horizontalLayoutPage;
            foreach (string name in new[] { "ItemIcon", "ItemDescContainer", "ListContainer" })
            {
                var section = page.transform.Find(name);
                if (!section || !section.gameObject.activeSelf) continue;
                hiddenForEmptyShelf.Add(section.gameObject);
                section.gameObject.SetActive(false);
            }
        }
        else if (stock.Count > 0) RestoreSections();
        if (stock.Count == 0 && !emptyLabel)
        {
            var obj = new GameObject("MaterialShop.Empty", Il2CppInterop.Runtime.Il2CppType.Of<RectTransform>());
            obj.transform.SetParent(terminal._horizontalLayoutPage.transform, false);
            emptyLabel = obj.AddComponent<TextMeshProUGUI>();
            emptyLabel.font = terminal._headerContent.GetComponentInChildren<TextMeshProUGUI>(true).font;
            emptyLabel.alignment = TextAlignmentOptions.Center;
            emptyLabel.raycastTarget = false;
            emptyLabel.fontSize = 42;
            emptyLabel.color = new Color32(22, 60, 68, 255);
            var rect = emptyLabel.rectTransform;
            rect.anchorMin = new Vector2(.08f, .35f);
            rect.anchorMax = new Vector2(.92f, .65f);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }
        if (emptyLabel)
        {
            string hint = "";
            if (shop.IsGuest)
                hint = shop.Today == null ? Notice() : chinese ? "明天再来看看。" : "Check back tomorrow.";
            else if (shop.HasStockConfigured && SceneContext.TryGet(out var scene))
                hint = Shop.UnlockedSources(scene) != SupplySource.None ? (chinese ? "明天再来看看。" : "Check back tomorrow.") :
                    (chinese ? "去彩虹原野点亮一处地图节点，第二天再来。" : "Find a map node in Rainbow Fields, then come back the next day.");
            string title = chinese ? "货架还空着" : "Empty shelves";
            emptyLabel!.text = hint.Length == 0 ? title : $"<b>{title}</b>\n<size=72%>{hint}</size>";
            emptyLabel.gameObject.SetActive(stock.Count == 0);
        }
    }

    private void RestoreSections()
    {
        foreach (var section in hiddenForEmptyShelf)
            if (section) section.SetActive(true);
        hiddenForEmptyShelf.Clear();
    }

    private static void ReturningHome(ShopUIBase __instance)
    {
        var p = Shop.Panel;
        if (p == null || p.terminal.Pointer != __instance.Pointer || !p.visiting) return;
        p.visiting = false;
        p.IconGlitch.Sync(p);
        p.restockedFocus = null;
        if (p.emptyLabel) p.emptyLabel!.gameObject.SetActive(false);
        p.RestoreSections();
        p.returning = true;
        p.restoreAfter = Time.unscaledTime + .35f;
    }

    private static bool Items(ShopCategoryRuntime __instance, ref ItemSequence __result)
    {
        var p = Shop.Panel;
        if (p?.category?.Pointer != __instance.Pointer) return true;
        __result = p.stock.Cast<ItemSequence>();
        return false;
    }

    private static bool LinkedItem(ShopItemLinkedIdentifiableDisplay __instance, ref bool __result)
    {
        var p = Shop.Panel;
        if (p == null || !p.visiting || __instance.Pointer != p.terminal._horizontalLayoutPage._description._linkedIdentifiableDisplay?.Pointer) return true;
        __result = false;
        return false;
    }

    private static bool HasForeground(ShopItemButton __instance) =>
        Shop.Panel?.visiting != true || __instance.Item != null;

    private static bool Match(ShopRuntimeItem item, out ShopPanel p, out Offer offer)
    {
        p = Shop.Panel!;
        offer = null!;
        return p != null && p.offers.TryGetValue(item.Pointer, out offer!);
    }

    private static bool Pedia(ShopRuntimeItem __instance, ref bool __result)
    {
        var own = Shop.Panel?.category;
        if (own == null || __instance.OwningCategory?.Pointer != own.Pointer) return true;
        __result = false;
        return false;
    }

    private static bool Description(ShopRuntimeItem __instance, ref LocalizedString __result)
    {
        if (!Match(__instance, out var p, out var offer)) return true;
        __result = p.descriptions[offer.Key];
        return false;
    }

    private static bool Owned(ShopRuntimeItem __instance, ref int __result)
    {
        if (!Match(__instance, out var p, out var offer)) return true;
        __result = p.Refinery(offer.Key);
        return false;
    }

    private static bool Available(ShopRuntimeItem __instance, ref int __result)
    {
        if (!Match(__instance, out var p, out var offer)) return true;
        __result = p.shop.TradingAvailable && SceneContext.TryGet(out var scene) ?
            System.Math.Clamp(scene.GadgetDirector.GetRefinerySpaceAvailable(p.shop.Item(offer.Key)), 0, offer.Left) : 0;
        return false;
    }

    private static bool CanAcquire(ShopRuntimeItem __instance, int count, ref bool __result)
    {
        int available = 0;
        if (Available(__instance, ref available)) return true;
        __result = count > 0 && count <= available;
        return false;
    }

    private static bool SoldOut(ShopRuntimeItem __instance, ref bool __result)
    {
        if (!Match(__instance, out _, out var offer)) return true;
        __result = offer.Left == 0;
        return false;
    }

    private static bool Buy(ShopRuntimeItem __instance, int count, ref bool __result)
    {
        if (!Match(__instance, out var p, out var offer))
        {
            if (p?.category == null || __instance.OwningCategory?.Pointer != p.category.Pointer) return true;
            __result = false;
            return false;
        }
        __result = p.visiting && !p.terminal._categoryBlurbDisplay._isShowing &&
            p.shop.Buy(offer.Key, p.day, count) == "已送入精炼器";
        p.RefreshDetails();
        return false;
    }

    public void Dispose()
    {
        IconGlitch.Dispose();
        if (card) Object.Destroy(card!.gameObject);
        RestoreSections();
        if (emptyLabel) Object.Destroy(emptyLabel!.gameObject);
        if (presets && originalSets != null) presets!._layoutSets = originalSets;
        if (mapping != null && terminal && terminal._styleMapping) terminal._styleMapping._styles.Remove(mapping);
        if (style) Object.Destroy(style);
        if (definition) Object.Destroy(definition);
        if (banner) Object.Destroy(banner);
        if (cover) Object.Destroy(cover);
        if (icon) Object.Destroy(icon);
        if (iconTexture) Object.Destroy(iconTexture);
        stock.Clear();
        offers.Clear();
    }
}
