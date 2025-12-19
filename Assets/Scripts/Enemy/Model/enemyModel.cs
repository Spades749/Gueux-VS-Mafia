using System;
using UnityEngine;
using UnityEngine.UI;

namespace Enemy.Model
{
    public int Health { get; private set; }
    public int MaxHealth { get; private set; }
    public int Damage { get; private set; }
    public float AtkDelay { get; private set; }
    public Sprite Sprite { get; private set; }
    public EnemyType Type { get; private set; }

    public float HealthPercentage => (float)Health / MaxHealth;
    public bool IsAlive => Health > 0;
    public bool IsBoss => Type == EnemyType.Boss;

    public event Action OnHealthChanged;
    public event Action OnDeath;
    public event Action OnBossOneShot;

    public EnemyModel(int health, int damage, float atkDelay, Sprite sprite, EnemyType type = EnemyType.Normal)
    {
        Health = health;
        MaxHealth = health;
        Damage = damage;
        AtkDelay = atkDelay;
        Sprite = sprite;
        Type = type;
    }

        public float HealthPercentage => (float)Health / MaxHealth;
        public bool IsAlive => Health > 0;
        public bool IsBoss => Type == EnemyType.Boss;

        public event Action OnHealthChanged;
        public event Action OnDeath;
        public event Action OnBossOneShot;

        public EnemyModel(int health, int damage, float atkDelay, EnemyType type = EnemyType.Normal)
        {
            Health = health;
            MaxHealth = health;
            Damage = damage;
            AtkDelay = atkDelay;
            Type = type;
        }

        public void TakeDamage(int damage)
        {
            int previousHealth = Health;
            Health -= damage;

            if (Health < 0)
            {
                Health = 0;
            }

            OnHealthChanged?.Invoke();

            if (Health <= 0)
            {
                if (IsBoss && previousHealth == MaxHealth)
                {
                    OnBossOneShot?.Invoke();
                }
            
                OnDeath?.Invoke();
            }
        }

        public void SetHealth(int health)
        {
            Health = health;
            MaxHealth = health;
            OnHealthChanged?.Invoke();
        }
    }
}