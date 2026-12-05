using System.Net;
using System.Runtime.CompilerServices;
using Il2Cpp;
using MelonLoader;
using MelonLoader.Utils;
using UnityEngine;

[assembly: InternalsVisibleTo("MaterialShop.SR2MP")]
[assembly: InternalsVisibleTo("MaterialShop.QA")]

namespace MaterialShop;

public sealed record OrderReceipt(string Key, int Count, bool Accepted, Guid? ShelfId = null, int? Day = null);
internal sealed record Order(Guid Visit, Guid ShelfId, int Day, long Revision, Guid Id, byte Material, int Count);
internal sealed record StockUpdate(Guid Visit, Shelf Shelf, Guid OrderId, bool Accepted, bool Paused = false);

internal interface ICoopShop
{
    bool Hosting { get; }
    bool Joining { get; }
    bool Connected { get; }
    void Request(Order order);
    void Reply(IPEndPoint peer, StockUpdate update);
    bool AtShop(string player);
}

public sealed partial class Shop
{
    internal static ICoopShop? Network { get; set; }
    internal static Shop Instance => current;
    private readonly Dictionary<IPEndPoint, (string Player, Guid Visit, float Seen)> visitors = new();
    private Guid visit;
    private Shelf? remoteShelf;
    private static readonly Shelf UnavailableShelf = new(0, Array.Empty<Offer>());
    private bool hostPaused;
    private Order? pending;
    private float nextRequest;
    private bool loadedBridge, wasGuest, wasHosting;
    private Guid publishedShelf;
    internal string? OrderNotice { get; private set; }
    internal bool IsGuest => Network is { Hosting: false } n && (n.Connected || n.Joining);
    internal bool SalesPaused => IsGuest ? hostPaused : invalidSave || shelf?.Recovery != null;
    internal bool TradingAvailable => !SalesPaused && (Network is { Hosting: true } ||
        (IsGuest ? remoteShelf != null && pending == null && Network!.Connected : !IsMultiplayer()));

    private void LoadNetworkSupport()
    {
        if (loadedBridge) return;
        loadedBridge = true;
        if (!AppDomain.CurrentDomain.GetAssemblies().Any(a => a.GetName().Name == "SR2MP" ||
            a.GetType("SR2MP.Main", false) != null)) return;
        var path = Path.Combine(MelonEnvironment.UserDataDirectory, "local.ranch.materialshop", "MaterialShop.SR2MP.dll");
        try
        {
            if (!File.Exists(path)) throw new FileNotFoundException("Multiplayer component missing.");
            var assembly = MelonAssembly.LoadMelonAssembly(path, true);
            foreach (var melon in assembly.LoadedMelons)
                if (!melon.Registered) melon.Register();
        }
        catch (Exception ex) { MelonLogger.Warning($"[MaterialShop] Multiplayer component unavailable: {ex.Message}"); }
    }

    private void ResetNetwork()
    {
        // Start a new conversation (visit) whenever the save or network role changes.
        visit = Guid.NewGuid();
        visitors.Clear();
        remoteShelf = null;
        hostPaused = false;
        pending = null;
        nextRequest = 0;
        OrderNotice = null;
        publishedShelf = Guid.Empty;
    }

    private void UpdateNetwork()
    {
        if (Network == null) return;
        bool guest = IsGuest, host = Network.Hosting;
        if (wasGuest != guest || wasHosting != host)
        {
            ResetNetwork();
            wasGuest = guest;
            wasHosting = host;
        }
        // Ask the host for its shelf and retry an unanswered order with the same order ID.
        if (guest && Network.Connected && Time.unscaledTime >= nextRequest)
        {
            Network.Request(new Order(visit, Guid.Empty, 0, 0, Guid.Empty, 0, 0));
            if (pending != null) Network.Request(pending);
            nextRequest = Time.unscaledTime + (remoteShelf == null || pending != null ? 2 : 8);
        }
        if (host && shelf != null && shelf.Id != publishedShelf) BroadcastShelf();
    }

    private string SendOrder(string key, int displayDay, int count)
    {
        var entry = remoteShelf?.Offers.FirstOrDefault(o => o.Key == key);
        if (entry == null || remoteShelf!.Day != displayDay || count < 1 || count > entry.Left || pending != null)
            return "当前无法购买";
        pending = new Order(visit, remoteShelf.Id, displayDay, remoteShelf.Revision, Guid.NewGuid(),
            (byte)Array.FindIndex(Goods, g => g.Key == key), count);
        nextRequest = Time.unscaledTime + 2;
        OrderNotice = "pending";
        Network!.Request(pending);
        return Submitted;
    }

