using UnityEngine;

namespace UI.Options
{
    /// <summary>
    /// Configuration du menu Options
    /// </summary>
    [CreateAssetMenu(fileName = "OptionsConfig", menuName = "Gueux VS Mafia/Options/Options Config")]
    public class OptionsConfig : ScriptableObject
    {
        #region Resolutions
        
        [Header("Resolutions Disponibles")]
        public Resolution[] availableResolutions = new Resolution[]
        {
            // 16:9
            new Resolution { width = 1920, height = 1080 },
            new Resolution { width = 2560, height = 1440 },
            new Resolution { width = 3840, height = 2160 },
            new Resolution { width = 1600, height = 900 },
            new Resolution { width = 1366, height = 768 },
            new Resolution { width = 1280, height = 720 },
            
            // 16:10
            new Resolution { width = 1920, height = 1200 },
            new Resolution { width = 1680, height = 1050 },
            new Resolution { width = 1440, height = 900 },
            new Resolution { width = 1280, height = 800 },
            
            // 4:3
            new Resolution { width = 1600, height = 1200 },
            new Resolution { width = 1280, height = 1024 },
            new Resolution { width = 1024, height = 768 },
            
            // Ultrawide 21:9
            new Resolution { width = 3440, height = 1440 },
            new Resolution { width = 2560, height = 1080 },
            
            // Ultrawide 32:9
            new Resolution { width = 5120, height = 1440 },
            new Resolution { width = 3840, height = 1080 }
        };
        
        #endregion

        #region UI Colors
        
        [Header("Couleurs UI")]
        public Color defaultColor = new Color(1f, 1f, 1f, 0.3f);
        public Color hoverColor = new Color(0.6f, 0.2f, 0.8f, 1f); // Violet
        public Color selectedColor = new Color(0.6f, 0.2f, 0.8f, 1f);
        
        #endregion

        #region Helper Methods
        
        public string[] GetResolutionStrings()
        {
            string[] resStrings = new string[availableResolutions.Length];
            for (int i = 0; i < availableResolutions.Length; i++)
            {
                resStrings[i] = $"{availableResolutions[i].width} x {availableResolutions[i].height}";
            }
            return resStrings;
        }

        public int FindResolutionIndex(int width, int height)
        {
            for (int i = 0; i < availableResolutions.Length; i++)
            {
                if (availableResolutions[i].width == width && availableResolutions[i].height == height)
                {
                    return i;
                }
            }
            return 0;
        }
        
        #endregion
    }
}