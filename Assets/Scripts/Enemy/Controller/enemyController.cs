using System;
using System.Collections;
using System.Collections.Generic;
using Cartes.Controller;
using Enemy.Model;
using Enemy.Vue;
using Fight;
using UnityEngine;
using UnityEngine.UI;

namespace Enemy.Controller
{
    public class EnemyController : MonoBehaviour
    {
        private EnemyModel _model;
        private EnemyView _view;
        private Coroutine _attackCoroutine;
    
        public static event Action OnDeath;
        public static event Action<int> EDamagePlayer;
    
        [SerializeField] private int _initialHealth = 50;
        [SerializeField] private int _initialDamage = 1;
        [SerializeField] private float _initialAtkDelay = 5f;
        [SerializeField] private EnemyType _enemyType = EnemyType.Normal;
        [SerializeField] private List<Sprite> _listSprite;

        private void Awake()
        {
            _view = GetComponent<EnemyView>();
        
            if (_view == null)
            {
                Debug.LogError("EnemyView component not found on " + gameObject.name);
            }
        }

        private void Start()
        {
            if (_model == null)
            {
                Initialize(_initialHealth, _initialDamage, _initialAtkDelay, _enemyType);
            }
        }
    
        public void InitializeWithStats(int health, int damage, float atkDelay, EnemyType type = EnemyType.Normal)
        {
            Initialize(health, damage, atkDelay, type);
        }

        private void Initialize(int health, int damage, float atkDelay, EnemyType type)
        {
            Sprite sprite = null;
            if (_listSprite != null && _listSprite.Count > 0)
            {
                int random = UnityEngine.Random.Range(0, _listSprite.Count);
                sprite = _listSprite[random];
            }

            // Création du modèle
            _model = new EnemyModel(health, damage, atkDelay, sprite, type);
            
            // Abonnement aux événements du modèle
            _model.OnHealthChanged += OnHealthChanged;
            _model.OnDeath += OnEnemyDeath;
            _model.OnBossOneShot += OnBossOneShot;
            
            // Abonnement aux événements externes
            CardDropFight.EAttack += Damage;
            
            // Mise à jour de la vue
            _view.UpdateHealthBar(_model.HealthPercentage);
            if (sprite != null) _view.UpdateSprite(sprite);
            
            // Lancement de l'attaque
            _attackCoroutine = StartCoroutine(AttackRoutine());
            
            Debug.Log($"[EnemyController] Initialized: Type={type}, HP={health}, Damage={damage}");
        }

        private void OnDestroy()
        {
            // Désabonne les événements
            if (_model != null)
            {
                _model.OnHealthChanged -= OnHealthChanged;
                _model.OnDeath -= OnEnemyDeath;
                _model.OnBossOneShot -= OnBossOneShot;
            }
        
            CardDropFight.EAttack -= Damage;
        
            // Arrête la coroutine
            if (_attackCoroutine != null)
            {
                StopCoroutine(_attackCoroutine);
            }
        }

        private IEnumerator AttackRoutine()
        {
            yield return new WaitForSeconds(_model.AtkDelay);
        
            while (_model.IsAlive)
            {
                Attack();
                yield return new WaitForSeconds(_model.AtkDelay);
            }
        }

        private void Attack()
        {
            EDamagePlayer?.Invoke(_model.Damage);
            _view.PlayAttackAnimation();
        }

        private void Damage(CardController card)
        {
            if (_model == null || !_model.IsAlive) return;

            int damage = card.Damage;
            _model.TakeDamage(damage);
        }

        private void OnHealthChanged()
        {
            _view.UpdateHealthBar(_model.HealthPercentage);
        }

        private void OnEnemyDeath()
        {
            _view.PlayDeathAnimation();
            OnDeath?.Invoke();
            
            Destroy(gameObject, 0.5f); 
        }

        private void OnBossOneShot()
        {
            Debug.Log("[EnemyController] 🎯 BOSS ONE-SHOT DETECTED!");
        
            // FIX : Appeler AchievementManager
            if (Core.AchievementManager.Instance != null)
            {
                Debug.Log("[EnemyController] Notifying AchievementManager...");
                Core.AchievementManager.Instance.OnBossOneShot();
            }
            else
            {
                Debug.LogWarning("[EnemyController] AchievementManager is NULL!");
            }
        }

        // Méthodes publiques pour accéder aux données
        public int GetHealth() => _model?.Health ?? 0;
        public int GetMaxHealth() => _model?.MaxHealth ?? 0;
        public bool IsAlive() => _model?.IsAlive ?? false;
        public bool IsBoss() => _model?.IsBoss ?? false;
        public EnemyType GetEnemyType() => _model?.Type ?? EnemyType.Normal;
    }
}