using System.Net;
using System.Reflection;
using System.Collections.Concurrent;
using Il2Cpp;
using Il2CppMonomiPark.SlimeRancher.UI;
using MelonLoader;
using SR2MP.Api;
using SR2MP.Client;
using SR2MP.Packets.Utils;
using SR2MP.Server.Managers;
using UnityEngine;
using GameNetwork = SR2MP.Main;

[assembly: MelonInfo(typeof(MaterialShop.Transport.Bridge), "Lab Supplies Multiplayer", "0.3.4", "Local Ranch")]
[assembly: MelonGame("MonomiPark", "SlimeRancher2")]

namespace MaterialShop.Transport;

public sealed class Bridge : MelonMod, ICoopShop
{
    private static readonly FieldInfo? Clients = typeof(SR2MP.Server.SR2MPServer).GetField("ClientManager",
        BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
    private static readonly MethodInfo? SceneId = typeof(GameNetwork).Assembly
        .GetType("SR2MP.Shared.Managers.NetworkSceneManager")?.GetMethod("GetPersistentID");
    private static readonly PropertyInfo? Joined = typeof(SR2MPClient).GetProperty("IsJoined",
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    internal static readonly ConcurrentQueue<Action> Incoming = new();
    private Vector3? shopPosition;
    private bool foundTerminal;
    private int shopRegion;
    private float nextLookup;
    bool ICoopShop.Hosting => GameNetwork.Server?.IsRunning == true;
    bool ICoopShop.Joining => GameNetwork.Client is { } client && (client.IsConnecting || client.IsConnected);
    bool ICoopShop.Connected => GameNetwork.Client is { IsConnected: true } client && Joined?.GetValue(client) is true;

    public override void OnInitializeMelon()
    {
        // Register this bridge's packet types against SR2MP's assembly hash on both peers.
        var registration = ApiHandlers.RegisterMod(this, ModSide.Shared);
        if (typeof(ApiHandlers).Assembly.GetName().Version is { Major: 0, Minor: 3, Build: 9 })
            RegisteredRoute.Install(HarmonyInstance, registration);
        Shop.Network = this;
    }

    public override void OnUpdate()
    {
        for (int i = 0; i < 128 && Incoming.TryDequeue(out var apply); i++) apply();
        if (foundTerminal || Time.unscaledTime < nextLookup || !SceneContext.TryGet(out var scene) ||
            scene.GameModel == null || SystemContext.Instance?.SceneLoader == null) return;
        nextLookup = Time.unscaledTime + 3;
        // Cache the original ProntoMart kiosk while its Conservatory scene is loaded.
        var loader = SystemContext.Instance.SceneLoader;
        if (!loader.DefaultGameplaySceneGroup ||
            SceneId?.Invoke(null, new object[] { loader.DefaultGameplaySceneGroup }) is not int region || region < 0) return;
        var kiosk = Resources.FindObjectsOfTypeAll<UIDisplayInteractable>()
            .FirstOrDefault(k => k.gameObject.scene.IsValid() && k._display?.Name == "Shop");
        shopRegion = region;
        if (kiosk)
        {
            shopPosition = kiosk!.transform.position;
            foundTerminal = true;
        }
        else if (Application.version == "1.3.0 [20260704030000-113492]")
        {
            // A host loading directly on another island has no Conservatory objects in memory.
            shopPosition = new Vector3(481.63f, 18.59f, 309.40f);
        }
    }

    bool ICoopShop.AtShop(string player)
    {
        var remote = SR2MPClient.GetRemotePlayer(player);
        return remote != null && remote.SceneGroup == shopRegion && shopPosition.HasValue &&
            (remote.Position - shopPosition.Value).sqrMagnitude <= 36f;
    }

    // Request and response use SR2MP's reliable ordered API channel. Only the host records a sale.
    void ICoopShop.Request(Order order) => PacketSender.SendData(new RequestPacket { Order = order });
    void ICoopShop.Reply(IPEndPoint peer, StockUpdate update)
    {
        if (Clients?.GetValue(GameNetwork.Server) is ClientManager clients && clients.TryGetClient(peer, out _))
            PacketSender.SendDataToClient(new StockPacket { Update = update }, peer);
    }

    internal static void Receive(IPEndPoint peer, Order order)
    {
        if (GameNetwork.Server?.IsRunning == true && Clients?.GetValue(GameNetwork.Server) is ClientManager clients &&
            clients.TryGetClient(peer, out var info) && !string.IsNullOrEmpty(info?.PlayerId))
            Shop.Instance?.ReceiveOrder(peer, info.PlayerId, order);
    }
}

public sealed class RequestPacket : ICustomPacket
{
    internal Order Order = null!;
    public byte PacketHeader => 1;
    public PacketReliability Reliability => PacketReliability.ReliableOrdered;
    public NetworkChannel Channel => NetworkChannel.API;

    public void Serialise(PacketWriter writer)
    {
        // Encode the supported protocol version and the client's order, never a client-supplied price.
        writer.WriteByte(2);
        writer.WriteGuid(Order.Visit);
        writer.WriteGuid(Order.ShelfId);
        writer.WriteInt(Order.Day);
        writer.WriteLong(Order.Revision);
        writer.WriteGuid(Order.Id);
        writer.WriteByte(Order.Material);
        writer.WriteInt(Order.Count);
    }

    public void Deserialise(PacketReader reader)
    {
        if (reader.ReadByte() != 2) return;
        Order = new(reader.ReadGuid(), reader.ReadGuid(), reader.ReadInt(), reader.ReadLong(),
            reader.ReadGuid(), reader.ReadByte(), reader.ReadInt());
    }
}

[PacketHandler(1, HandlerType.Server)]
public sealed class RequestHandler : BaseCustomPacketHandler<RequestPacket>
{
    protected override bool Handle(RequestPacket packet, IPEndPoint? peer)
    {
        if (packet.Order != null && peer != null)
            Bridge.Incoming.Enqueue(() => Bridge.Receive(peer, packet.Order));
        return false;
    }
}

public sealed class StockPacket : ICustomPacket
{
    internal StockUpdate Update = null!;
    public byte PacketHeader => 2;
    public PacketReliability Reliability => PacketReliability.ReliableOrdered;
    public NetworkChannel Channel => NetworkChannel.API;

    public void Serialise(PacketWriter writer)
    {
        // Send the host's current offers and acknowledgement, omitting its private receipt ledger.
        var shelf = Update.Shelf;
        writer.WriteByte(2);
        writer.WriteGuid(Update.Visit);
        writer.WriteGuid(shelf.Id);
        writer.WriteInt(shelf.Day);
        writer.WriteLong(shelf.Revision);
        writer.WriteGuid(Update.OrderId);
        writer.WriteBool(Update.Accepted);
        writer.WriteBool(Update.Paused);
        writer.WriteByte((byte)shelf.Offers.Length);
        foreach (var offer in shelf.Offers)
        {
            writer.WriteByte((byte)Array.FindIndex(Shop.Goods, m => m.Key == offer.Key));
            writer.WriteInt(offer.Price);
            writer.WriteInt(offer.OpeningStock);
            writer.WriteInt(offer.Left);
        }
    }

    public void Deserialise(PacketReader reader)
    {
        if (reader.ReadByte() != 2) return;
        var visit = reader.ReadGuid();
        var id = reader.ReadGuid();
        var day = reader.ReadInt();
        var revision = reader.ReadLong();
        var order = reader.ReadGuid();
        var accepted = reader.ReadBool();
        var paused = reader.ReadBool();
        int count = reader.ReadByte();
        if (count > Shop.Goods.Length || revision < 0 || day < 0) return;
        // Validate each offer before making the complete snapshot (Update) visible to the client.
        var offers = new Offer[count];
        var seen = new HashSet<byte>();
        for (int i = 0; i < count; i++)
        {
            var index = reader.ReadByte();
            var price = reader.ReadInt();
            var stock = reader.ReadInt();
            var left = reader.ReadInt();
            if (index >= Shop.Goods.Length || !seen.Add(index) || price < 1 || stock < 1 || left < 0 || left > stock) return;
            offers[i] = new(Shop.Goods[index].Key, price, stock, left);
        }
        Update = new(visit, new Shelf(day, offers) { Id = id, Revision = revision }, order, accepted, paused);
    }
}

[PacketHandler(2, HandlerType.Client)]
public sealed class StockHandler : BaseCustomPacketHandler<StockPacket>
{
    protected override bool Handle(StockPacket packet, IPEndPoint? peer)
    {
        if (packet.Update != null)
            Bridge.Incoming.Enqueue(() => Shop.Instance?.ReceiveStock(packet.Update));
        return false;
    }
}
