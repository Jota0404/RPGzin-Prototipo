using UnityEditor;
using UnityEngine;

namespace RPGzin.EditorTools
{
    // Importa o kit de UI e os retratos (Assets/RPGzin/Resources/UI/kit e /retratos) sem reduzir para potência de 2, sem compressão e sem mipmaps,
    // para a arte ornamental sair nítida e nas proporções originais.
    sealed class UIKitImporter : AssetPostprocessor
    {
        public static uint GetVersion() => 2;

        void OnPreprocessTexture()
        {
            if (!assetPath.Contains("/Resources/UI/kit/") && !assetPath.Contains("/Resources/UI/retratos/")) return;
            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Default;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = 4096;
            importer.alphaIsTransparency = true;
            importer.isReadable = false;
        }
    }
}
