using System.Collections;
using System.Collections.Concurrent;
using HarmonyLib;
using SR2MP.Api;
using SR2MP.Packets.Utils;

namespace MaterialShop.Transport;

internal static class RegisteredRoute
{
    private static uint shopId;
    private static object handlerTable = null!;
    private static ConcurrentDictionary<byte, uint> networkIds = null!;

    internal static void Install(HarmonyLib.Harmony harmony, uint registration)
    {
        // Keep the registered holder and the live, negotiated network-ID map from SR2MP 0.3.9.
        var registry = typeof(ApiHandlers);
        shopId = registration;
        handlerTable = ((IDictionary)AccessTools.Field(registry, "Holders").GetValue(null)!)[shopId]!;
        networkIds = (ConcurrentDictionary<byte, uint>)AccessTools.Field(registry, "CurrentNetIdMapping").GetValue(null)!;
        var resolve = AccessTools.Method(registry.Assembly.GetType("SR2MP.Handlers.Api.ApiHandler"), "TryResolve");
        var headerType = resolve.GetParameters()[2].ParameterType.GetElementType()!;
        var prefix = AccessTools.Method(typeof(RegisteredRoute), nameof(ResolveShop))
            .MakeGenericMethod(headerType, handlerTable.GetType());
        harmony.Patch(resolve, prefix: new HarmonyMethod(prefix));
    }

    private static bool ResolveShop<THeader, THolder>(PacketReader reader, out THeader apiPacket,
        out byte packetSubType, out THolder holder, ref bool __result)
        where THeader : struct, INetObject
        where THolder : class
    {
        apiPacket = default;
        packetSubType = 0;
        holder = null!;
        if (reader.BytesRemaining < 3) return true;
        // Inspect the network ID without changing the reader position for other registered mods.
        reader.ReadByte();
        var id = reader.ReadByte();
        reader.MoveBack(2);
        if (!networkIds.TryGetValue(id, out var registered) || registered != shopId) return true;

        // Resolve this shop in the forward map; the original custom handler consumes its own subtype.
        reader.ReadByte();
        apiPacket = reader.ReadNetObject<THeader>();
        packetSubType = reader.ReadByte();
        reader.MoveBack(1);
        holder = (THolder)handlerTable;
        __result = true;
        return false;
    }
}
