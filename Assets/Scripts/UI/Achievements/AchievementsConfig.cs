using UnityEngine;
using UI.Achievements.Model;

namespace UI.Achievements
{
    /// <summary>
    /// Configuration des succes avec les 6 nouveaux succes
    /// </summary>
    [CreateAssetMenu(fileName = "AchievementsConfig", menuName = "Gueux VS Mafia/Achievements Config")]
    public class AchievementsConfig : ScriptableObject
    {
        #region Achievements
        
        [Header("Achievements")]
        public AchievementData[] achievements = new AchievementData[]
        {
            new AchievementData("noob", "Noob", "Faire sa première mort"),
            new AchievementData("iron_iv", "Iron IV", "Mourir 5 fois"),
            new AchievementData("one_punch_gueux", "One Punch Gueux", "One shot un boss"),
            new AchievementData("rapace_prime", "Rapace Prime", "Débloquer toutes les cartes"),
            new AchievementData("ben", "Ben", "Débloquer Benjamin le singe codeur"),
            new AchievementData("fusion", "Fuuuuuuuuuuusion !", "Fusionner Polish et Cow"),
            new AchievementData("developpeurs", "Développeurs !", "Entrer le Konami Code dans le menu principal")
        };
        
        #endregion

        #region Colors
        
        [Header("Colors")]
        public Color backgroundColor = new Color(0.15f, 0.15f, 0.15f, 0.95f);
        public Color violetPastel = new Color(0.72f, 0.58f, 0.96f, 1f);
        public Color cardBackgroundColor = Color.white;
        public Color textColor = Color.black;
        public Color textLockedColor = new Color(0.5f, 0.5f, 0.5f, 1f);
        
        #endregion

        #region Layout
        
        [Header("Layout")]
        public float cardWidth = 300f;
        public float cardHeight = 400f;
        public float cardSpacing = 20f;
        
        #endregion

        #region Hover Animation
        
        [Header("Hover Animation")]
        public float hoverScale = 1.05f;
        public float hoverDuration = 0.2f;
        
        #endregion

        #region Validation
        
        private void OnValidate()
        {
            for (int i = 0; i < achievements.Length; i++)
            {
                if (string.IsNullOrEmpty(achievements[i].id))
                {
                    Debug.LogWarning($"Achievement at index {i} has no ID!");
                }
            }
        }
        
        #endregion
    }
}