using UnityEditor;
using UnityEngine;

// Automatically gives every image in Level1/Art the right settings
// (Sprite, pixel-perfect, no compression), so you never touch the Inspector for them.
public class L1TextureImporter : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (!assetPath.Contains("/Level1/Art/"))
            return;

        TextureImporter importer = (TextureImporter)assetImporter;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.maxTextureSize = 4096;

        // Nova keeps the same scale as in the other levels (90, same size as in levels 2 and 3), everything else is 50.
        if (assetPath.Contains("/Level1/Art/Nova/"))
            importer.spritePixelsPerUnit = 90f;
        else
            importer.spritePixelsPerUnit = 50f;

        // Soft images (glow, vignette) must be smooth, all the others pixel-perfect.
        if (assetPath.Contains("/Level1/Art/Smooth/"))
            importer.filterMode = FilterMode.Bilinear;
        else
            importer.filterMode = FilterMode.Point;
    }
}
