// WaveController.cs
// Contrôleur qui gère le système de vagues et le spawn des ennemis

using System;
using System.Collections;
using UnityEngine;

public class WaveController : MonoBehaviour
{

    public static event Action EOnPlayerVictory;

    private WaveModel _model;
    private WaveView _view;

    [Header("Spawn Settings")]
    [SerializeField] private GameObject _enemyPrefab;
    [SerializeField] private GameObject _bossPrefab; // Optionnel : prefab différent pour le boss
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
        // Initialise le modèle
        _model = new WaveModel(_totalWaves, _enemiesPerWave);

        // S'abonne aux événements du modèle
        _model.OnWaveStart += OnWaveStart;
        _model.OnWaveComplete += OnWaveComplete;
        _model.OnGameComplete += OnGameComplete;
        _model.OnEnemyKilled += OnEnemyKilled;

        // S'abonne à la mort des ennemis
        EnemyController.OnDeath += OnEnemyDeath;

        // Démarre la première vague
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

        // Récupère les stats de l'ennemi
        EnemyStats stats = _model.GetEnemyStats(isBoss);

        // Choisit le prefab (boss ou ennemi normal)
        GameObject prefabToSpawn = isBoss && _bossPrefab != null ? _bossPrefab : _enemyPrefab;

        // Spawn l'ennemi
        _currentEnemy = Instantiate(prefabToSpawn, _spawnPoint.transform);
        

        // Configure l'ennemi avec les stats
        EnemyController enemyController = _currentEnemy.GetComponent<EnemyController>();
        if (enemyController != null)
        {
            enemyController.InitializeWithStats(stats.Health, stats.Damage, stats.AtkDelay);
        }

        _isSpawning = false;
    }

    private void OnEnemyDeath()
    {
        _model.EnemyKilled();

        // Spawn le prochain ennemi si la vague n'est pas terminée
        if (!_model.IsWaveComplete)
        {
            Invoke(nameof(SpawnNextEnemy), 1f); // Délai avant le prochain spawn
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
            // Démarre la prochaine vague après un délai
            StartCoroutine(StartNextWaveAfterDelay());
        }
    }

    private void OnGameComplete()
    {
        _view.HideWaveCompletePanel();
        _view.ShowGameCompletePanel();
        Debug.Log("Victory! All waves completed!");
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

    // Méthode publique pour recommencer le jeu
    public void RestartGame()
    {
        _model.ResetWave();
        _view.HideGameCompletePanel();
        _view.HideWaveCompletePanel();
        StartWave();
    }
}