using UnityEngine;
using UI.Achievements.Model;

namespace UI.Achievements
{
    /// <summary>
    /// Configuration du menu Succes
    /// </summary>
    [CreateAssetMenu(fileName = "AchievementsConfig", menuName = "Gueux VS Mafia/Achievements/Achievements Config")]
    public class AchievementsConfig : ScriptableObject
    {
        #region Achievements Definition

        [Header("Succes")]
        [Tooltip("Liste des 4 succes du jeu")]
        public AchievementData[] achievements = new AchievementData[]
        {
            new AchievementData("first_boss", "Premier Boss Vaincu", "Battez votre premier boss"),
            new AchievementData("first_death", "Première Défaite", "Perdez votre premier combat"),
            new AchievementData("one_tap", "One Tap", "Éliminez un ennemi en un coup"),
            new AchievementData("all_cards", "Collection Complète", "Obtenez 100% des cartes")
        };

        #endregion

        #region UI Colors - Violet Pastel Theme

        [Header("Couleurs UI")]
        public Color violetPastel = new Color(0.72f, 0.58f, 0.96f, 1f);
        public Color backgroundColor = new Color(0.15f, 0.15f, 0.15f, 0.95f);
        public Color cardBackgroundColor = Color.white;
        public Color cardBorderColor = new Color(0.85f, 0.85f, 0.85f, 1f);
        public Color textColor = Color.black;
        public Color textLockedColor = new Color(0.5f, 0.5f, 0.5f, 1f);

        #endregion

        #region Card Dimensions

        [Header("Dimensions des cartes")]
        public Vector2 cardSize = new Vector2(250, 350);
        public float cardSpacing = 30f;
        public float iconSize = 150f;

        #endregion

        #region Progress Bar

        [Header("Barre de Progression")]
        public Vector2 progressBarPosition = new Vector2(-50, -50); // Haut droite
        public Vector2 progressBarSize = new Vector2(250, 40);

        #endregion

        #region Hover Animation

        [Header("Animation Hover")]
        public float hoverScale = 1.05f;
        public float hoverDuration = 0.15f;

        #endregion

        #region Helper Methods

        public int GetTotalAchievementsCount()
        {
            return achievements.Length;
        }

        public AchievementData GetAchievementById(string id)
        {
            foreach (var achievement in achievements)
            {
                if (achievement.id == id)
                {
                    return achievement;
                }
            }
            return null;
        }

        #endregion
    }
}