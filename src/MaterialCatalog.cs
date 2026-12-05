namespace MaterialShop;

[Flags]
internal enum SupplySource
{
    None = 0, Fields = 1, Gorge = 2, Strand = 4, Bluffs = 8, Labyrinth = 16,
    Volcano = 32, LavaDepths = 64, Waterworks = 128, Dreamland = 256,
    Core = 512, Terrarium = 1024, Lightning = 2048, Tornado = 4096
}

internal sealed record Material(string Key, string Guid, int Price, bool Rare, SupplySource Sources)
{
    internal string Asset => Key + "Craft";
}

internal static class MaterialCatalog
{
    // Map the game's fogRevealed event detail (node) to every supply area it opens.
    internal static SupplySource FromNode(string node) => node switch
    {
        "fields1" or "fields2" => SupplySource.Fields,
        "gorge1" or "gorge2" => SupplySource.Gorge,
        "gorge3" => SupplySource.Gorge | SupplySource.Volcano,
        "strand1" or "strand2" or "strand3" => SupplySource.Strand,
        "bluffs1" or "bluffs2" => SupplySource.Bluffs,
        "gorgeToLabyrinth" or "strandToLabyrinth" or "labhub" => SupplySource.Labyrinth,
        "lavadepths" => SupplySource.Labyrinth | SupplySource.LavaDepths,
        "waterworks" => SupplySource.Labyrinth | SupplySource.Waterworks,
        "dreamaze" or "dreamwindfarm" => SupplySource.Labyrinth | SupplySource.Dreamland,
        "labyrinth_core" => SupplySource.Labyrinth | SupplySource.Core,
        "terrariumgazeboruins" or "terrariumjungleroom" => SupplySource.Labyrinth | SupplySource.Terrarium,
        _ => SupplySource.None
    };

    // Weather supply reads discovered Slimepedia entries (entryName) independently of map nodes.
    internal static SupplySource FromWeather(string entryName) => entryName switch
    {
        "Lightning" => SupplySource.Lightning,
        "Tornado" => SupplySource.Tornado,
        _ => SupplySource.None
    };

    // Bind each stable configuration key to its native addressable GUID, base price and sources.
    internal static readonly Material[] All =
    {
        new("Jellystone", "925430b94dc8c14499a5981fc88b7ca3", 40, false, SupplySource.Fields),
        new("DeepBrine", "d4e1ea10b937c7f4581abeef4f226c25", 40, false, SupplySource.Fields),
        new("RadiantOre", "055612013bec8ff4f9dda5d2c2d50bfb", 60, false, SupplySource.Gorge | SupplySource.Strand),
        new("BuzzWax", "f2a78d69c85af2f49ac64c2d63207475", 60, false, SupplySource.Gorge | SupplySource.Strand),
        new("SilkySand", "27a7e78c01e57704eb57f28ea75bd8bb", 80, false, SupplySource.Gorge | SupplySource.Strand),
        new("PrimordyOil", "65698d24b7397d449b5529a29136febf", 80, false, SupplySource.Gorge),
        new("WildHoney", "e4b7df19b6c88894a82abfc1177ea46f", 100, false, SupplySource.Strand),
        new("LavaDust", "2ba3113d93999f4498c5b214331d6a76", 100, false, SupplySource.Volcano),
        new("PerfectSnowflake", "f97141e38f0e6ea4f8de93ad20d75368", 80, false, SupplySource.Bluffs),
        new("SlimeFossil", "f8d1c799f92b82a4a8813d63c5e9233f", 100, false, SupplySource.Bluffs),
        new("TinPetal", "bed49d89d55bb4941be2fe068d3d5e2b", 120, false, SupplySource.Labyrinth),
        new("MagmaComb", "0d1a36b83c3ff2049ae137a691693b9c", 100, false, SupplySource.LavaDepths),
        new("AquaGlass", "819300f0d66394340ad15b20b7bbc314", 100, false, SupplySource.Waterworks),
        new("DreamBubble", "edbf7d8ae7f73334eb87afc0e87d2830", 120, false, SupplySource.Dreamland),
        new("BlackIndigonium", "dba070ea045ce6441bbe93e083cc94e3", 100, false, SupplySource.Core),
        new("StrangeDiamond", "2acaafa2694282540b2665704517f610", 450, true, SupplySource.Fields | SupplySource.Gorge | SupplySource.Strand | SupplySource.Bluffs | SupplySource.Labyrinth),
        new("SunSap", "88e61ff578749c045ba5eb92f8781e9f", 500, true, SupplySource.Bluffs | SupplySource.Terrarium),
        new("RoyalJelly", "f51b26723c1537d47a7b5c3d994d0cc1", 500, true, SupplySource.Core),
        new("StormGlass", "e65ea2a3c9e5c134f83198ecdbbd3cef", 240, true, SupplySource.Lightning),
        new("LightningMote", "8de7c5a2824dd854ea29257895b4aed1", 280, true, SupplySource.Lightning),
        new("DriftCrystal", "498d42c8b1bc5a84a8baef0e1ebc8ea4", 240, true, SupplySource.Tornado)
    };
}
