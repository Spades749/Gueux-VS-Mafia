// WaveModel.cs
// Contient les données et la logique du système de vagues

using System;

namespace Wave.Model
{
    public class WaveModel
    {
        public int CurrentWave { get; private set; }
        public int EnemiesKilledInWave { get; private set; }
        public int TotalWaves { get; private set; }
        public int EnemiesPerWave { get; private set; }
    
        public bool IsWaveComplete => EnemiesKilledInWave >= EnemiesPerWave;
        public bool IsGameComplete => CurrentWave >= TotalWaves;
        public bool IsBossTime => EnemiesKilledInWave == EnemiesPerWave - 1;

        public event Action OnWaveComplete;
        public event Action OnGameComplete;
        public event Action<int> OnWaveStart;
        public event Action<int, int> OnEnemyKilled; // (enemiesKilled, totalEnemies)

        public WaveModel(int totalWaves = 3, int enemiesPerWave = 4)
        {
            CurrentWave = 1;
            EnemiesKilledInWave = 0;
            TotalWaves = totalWaves;
            EnemiesPerWave = enemiesPerWave;
        }

        public void EnemyKilled()
        {
            EnemiesKilledInWave++;
            OnEnemyKilled?.Invoke(EnemiesKilledInWave, EnemiesPerWave);

            if (IsWaveComplete)
            {
                OnWaveComplete?.Invoke();
            }
        }

        public void StartNextWave()
        {
            CurrentWave++;
            EnemiesKilledInWave = 0;

            if (IsGameComplete)
            {
                OnGameComplete?.Invoke();
            }
            else
            {
                OnWaveStart?.Invoke(CurrentWave);
            }
        }

        public void ResetWave()
        {
            CurrentWave = 1;
            EnemiesKilledInWave = 0;
        }

        // Calcule les stats d'un ennemi en fonction de la vague et s'il s'agit d'un boss
        public EnemyStats GetEnemyStats(bool isBoss)
        {
            int baseHealth = 50;
            int baseDamage = 1;
            float baseAtkDelay = 3f;

            if (isBoss)
            {
                // Boss : x3 HP et dégâts
                return new EnemyStats(
                    baseHealth * 3 * CurrentWave,
                    baseDamage * 3 * CurrentWave,
                    baseAtkDelay * 0.75f // Boss attaque un peu plus vite
                );
            }
            else
            {
                // Ennemi normal : scaling progressif
                return new EnemyStats(
                    baseHealth + (CurrentWave) * 30,
                    baseDamage + (CurrentWave) * 2,
                    baseAtkDelay
                );
            }
        }
    }

// Struct pour stocker les stats d'un ennemi
    public struct EnemyStats
    {
        public int Health;
        public int Damage;
        public float AtkDelay;

        public EnemyStats(int health, int damage, float atkDelay)
        {
            Health = health;
            Damage = damage;
            AtkDelay = atkDelay;
        }
    }
}