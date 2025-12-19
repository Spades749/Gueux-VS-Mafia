// PlayerController.cs
// Controleur qui gere la logique du joueur et fait le lien entre Model et View

using System;
using Enemy.Controller;
using Fight;
using Player.Model;
using Player.Vue;
using UnityEngine;

namespace Player.Controller
{
    public class PlayerController : MonoBehaviour
    {
        private PlayerModel _model;
        private PlayerView _view;
    
        public static event Action<int, int> EUpdateHealthBar;
        public static event Action EOnPlayerDeath;
    
        [SerializeField] private int _initialHealth = 100;

        private void Awake()
        {
            _view = GetComponent<PlayerView>();

            if (_view == null)
            {
                Debug.LogError("PlayerView component not found on " + gameObject.name);
            }
        }

        private void Start()
        {
            _model = new PlayerModel(_initialHealth);

            // S'abonne aux evenements du modele
            _model.OnHealthChanged += OnHealthChanged;
            _model.OnDeath += OnPlayerDeath;

            // S'abonne aux evenements externes
            CardDropFight.EDropCard += Attack;
            EnemyController.EDamagePlayer += Damage;

            // Notifie l'UI de l'etat initial
            EUpdateHealthBar?.Invoke(_model.Health, _model.MaxHealth);
        }

        private void OnDestroy()
        {
            // Desabonne les evenements
            if (_model != null)
            {
                _model.OnHealthChanged -= OnHealthChanged;
                _model.OnDeath -= OnPlayerDeath;
            }

            CardDropFight.EDropCard -= Attack;
            EnemyController.EDamagePlayer -= Damage;
        }

        private void Attack()
        {
            _view.PlayAttackAnimation();
        }

        private void Damage(int amount)
        {
            _model.TakeDamage(amount);
        }

        private void OnHealthChanged()
        {
            EUpdateHealthBar?.Invoke(_model.Health, _model.MaxHealth);
        }

        private void OnPlayerDeath()
        {
            Debug.Log("[PlayerController] Player is dead!");
        
            // Notifier l'event statique
            EOnPlayerDeath?.Invoke();
        
            // Notifier l'AchievementManager
            if (Core.AchievementManager.Instance != null)
            {
                // L'AchievementManager est deja abonne a EOnPlayerDeath
                // Pas besoin d'appeler directement
            }
        }

        // Methodes publiques pour acceder aux donnees
        public int GetHealth() => _model.Health;
        public int GetMaxHealth() => _model.MaxHealth;
        public bool IsAlive() => _model.IsAlive;

        // Methode publique pour soigner le joueur
        public void Heal(int amount)
        {
            _model.Heal(amount);
        }
    }
}