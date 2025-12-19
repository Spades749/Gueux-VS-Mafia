// WaveController.cs
// Controleur qui gere le systeme de vagues et le spawn des ennemis

using System;
using System.Collections;
using Enemy;
using Enemy.Controller;
using UnityEngine;
using Wave.Model;
using Wave.Vue;

namespace Wave.Controller
{
    public class WaveController : MonoBehaviour
    {
        public static event Action EOnPlayerVictory;

        private WaveModel _model;
        private WaveView _view;

        [Header("Spawn Settings")]
        [SerializeField] private GameObject _enemyPrefab;
        [SerializeField] private GameObject _bossPrefab;
        [SerializeField] private Transform _spawnPoint;
        [SerializeField] private float _timeBetweenWaves = 2f;

        [Header("Wave Settings")]
        [SerializeField] private int _totalWaves = 5;
        [SerializeField] private int _enemiesPerWave = 5;

        private GameObject _currentEnemy;
        private bool _isSpawning = false;

        private void Awake()
        {
            _view = GetComponent<WaveView>();

            if (_view == null)
            {
                Debug.LogError("WaveView component not found on " + gameObject.name);
            }
        }

        private void Start()
        {
            // Initialise le modele
            _model = new WaveModel(_totalWaves, _enemiesPerWave);

            // S'abonne aux evenements du modele
            _model.OnWaveStart += OnWaveStart;
            _model.OnWaveComplete += OnWaveComplete;
            _model.OnGameComplete += OnGameComplete;
            _model.OnEnemyKilled += OnEnemyKilled;

            // S'abonne a la mort des ennemis
            EnemyController.OnDeath += OnEnemyDeath;

            // Demarre la premiere vague
            StartWave();
        }

        private void OnDestroy()
        {
            if (_model != null)
            {
                _model.OnWaveStart -= OnWaveStart;
                _model.OnWaveComplete -= OnWaveComplete;
                _model.OnGameComplete -= OnGameComplete;
                _model.OnEnemyKilled -= OnEnemyKilled;
            }

            EnemyController.OnDeath -= OnEnemyDeath;
        }

        private void StartWave()
        {
            _view.UpdateWaveDisplay(_model.CurrentWave, _model.TotalWaves);
            _view.UpdateEnemyCount(0, _model.EnemiesPerWave);
            _view.HideBossWarning();
            SpawnNextEnemy();
        }

        private void SpawnNextEnemy()
        {
            if (_isSpawning) return;

            bool isBoss = _model.IsBossTime;

            // Affiche un avertissement pour le boss
            if (isBoss)
            {
                _view.ShowBossWarning();
                StartCoroutine(HideBossWarningAfterDelay(2f));
            }

            // Recupere les stats de l'ennemi
            EnemyStats stats = _model.GetEnemyStats(isBoss);

            // Choisit le prefab (boss ou ennemi normal)
            GameObject prefabToSpawn = isBoss && _bossPrefab != null ? _bossPrefab : _enemyPrefab;

            // Spawn l'ennemi
            _currentEnemy = Instantiate(prefabToSpawn, _spawnPoint.transform);
        
            // Determine le type
            EnemyType enemyType = isBoss ? EnemyType.Boss : EnemyType.Normal;

            // Configure l'ennemi avec les stats ET le type
            EnemyController enemyController = _currentEnemy.GetComponent<EnemyController>();
            if (enemyController != null)
            {
                enemyController.InitializeWithStats(stats.Health, stats.Damage, stats.AtkDelay, enemyType);
            }

            _isSpawning = false;
        }

        private void OnEnemyDeath()
        {
            _model.EnemyKilled();

            // Spawn le prochain ennemi si la vague n'est pas terminee
            if (!_model.IsWaveComplete)
            {
                Invoke(nameof(SpawnNextEnemy), 1f); // Delai avant le prochain spawn
            }
        }

        private void OnEnemyKilled(int enemiesKilled, int totalEnemies)
        {
            _view.UpdateEnemyCount(enemiesKilled, totalEnemies);
        }

        private void OnWaveStart(int waveNumber)
        {
            _view.HideWaveCompletePanel();
            StartWave();
        }

        private void OnWaveComplete()
        {
            _view.ShowWaveCompletePanel();

            if (!_model.IsGameComplete)
            {
                StartCoroutine(StartNextWaveAfterDelay());
            }
        }

        private void OnGameComplete()
        {
            _view.HideWaveCompletePanel();
            _view.ShowGameCompletePanel();
            Debug.Log("Victory! All waves completed!");
        
            // Notifier la victoire
            EOnPlayerVictory?.Invoke();
        }

        private IEnumerator StartNextWaveAfterDelay()
        {
            yield return new WaitForSeconds(_timeBetweenWaves);
            _model.StartNextWave();
        }

        private IEnumerator HideBossWarningAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            _view.HideBossWarning();
        }
    
        public void RestartGame()
        {
            _model.ResetWave();
            _view.HideGameCompletePanel();
            _view.HideWaveCompletePanel();
        
            // Reset l'AchievementManager pour la nouvelle run
            if (Core.AchievementManager.Instance != null)
            {
                Core.AchievementManager.Instance.ResetRunProgress();
            }
        
            StartWave();
        }
    }
}