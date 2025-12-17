using System.Collections.Generic;
using UnityEngine;

namespace UI.Achievements.Model
{
    /// <summary>
    /// Modele gerant la logique des succes
    /// </summary>
    public class AchievementsModel
    {
        #region Fields

        private List<AchievementData> achievements;

        #endregion

        #region Events

        public event System.Action<AchievementData> OnAchievementUnlocked;
        public event System.Action<int, int> OnProgressChanged; // (unlocked, total)

        #endregion

        #region Constructor

        public AchievementsModel(AchievementData[] achievementsData)
        {
            achievements = new List<AchievementData>(achievementsData);
            LoadAll();
        }

        #endregion

        #region Properties

        public List<AchievementData> Achievements => achievements;

        #endregion

        #region Save/Load

        public void LoadAll()
        {
            foreach (var achievement in achievements)
            {
                achievement.Load();
            }

            NotifyProgressChanged();
        }

        public void SaveAll()
        {
            foreach (var achievement in achievements)
            {
                achievement.Save();
            }
        }

        public void ResetAll()
        {
            foreach (var achievement in achievements)
            {
                achievement.Reset();
            }

            NotifyProgressChanged();
        }

        #endregion

        #region Achievement Management

        public void UnlockAchievement(string id)
        {
            AchievementData achievement = GetAchievementById(id);

            if (achievement != null && !achievement.isUnlocked)
            {
                achievement.isUnlocked = true;
                achievement.Save();

                OnAchievementUnlocked?.Invoke(achievement);
                NotifyProgressChanged();

                Debug.Log($"Achievement unlocked: {achievement.title}");
            }
        }

        public bool IsAchievementUnlocked(string id)
        {
            AchievementData achievement = GetAchievementById(id);
            return achievement != null && achievement.isUnlocked;
        }

        public AchievementData GetAchievementById(string id)
        {
            return achievements.Find(a => a.id == id);
        }

        #endregion

        #region Progress

        public int GetUnlockedCount()
        {
            int count = 0;
            foreach (var achievement in achievements)
            {
                if (achievement.isUnlocked)
                {
                    count++;
                }
            }
            return count;
        }

        public int GetTotalCount()
        {
            return achievements.Count;
        }

        public float GetProgressPercentage()
        {
            if (achievements.Count == 0) return 0f;
            return (float)GetUnlockedCount() / (float)GetTotalCount();
        }

        private void NotifyProgressChanged()
        {
            OnProgressChanged?.Invoke(GetUnlockedCount(), GetTotalCount());
        }

        #endregion
    }
}