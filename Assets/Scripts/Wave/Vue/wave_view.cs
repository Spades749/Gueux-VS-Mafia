// WaveView.cs
// Gère l'affichage des informations de vague (UI)

using TMPro;
using UnityEngine;

namespace Wave.Vue
{
    public class WaveView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _waveText;
        [SerializeField] private TMP_Text _enemyCountText;
        [SerializeField] private GameObject _waveCompletePanel;
        [SerializeField] private GameObject _gameCompletePanel;
        [SerializeField] private TMP_Text _bossWarningText;

        private void Start()
        {
            HideWaveCompletePanel();
            HideGameCompletePanel();
            HideBossWarning();
        }

        public void UpdateWaveDisplay(int currentWave, int totalWaves)
        {
            if (_waveText != null)
            {
                _waveText.text = $"Wave {currentWave}/{totalWaves}";
            }
        }

        public void UpdateEnemyCount(int enemiesKilled, int totalEnemies)
        {
            if (_enemyCountText != null)
            {
                _enemyCountText.text = $"Enemies: {enemiesKilled}/{totalEnemies}";
            }
        }

        public void ShowWaveCompletePanel()
        {
            if (_waveCompletePanel != null)
            {
                _waveCompletePanel.SetActive(true);
            }
        }

        public void HideWaveCompletePanel()
        {
            if (_waveCompletePanel != null)
            {
                _waveCompletePanel.SetActive(false);
            }
        }

        public void ShowGameCompletePanel()
        {
            if (_gameCompletePanel != null)
            {
                _gameCompletePanel.SetActive(true);
            }
        }

        public void HideGameCompletePanel()
        {
            if (_gameCompletePanel != null)
            {
                _gameCompletePanel.SetActive(false);
            }
        }

        public void ShowBossWarning()
        {
            if (_bossWarningText != null)
            {
                _bossWarningText.gameObject.SetActive(true);
                _bossWarningText.text = "BOSS INCOMING!";
            }
        }

        public void HideBossWarning()
        {
            if (_bossWarningText != null)
            {
                _bossWarningText.gameObject.SetActive(false);
            }
        }
    }
}