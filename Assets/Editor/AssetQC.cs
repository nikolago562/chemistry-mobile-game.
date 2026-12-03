using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// The scripted part of the art QC checklist (08 §2, checks 1, 2 and 5) for every PNG under Assets/Art/Redesign:
/// palette-only colours, no half-transparent pixels (except glow sprites), the 1 px #3A2A2A outline on characters
/// and props, and pixel-art import settings. Menu: Chemistry Lab → Asset QC. Batch: -executeMethod AssetQC.Run.
/// Result in Logs/asset-qc-result.txt; marker ASSET_QC_PASSED.
/// </summary>
public static class AssetQC
{
    public const string Folder = "Assets/Art/Redesign";
    /// <summary>The 48-colour master palette as a strip of pixels (06 §3). Until it exists the palette rule is skipped.</summary>
    public const string PalettePath = Folder + "/palette.png";
    public static readonly Color32 Outline = new Color32(0x3A, 0x2A, 0x2A, 255);

    [MenuItem("Chemistry Lab/Asset QC")]
    public static void Run()
    {
        SelfTest();
        var problems = new List<string>();
        var palette = File.Exists(PalettePath) ? new HashSet<int>(Load(PalettePath).GetPixels32().Where(c => c.a > 0).Select(Key)) : null;
        var files = Directory.Exists(Folder) ? Directory.GetFiles(Folder, "*.png", SearchOption.AllDirectories).Select(f => f.Replace('\\', '/')).Where(f => f != PalettePath).ToArray() : new string[0];
        foreach (var file in files)
        {
            var texture = Load(file);
            problems.AddRange(Check(file, texture.GetPixels32(), texture.width, texture.height, palette));
            Object.DestroyImmediate(texture);
            if (AssetImporter.GetAtPath(file) is TextureImporter importer)
            {
                if (importer.filterMode != FilterMode.Point) problems.Add(file + ": filter must be Point");
                if (importer.textureCompression != TextureImporterCompression.Uncompressed) problems.Add(file + ": compression must be None");
            }
        }
        string head = problems.Count == 0 ? "PASS" : "FAIL";
        string note = files.Length + " assets checked" + (palette == null ? "; palette rule skipped (no " + PalettePath + " yet)" : "");
        Directory.CreateDirectory("Logs");
        File.WriteAllText("Logs/asset-qc-result.txt", head + "\n" + note + "\n" + string.Join("\n", problems));
        if (problems.Count == 0) Debug.Log("ASSET_QC_PASSED " + note); else Debug.LogError("Asset QC: " + problems.Count + " problems\n" + string.Join("\n", problems));
        if (Application.isBatchMode) EditorApplication.Exit(problems.Count == 0 ? 0 : 1);
    }

    /// <summary>All problems in one image. Pixels are bottom-up rows, as Unity gives them.</summary>
    public static IEnumerable<string> Check(string name, Color32[] pixels, int width, int height, HashSet<int> palette)
    {
        string lower = name.ToLowerInvariant();
        bool glow = lower.Contains("glow");
        bool outlined = lower.Contains("/characters/") || lower.Contains("/props/");
        int offPalette = 0, halfAlpha = 0, badEdge = 0;
        bool Clear(int x, int y) => x < 0 || y < 0 || x >= width || y >= height || pixels[y * width + x].a == 0;
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            var c = pixels[y * width + x];
            if (c.a == 0) continue;
            if (c.a < 255 && !glow) halfAlpha++;
            if (palette != null && !palette.Contains(Key(c))) offPalette++;
            if (outlined && (Clear(x - 1, y) || Clear(x + 1, y) || Clear(x, y - 1) || Clear(x, y + 1)) && Key(c) != Key(Outline)) badEdge++;
        }
        if (offPalette > 0) yield return name + ": " + offPalette + " pixels off the master palette";
        if (halfAlpha > 0) yield return name + ": " + halfAlpha + " half-transparent pixels (blur or anti-aliasing)";
        if (badEdge > 0) yield return name + ": " + badEdge + " edge pixels are not the #3A2A2A outline";
    }

    private static void Must(bool ok, string what) { if (!ok) throw new System.Exception("AssetQC self-test: " + what); }

    private static int Key(Color32 c) => c.r << 16 | c.g << 8 | c.b;

    private static Texture2D Load(string path)
    {
        var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        texture.LoadImage(File.ReadAllBytes(path));
        return texture;
    }

    /// <summary>A 3×3 prop: a clean one passes; a blurred, off-palette, unoutlined one trips all three rules.</summary>
    private static void SelfTest()
    {
        Color32 o = Outline, fill = new Color32(0xE8, 0xA1, 0x3A, 255), none = new Color32(0, 0, 0, 0);
        var palette = new HashSet<int> { Key(o), Key(fill) };
        Color32[] good = { o, o, o, o, fill, o, o, o, o };
        Must(!Check("x/props/good.png", good, 3, 3, palette).Any(), "AssetQC passes a clean prop");
        Color32[] bad = { none, none, none, none, new Color32(1, 2, 3, 128), none, none, none, none };
        Must(Check("x/props/bad.png", bad, 3, 3, palette).Count() == 3, "AssetQC catches palette, alpha and outline");
        Must(!Check("x/ui/glow.png", new[] { new Color32(0xE8, 0xA1, 0x3A, 90) }, 1, 1, palette).Any(), "Glow sprites may fade");
    }
}
