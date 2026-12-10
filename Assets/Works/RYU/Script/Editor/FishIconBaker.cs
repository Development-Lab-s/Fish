using System.IO;
using UnityEditor;
using UnityEngine;
using Works.BK._00_Script.SO;

namespace Works.RYU.Script.Tools
{
    public static class FishIconBaker
    {
        private const int Size = 512;
        private const string FishFolder = "Assets/Works/RYU/SO/Fish";
        private const string IconFolder = "Assets/Works/RYU/Sprites/FishIcons";
        private static readonly Vector3 Origin = new(0f, -1000f, 0f);

        [MenuItem("Tools/Fish/Bake Icons")]
        private static void Bake()
        {
            Directory.CreateDirectory(IconFolder);

            var renderTexture = new RenderTexture(Size, Size, 24, RenderTextureFormat.ARGB32);
            var camera = new GameObject("IconCamera").AddComponent<Camera>();
            camera.transform.position = Origin + Vector3.back * 4.2f;
            camera.fieldOfView = 30f;
            camera.farClipPlane = 20f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.clear;
            camera.targetTexture = renderTexture;

            foreach (string guid in AssetDatabase.FindAssets("t:FishDataSO", new[] { FishFolder }))
            {
                var data = AssetDatabase.LoadAssetAtPath<FishDataSO>(AssetDatabase.GUIDToAssetPath(guid));
                if (data.prefab == null) continue;

                GameObject fish = Object.Instantiate(data.prefab, Origin, Quaternion.Euler(0f, 90f, 0f));
                Fit(fish);
                camera.Render();
                Object.DestroyImmediate(fish);

                data.sprite = Save(renderTexture, data.id);
                EditorUtility.SetDirty(data);
            }

            Object.DestroyImmediate(camera.gameObject);
            renderTexture.Release();
            AssetDatabase.SaveAssets();
        }

        private static void Fit(GameObject fish)
        {
            Renderer[] renderers = fish.GetComponentsInChildren<Renderer>();
            Bounds bounds = renderers[0].bounds;
            foreach (Renderer r in renderers)
                bounds.Encapsulate(r.bounds);

            float scale = 2f / Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
            fish.transform.localScale *= scale;
            fish.transform.position -= (bounds.center - Origin) * scale;
        }

        private static Sprite Save(RenderTexture renderTexture, string id)
        {
            RenderTexture.active = renderTexture;
            var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            texture.ReadPixels(new Rect(0, 0, Size, Size), 0, 0);
            RenderTexture.active = null;

            string path = $"{IconFolder}/Icon_{id}.png";
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);

            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
