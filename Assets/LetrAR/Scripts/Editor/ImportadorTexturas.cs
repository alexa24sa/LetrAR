using UnityEditor;

namespace LetrAR.Editor
{
    /// <summary>
    /// Ajusta la importación: las cartillas deben ser legibles por CPU y sin compresión (Vuforia las usa
    /// para crear Image Targets); los íconos se importan como sprites.
    /// </summary>
    public class ImportadorTexturas : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            var imp = (TextureImporter)assetImporter;
            if (assetPath.Contains("/Resources/Cartillas/"))
            {
                imp.textureType = TextureImporterType.Default;
                imp.isReadable = true;
                imp.mipmapEnabled = false;
                imp.npotScale = TextureImporterNPOTScale.None;
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.alphaSource = TextureImporterAlphaSource.None;
            }
            else if (assetPath.Contains("/Resources/Iconos/"))
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.mipmapEnabled = false;
                imp.alphaIsTransparency = true;
            }
        }
    }
}
