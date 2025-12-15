#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Editor
{
    /// <summary>
    /// Utilitaire pour creer des sprites placeholder pour les succes
    /// </summary>
    public class AchievementPlaceholderCreator : EditorWindow
    {
        [MenuItem("Gueux VS Mafia/Tools/Create Achievement Placeholders")]
        private static void ShowWindow()
        {
            AchievementPlaceholderCreator window = GetWindow<AchievementPlaceholderCreator>();
            window.titleContent = new GUIContent("Achievement Placeholders");
            window.minSize = new Vector2(300, 200);
            window.Show();
        }

        private void OnGUI()
        {
            GUILayout.Label("Create Achievement Placeholder Sprites", EditorStyles.boldLabel);
            GUILayout.Space(10);
            
            EditorGUILayout.HelpBox(
                "Crée 4 sprites colorés pour les succès:\n" +
                "• Rouge (Boss)\n" +
                "• Gris (Death)\n" +
                "• Jaune (One Tap)\n" +
                "• Vert (All Cards)", 
                MessageType.Info);
            
            GUILayout.Space(10);
            
            if (GUILayout.Button("Create Placeholder Sprites", GUILayout.Height(40)))
            {
                CreatePlaceholders();
            }
            
            GUILayout.Space(10);
            
            EditorGUILayout.HelpBox(
                "Les sprites seront créés dans:\nAssets/Sprites/Achievements/Placeholders/", 
                MessageType.None);
        }

        private void CreatePlaceholders()
        {
            // Create folder
            string folderPath = "Assets/Sprites/Achievements/Placeholders";
            if (!AssetDatabase.IsValidFolder("Assets/Sprites"))
            {
                AssetDatabase.CreateFolder("Assets", "Sprites");
            }
            if (!AssetDatabase.IsValidFolder("Assets/Sprites/Achievements"))
            {
                AssetDatabase.CreateFolder("Assets/Sprites", "Achievements");
            }
            if (!AssetDatabase.IsValidFolder(folderPath))
            {
                AssetDatabase.CreateFolder("Assets/Sprites/Achievements", "Placeholders");
            }
            
            // Create 4 colored sprites
            CreateColoredSprite(folderPath, "Boss_Placeholder", new Color(0.9f, 0.3f, 0.2f, 1f)); // Rouge
            CreateColoredSprite(folderPath, "Death_Placeholder", new Color(0.4f, 0.4f, 0.4f, 1f)); // Gris
            CreateColoredSprite(folderPath, "OneTap_Placeholder", new Color(1f, 0.9f, 0.2f, 1f)); // Jaune
            CreateColoredSprite(folderPath, "AllCards_Placeholder", new Color(0.2f, 0.8f, 0.4f, 1f)); // Vert
            
            AssetDatabase.Refresh();
            
            EditorUtility.DisplayDialog("Success", 
                "Placeholder sprites créés!\n\n" +
                "Localisation: " + folderPath + "\n\n" +
                "Assigne-les dans AchievementsConfig", 
                "OK");
            
            // Select the folder
            Object obj = AssetDatabase.LoadAssetAtPath<Object>(folderPath);
            Selection.activeObject = obj;
            EditorGUIUtility.PingObject(obj);
        }

        private void CreateColoredSprite(string folderPath, string name, Color color)
        {
            int size = 256;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            
            // Create a circle with gradient
            Vector2 center = new Vector2(size / 2f, size / 2f);
            float radius = size / 2f - 10;
            
            for (int x = 0; x < size; x++)
            {
                for (int y = 0; y < size; y++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), center);
                    
                    if (dist < radius)
                    {
                        // Gradient from center
                        float gradient = 1f - (dist / radius) * 0.3f;
                        Color pixelColor = color * gradient;
                        pixelColor.a = 1f;
                        tex.SetPixel(x, y, pixelColor);
                    }
                    else if (dist < radius + 5)
                    {
                        // Border
                        tex.SetPixel(x, y, Color.white);
                    }
                    else
                    {
                        // Transparent outside
                        tex.SetPixel(x, y, Color.clear);
                    }
                }
            }
            
            tex.Apply();
            
            // Save as PNG
            byte[] bytes = tex.EncodeToPNG();
            string path = $"{folderPath}/{name}.png";
            System.IO.File.WriteAllBytes(path, bytes);
            
            // Import as sprite
            AssetDatabase.ImportAsset(path);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Bilinear;
                importer.maxTextureSize = 512;
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }
            
            Debug.Log($"Created placeholder sprite: {name}");
        }
    }
}
#endif