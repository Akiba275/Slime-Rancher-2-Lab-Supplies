using HarmonyLib;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Animation;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace MaterialShop;

internal sealed class ShopIconGlitch : IDisposable
{
    private sealed class Binding
    {
        internal readonly MaterialSwapEffect Effect;
        internal readonly Image Image;
        internal readonly bool UseMesh;
        internal Sprite? Override, Source, Copy;

        internal Binding(MaterialSwapEffect effect, Image image)
        {
            Effect = effect;
            Image = image;
            UseMesh = image.useSpriteMesh;
            Override = image.m_OverrideSprite;
        }
    }

    private readonly Dictionary<IntPtr, Binding> active = new();
    private readonly Dictionary<int, Sprite?> copies = new();
    private readonly List<IntPtr> ended = new();

    internal static void Install(HarmonyLib.Harmony harmony)
    {
        // Follow the native glitch registration once it has applied its effect.
        harmony.Patch(AccessTools.Method(typeof(Il2CppMonomiPark.SlimeRancher.UI.Shop.Glitches.UIGlitchEffectRegistration), "ApplyEffect"),
            postfix: new HarmonyMethod(typeof(ShopIconGlitch), nameof(Applied)));
    }

    private static void Applied(Il2CppMonomiPark.SlimeRancher.UI.Shop.Glitches.UIGlitchEffectRegistration __instance)
    {
        var panel = Shop.Panel;
        if (panel != null) panel.IconGlitch.Track(__instance.GetComponent<MaterialSwapEffect>(), panel);
    }

    internal void Track(MaterialSwapEffect? effect, ShopPanel panel)
    {
        // Protect each image for the duration of its native effect, including an effect already playing on entry.
        if (!effect || !effect!._isApplied || effect._targetGraphic?.TryCast<Image>() is not { } img ||
            !panel.OwnsIconEffect(img) || active.ContainsKey(img.Pointer)) return;
        var binding = new Binding(effect, img);
        active.Add(img.Pointer, binding);
        Show(binding);
    }

    internal void Sync(ShopPanel? scope = null)
    {
        // Follow sprite changes on the handful of active images only, and restore their own bindings when finished.
        foreach (var (key, binding) in active)
        {
            var img = binding.Image;
            if (img && img.m_OverrideSprite != binding.Copy) binding.Override = img.m_OverrideSprite;
            if (!img || !binding.Effect || !binding.Effect.isActiveAndEnabled || !binding.Effect._isApplied ||
                scope != null && !scope.OwnsIconEffect(img))
            {
                Restore(binding);
                ended.Add(key);
            }
            else if (img.m_OverrideSprite != binding.Copy || (binding.Override ? binding.Override : img.sprite) != binding.Source)
                Show(binding);
        }
        foreach (var key in ended) active.Remove(key);
        ended.Clear();
    }

    private void Show(Binding binding)
    {
        // Cache an isolated texture and silhouette for each source sprite (source).
        var img = binding.Image;
        var source = binding.Override ? binding.Override : img.sprite;
        Sprite? copy = null;
        if (source && (!copies.TryGetValue(source!.GetInstanceID(), out copy) || copy is not null && !copy))
        {
            try { copy = Isolate(source); }
            catch (Exception ex) { MelonLoader.MelonLogger.Warning($"[MaterialShop] Icon effect on {source.name}: {ex.Message}"); }
            copies[source.GetInstanceID()] = copy;
        }
        binding.Source = source;
        binding.Copy = copy;
        img.overrideSprite = copy ? copy : binding.Override;
        img.useSpriteMesh = copy || binding.UseMesh;
    }

    private static void Restore(Binding old)
    {
        // Restore the original image (old.Image), respecting newer native bindings.
        if (!old.Image) return;
        if (old.Image.m_OverrideSprite == old.Copy) old.Image.overrideSprite = old.Override;
        old.Image.useSpriteMesh = old.UseMesh;
    }

