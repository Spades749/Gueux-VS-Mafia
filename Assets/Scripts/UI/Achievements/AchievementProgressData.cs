using UnityEngine;

namespace UI.Achievements
{
    /// <summary>
    /// Gestion de la progression des succes avec PlayerPrefs
    /// </summary>
    public static class AchievementProgressData
    {
        #region Keys
        
        private const string DEATH_COUNT_KEY = "Achievement_DeathCount";
        private const string CARDS_UNLOCKED_KEY = "Achievement_CardsUnlocked";
        private const string BOSS_ONESHOT_KEY = "Achievement_BossOneShot";
        private const string BENJAMIN_UNLOCKED_KEY = "Achievement_BenjaminUnlocked";
        private const string POLYSHKOW_UNLOCKED_KEY = "Achievement_PolyshkowUnlocked";
        private const string FIRST_FUSION_KEY = "Achievement_FirstFusion";
        private const string PERFECT_RUN_KEY = "Achievement_PerfectRun";
        
        #endregion

        #region Death Count
        
        public static int DeathCount
        {
            get => PlayerPrefs.GetInt(DEATH_COUNT_KEY, 0);
            set
            {
                PlayerPrefs.SetInt(DEATH_COUNT_KEY, value);
                PlayerPrefs.Save();
            }
        }

        public static void IncrementDeathCount()
        {
            DeathCount++;
        }
        
        #endregion

        #region Cards Unlocked
        
        public static int CardsUnlocked
        {
            get => PlayerPrefs.GetInt(CARDS_UNLOCKED_KEY, 0);
            set
            {
                PlayerPrefs.SetInt(CARDS_UNLOCKED_KEY, value);
                PlayerPrefs.Save();
            }
        }
        
        #endregion

        #region Boss One Shot
        
        public static bool BossOneShotAchieved
        {
            get => PlayerPrefs.GetInt(BOSS_ONESHOT_KEY, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(BOSS_ONESHOT_KEY, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }
        
        #endregion

        #region Special Cards
        
        public static bool BenjaminUnlocked
        {
            get => PlayerPrefs.GetInt(BENJAMIN_UNLOCKED_KEY, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(BENJAMIN_UNLOCKED_KEY, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool PolyshkowUnlocked
        {
            get => PlayerPrefs.GetInt(POLYSHKOW_UNLOCKED_KEY, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(POLYSHKOW_UNLOCKED_KEY, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool FirstFusionDone
        {
            get => PlayerPrefs.GetInt(FIRST_FUSION_KEY, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(FIRST_FUSION_KEY, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }
        
        #endregion

        #region Perfect Run
        
        public static bool PerfectRunAchieved
        {
            get => PlayerPrefs.GetInt(PERFECT_RUN_KEY, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(PERFECT_RUN_KEY, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }
        
        #endregion

        #region Reset
        
        /// <summary>
        /// Reset tous les compteurs (debug)
        /// </summary>
        public static void ResetAll()
        {
            DeathCount = 0;
            CardsUnlocked = 0;
            BossOneShotAchieved = false;
            BenjaminUnlocked = false;
            PolyshkowUnlocked = false;
            FirstFusionDone = false;
            PerfectRunAchieved = false;
            
            Debug.Log("[AchievementProgressData] All progress reset");
        }
        
        #endregion
    }
}