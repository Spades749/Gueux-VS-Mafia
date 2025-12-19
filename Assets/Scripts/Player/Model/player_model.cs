// PlayerModel.cs
// Contient uniquement les données et la logique métier du joueur

using System;

namespace Player.Model
{
    public class PlayerModel
    {
        public int Health { get; private set; }
        public int MaxHealth { get; private set; }

        public float HealthPercentage => (float)Health / MaxHealth;
        public bool IsAlive => Health > 0;

        public event Action OnHealthChanged;
        public event Action OnDeath;

        public PlayerModel(int health)
        {
            Health = health;
            MaxHealth = health;
        }

        public void TakeDamage(int amount)
        {
            Health -= amount;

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

        public void Heal(int amount)
        {
            Health += amount;

            if (Health > MaxHealth)
            {
                Health = MaxHealth;
            }

            OnHealthChanged?.Invoke();
        }

        public void SetMaxHealth(int maxHealth)
        {
            MaxHealth = maxHealth;
            Health = maxHealth;
            OnHealthChanged?.Invoke();
        }
    }
}