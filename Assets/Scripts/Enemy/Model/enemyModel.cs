// EnemyModel.cs
// Contient uniquement les données et la logique métier de l'ennemi

using System;
using System.Diagnostics;

public class EnemyModel
{
    public int Health { get; private set; }
    public int MaxHealth { get; private set; }
    public int Damage { get; private set; }
    public float AtkDelay { get; private set; }

    public float HealthPercentage => (float)Health / MaxHealth;
    public bool IsAlive => Health > 0;

    public event Action OnHealthChanged;
    public event Action OnDeath;

    public EnemyModel(int health, int damage, float atkDelay)
    {
        Health = health;
        MaxHealth = health;
        Damage = damage;
        AtkDelay = atkDelay;
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;

        if (Health < 0)
        {
            Health = 0;
        }

        OnHealthChanged?.Invoke();

        if (Health <= 0)
        {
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