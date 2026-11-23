using UnityEditor;

sealed class PrintTextureImport : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/Resources/Art/")) return;
        var plate=(TextureImporter)assetImporter;
        plate.npotScale=TextureImporterNPOTScale.None;
        plate.alphaIsTransparency=assetPath.EndsWith(".png") && !assetPath.EndsWith("Tooth.png");
        plate.textureCompression=TextureImporterCompression.Uncompressed;
        plate.wrapMode=assetPath.EndsWith("Tooth.png")?UnityEngine.TextureWrapMode.Repeat:UnityEngine.TextureWrapMode.Clamp;
    }
}
