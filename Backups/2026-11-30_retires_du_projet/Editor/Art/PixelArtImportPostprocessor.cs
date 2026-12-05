using UnityEditor;

namespace TheLastMemory.EditorTools
{
    /// <summary>
    /// Impose les réglages pixel art à toute texture placée dans Assets/_Project/Art :
    /// filtre Point, sans compression, sans mipmaps, PPU commun. Le pivot n'est pas touché.
    /// </summary>
    public sealed class PixelArtImportPostprocessor : AssetPostprocessor
    {
        private const string ArtRoot = "Assets/_Project/Art/";

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(ArtRoot))
            {
                return;
            }

            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = PixelArt.PixelsPerUnit;
            importer.filterMode = UnityEngine.FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = UnityEngine.TextureWrapMode.Clamp;

            // Les planches sources gardent leur découpage éventuel ; les sprites extraits sont uniques.
            if (!assetPath.StartsWith(ArtRoot + "Source/"))
            {
                importer.spriteImportMode = SpriteImportMode.Single;
            }
        }
    }
}
