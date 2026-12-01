using UnityEditor;

public class LogoImporter : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (!assetPath.Contains("LogoOneShot")) return;
        var ti = assetImporter as TextureImporter;
        ti.textureType         = TextureImporterType.Sprite;
        ti.spriteImportMode    = SpriteImportMode.Single;
        ti.alphaSource         = TextureImporterAlphaSource.FromInput;
        ti.alphaIsTransparency = true;
        ti.isReadable          = true;
        ti.mipmapEnabled       = false;
        ti.maxTextureSize      = 2048;
        ti.textureCompression  = TextureImporterCompression.Uncompressed;
    }
}