    private static Sprite Isolate(Sprite source)
    {
        // Copy the sprite's own UV region (uv) off its atlas so the native glitch cannot sample adjacent items.
        var uv = source.uv.ToArray();
        var tex = source.texture;
        int x0 = Mathf.Clamp(Mathf.FloorToInt(uv.Min(v => v.x) * tex.width), 0, tex.width - 1);
        int y0 = Mathf.Clamp(Mathf.FloorToInt(uv.Min(v => v.y) * tex.height), 0, tex.height - 1);
        int w = Mathf.Clamp(Mathf.CeilToInt(uv.Max(v => v.x) * tex.width) - x0, 1, tex.width - x0);
        int h = Mathf.Clamp(Mathf.CeilToInt(uv.Max(v => v.y) * tex.height) - y0, 1, tex.height - y0);
        var tile = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
        var previous = RenderTexture.active;
        bool srgb = GL.sRGBWrite;
        var readback = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color32[] pixels;
        try
        {
            GL.sRGBWrite = tile.sRGB;
            Graphics.Blit(tex, tile, new Vector2((float)w / tex.width, (float)h / tex.height),
                new Vector2((float)x0 / tex.width, (float)y0 / tex.height));
            RenderTexture.active = tile;
            readback.ReadPixels(new Rect(0, 0, w, h), 0, 0, false);
            pixels = readback.GetPixels32().ToArray();
        }
        finally
        {
            GL.sRGBWrite = srgb;
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(tile);
            Object.Destroy(readback);
        }

        // Map the original triangles (indices) into upright sprite pixels, including trimmed or rotated atlas entries.
        int width = Mathf.RoundToInt(source.rect.width), height = Mathf.RoundToInt(source.rect.height);
        var image = new Color32[width * height];
        var pos = source.vertices.ToArray();
        var indices = source.triangles.ToArray();
        for (int i = 0; i < pos.Length; i++)
        {
            pos[i] = pos[i] * source.pixelsPerUnit + source.pivot;
            uv[i] = new Vector2(uv[i].x * tex.width - x0, uv[i].y * tex.height - y0);
        }
        for (int i = 0; i < indices.Length; i += 3)
        {
            int a = indices[i], b = indices[i + 1], c = indices[i + 2];
            var ab = pos[b] - pos[a];
            var ac = pos[c] - pos[a];
            float det = ab.x * ac.y - ab.y * ac.x;
            if (Math.Abs(det) < .00001f) continue;
            int left = Math.Max(0, (int)Math.Floor(Math.Min(pos[a].x, Math.Min(pos[b].x, pos[c].x))));
            int right = Math.Min(width, (int)Math.Ceiling(Math.Max(pos[a].x, Math.Max(pos[b].x, pos[c].x))));
            int bottom = Math.Max(0, (int)Math.Floor(Math.Min(pos[a].y, Math.Min(pos[b].y, pos[c].y))));
            int top = Math.Min(height, (int)Math.Ceiling(Math.Max(pos[a].y, Math.Max(pos[b].y, pos[c].y))));
            var ub = uv[b] - uv[a];
            var uc = uv[c] - uv[a];
            for (int y = bottom; y < top; y++)
            for (int x = left; x < right; x++)
            {
                float dx = x + .5f - pos[a].x, dy = y + .5f - pos[a].y;
                float s = (dx * ac.y - dy * ac.x) / det, t = (ab.x * dy - ab.y * dx) / det;
                if (s < -.00001f || t < -.00001f || s + t > 1.00001f) continue;
                int tx = Math.Clamp((int)(uv[a].x + s * ub.x + t * uc.x), 0, w - 1);
                int ty = Math.Clamp((int)(uv[a].y + s * ub.y + t * uc.y), 0, h - 1);
                image[y * width + x] = pixels[ty * w + tx];
            }
        }

        // Build triangles only for opaque runs in image, keeping cut-outs and gaps between separate parts.
        var verts = new List<Vector2> { Vector2.zero, new Vector2(width, height) };
        var tris = new List<ushort>();
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width;)
        {
            while (x < width && image[y * width + x].a < 8) x++;
            int start = x;
            while (x < width && image[y * width + x].a >= 8) x++;
            if (x == start) continue;
            if (verts.Count > ushort.MaxValue - 4) throw new InvalidDataException("Sprite silhouette exceeds mesh capacity");
            int v = verts.Count;
            verts.Add(new Vector2(start, y)); verts.Add(new Vector2(start, y + 1));
            verts.Add(new Vector2(x, y + 1)); verts.Add(new Vector2(x, y));
            tris.Add((ushort)v); tris.Add((ushort)(v + 1)); tris.Add((ushort)(v + 2));
            tris.Add((ushort)v); tris.Add((ushort)(v + 2)); tris.Add((ushort)(v + 3));
        }
        if (verts.Count == 2) throw new InvalidDataException("Empty sprite silhouette");
        // Upload the isolated pixels and mesh (copy) once, retaining the source sprite's alignment.
        var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.DontUnloadUnusedAsset
        };
        Sprite? copy = null;
        try
        {
            texture.SetPixels32(image);
            texture.Apply(false, true);
            copy = Sprite.Create(texture, new Rect(0, 0, width, height),
                new Vector2(source.pivot.x / width, source.pivot.y / height), source.pixelsPerUnit, 0, SpriteMeshType.FullRect);
            copy.hideFlags = HideFlags.DontUnloadUnusedAsset;
            copy.name = source.name + ".LabSuppliesFX";
            copy.OverrideGeometry(verts.ToArray(), tris.ToArray());
            return copy;
        }
        catch
        {
            if (copy) Object.Destroy(copy);
            Object.Destroy(texture);
            throw;
        }
    }

    public void Dispose()
    {
        // Release only the private sprites and textures (copies) owned by this shop panel.
        foreach (var binding in active.Values) Restore(binding);
        active.Clear();
        foreach (var copy in copies.Values)
            if (copy) { Object.Destroy(copy!.texture); Object.Destroy(copy); }
        copies.Clear();
    }
}
