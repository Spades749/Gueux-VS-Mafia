using UnityEngine;

namespace UI.Achievements.Model
{
    /// <summary>
    /// Donnees d'un succes individuel
    /// </summary>
    [System.Serializable]
    public class AchievementData
    {
        #region Fields

        public string id; // "first_boss", "first_death", "one_tap", "all_cards"
        public string title;
        public string description;
        public Sprite icon;
        public bool isUnlocked;

        #endregion

        #region Constructor

        public AchievementData(string id, string title, string description)
        {
            this.id = id;
            this.title = title;
            this.description = description;
            this.isUnlocked = false;
        }

        #endregion

        #region PlayerPrefs

        private string GetPrefsKey()
        {
            return $"Achievement_{id}";
        }

        public void Save()
        {
            PlayerPrefs.SetInt(GetPrefsKey(), isUnlocked ? 1 : 0);
            PlayerPrefs.Save();
        }

        public void Load()
        {
            isUnlocked = PlayerPrefs.GetInt(GetPrefsKey(), 0) == 1;
        }

        public void Reset()
        {
            isUnlocked = false;
            Save();
        }

        #endregion
    }
}