    internal void ReceiveOrder(IPEndPoint peer, string player, Order order)
    {
        if (Network?.Hosting != true || order.Visit == Guid.Empty ||
            !SceneContext.TryGet(out var scene) || scene.GameModel?.Pointer != owner) return;
        EnsureDay(scene);
        if (SalesPaused)
        {
            Network.Reply(peer, new(order.Visit, UnavailableShelf, order.Id, false, true));
            return;
        }
        if (shelf == null) return;
        // Bind the visit token to the transport's authenticated peer identity; a hello only reads stock.
        if (order.Id == Guid.Empty)
        {
            visitors[peer] = (player, order.Visit, Time.unscaledTime);
            Network.Reply(peer, new StockUpdate(order.Visit, shelf, Guid.Empty, false));
            return;
        }
        if (!visitors.TryGetValue(peer, out var client) || (client.Player, client.Visit) != (player, order.Visit)) return;
        visitors[peer] = (player, order.Visit, Time.unscaledTime);
        if (order.Material >= Goods.Length || order.Count <= 0)
        {
            Network.Reply(peer, new StockUpdate(order.Visit, shelf, order.Id, false));
            return;
        }
        var key = Goods[order.Material].Key;
        var receiptKey = player + "/" + order.Id.ToString("N");
        if (shelf.Receipts.TryGetValue(receiptKey, out var prior))
        {
            Network.Reply(peer, new StockUpdate(order.Visit, shelf, order.Id,
                prior.Accepted && prior.Key == key && prior.Count == order.Count &&
                (prior.ShelfId ?? shelf.Id) == order.ShelfId && (prior.Day ?? shelf.Day) == order.Day));
            return;
        }
        if (order.ShelfId != shelf.Id || order.Day != shelf.Day)
        {
            Network.Reply(peer, new(order.Visit, shelf, order.Id, false));
            return;
        }
        bool accepted = order.Revision == shelf.Revision && Network.AtShop(player) &&
            Settle(scene, key, order.Day, order.Count) == Delivered;
        shelf.Receipts[receiptKey] = new(key, order.Count, accepted, shelf.Id, shelf.Day);
        Network.Reply(peer, new StockUpdate(order.Visit, shelf, order.Id, accepted));
        if (accepted) BroadcastShelf();
    }

    private static bool ValidReceipt(string id, OrderReceipt? receipt, int day)
    {
        int slash = id.LastIndexOf('/');
        return slash > 0 && Guid.TryParseExact(id[(slash + 1)..], "N", out var orderId) && orderId != Guid.Empty &&
            receipt != null && Goods.Any(g => g.Key == receipt.Key) && (!receipt.Accepted || receipt.Count > 0) &&
            receipt.ShelfId.HasValue == receipt.Day.HasValue &&
            (receipt.Day == null || receipt.ShelfId != Guid.Empty && receipt.Day >= 0 && receipt.Day <= day);
    }

    private void BroadcastShelf()
    {
        if (Network?.Hosting != true || shelf == null) return;
        publishedShelf = shelf.Id;
        foreach (var (peer, client) in visitors.ToArray())
        {
            if (Time.unscaledTime - client.Seen > 40) visitors.Remove(peer);
            else Network.Reply(peer, new StockUpdate(client.Visit, SalesPaused ? UnavailableShelf : shelf,
                Guid.Empty, false, SalesPaused));
        }
    }

    internal void ReceiveStock(StockUpdate update)
    {
        if (!IsGuest || !Network!.Connected || update.Visit != visit || update.Shelf.Id == Guid.Empty) return;
        // Apply only authoritative stock, leaving wallet and refinery replication to the original SR2MP handlers.
        hostPaused = update.Paused;
        if (!hostPaused && (remoteShelf == null || remoteShelf.Id != update.Shelf.Id || remoteShelf.Revision <= update.Shelf.Revision))
        {
            remoteShelf = update.Shelf;
            shelf = remoteShelf;
        }
        if (pending != null && update.OrderId == pending.Id)
        {
            OrderNotice = hostPaused ? null : update.Accepted ? "delivered" : "declined";
            pending = null;
        }
    }
}
