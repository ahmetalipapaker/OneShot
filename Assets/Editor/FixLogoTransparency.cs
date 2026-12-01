using UnityEngine;
using UnityEditor;
using System.IO;

// OneShot → Fix Logo Transparency
// LogoOneShot.png'yi okur, köşe piksel rengini arka plan sayar,
// benzer renkleri şeffaf yapar ve Sprite olarak kaydeder.
public static class FixLogoTransparency
{
    [MenuItem("OneShot/Fix Logo Transparency")]
    static void Fix()
    {
        const string PATH = "Assets/Resources/LogoOneShot.png";

        var ti = AssetImporter.GetAtPath(PATH) as TextureImporter;
        if (ti == null) { Debug.LogError("[OneShot] LogoOneShot.png bulunamadı: " + PATH); return; }

        // Okuma için geçici import
        ti.textureType        = TextureImporterType.Default;
        ti.isReadable         = true;
        ti.alphaSource        = TextureImporterAlphaSource.FromInput;
        ti.alphaIsTransparency = true;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        AssetDatabase.ImportAsset(PATH, ImportAssetOptions.ForceUpdate);

        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(PATH);
        if (tex == null) { Debug.LogError("[OneShot] Texture yüklenemedi!"); return; }

        var pixels = tex.GetPixels32();
        int w = tex.width, h = tex.height;

        // 4 köşe pikselden arka plan rengi ortalaması
        Color32 tl = pixels[(h - 1) * w];
        Color32 tr = pixels[(h - 1) * w + w - 1];
        Color32 bl = pixels[0];
        Color32 br = pixels[w - 1];

        float bgR = (tl.r + tr.r + bl.r + br.r) / 4f;
        float bgG = (tl.g + tr.g + bl.g + br.g) / 4f;
        float bgB = (tl.b + tr.b + bl.b + br.b) / 4f;

        Debug.Log($"[OneShot] Arka plan rengi: R={bgR:F0} G={bgG:F0} B={bgB:F0}");

        // Eşik: arka plana yakın renkleri şeffaf yap
        const float THRESHOLD = 45f;

        for (int i = 0; i < pixels.Length; i++)
        {
            float dr = pixels[i].r - bgR;
            float dg = pixels[i].g - bgG;
            float db = pixels[i].b - bgB;
            if (Mathf.Sqrt(dr * dr + dg * dg + db * db) < THRESHOLD)
                pixels[i] = new Color32(pixels[i].r, pixels[i].g, pixels[i].b, 0);
        }

        // Sonucu kaydet
        var result = new Texture2D(w, h, TextureFormat.RGBA32, false);
        result.SetPixels32(pixels);
        result.Apply();
        File.WriteAllBytes(PATH, result.EncodeToPNG());
        Object.DestroyImmediate(result);

        // Sprite olarak tekrar import et
        AssetDatabase.ImportAsset(PATH, ImportAssetOptions.ForceUpdate);
        ti = AssetImporter.GetAtPath(PATH) as TextureImporter;
        if (ti != null)
        {
            ti.textureType         = TextureImporterType.Sprite;
            ti.spriteImportMode    = SpriteImportMode.Single;
            ti.alphaIsTransparency = true;
            ti.alphaSource         = TextureImporterAlphaSource.FromInput;
            ti.isReadable          = true;
            ti.mipmapEnabled       = false;
            ti.maxTextureSize      = 2048;
            ti.textureCompression  = TextureImporterCompression.Uncompressed;
            AssetDatabase.ImportAsset(PATH, ImportAssetOptions.ForceUpdate);
        }

        AssetDatabase.Refresh();
        Debug.Log("[OneShot] Logo şeffaf yapıldı! Şimdi Setup Main Menu Scene çalıştır.");
    }
}
