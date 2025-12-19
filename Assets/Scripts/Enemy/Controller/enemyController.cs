using NUnit.Framework;
using System;
using System.Collections;
using Cartes.Controller;
using Enemy.Model;
using Enemy.Vue;
using Fight;
using System.Collections.Generic;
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
    [SerializeField] private Image _sprite;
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
        int random = UnityEngine.Random.Range(0, _listSprite.Count);
        Sprite sprite = _listSprite[random];

        _model = new EnemyModel(health, damage, atkDelay, sprite, type);
        
        _model.OnHealthChanged += OnHealthChanged;
        _model.OnDeath += OnEnemyDeath;
        _model.OnBossOneShot += OnBossOneShot;
        
        CardDropFight.EAttack += Damage;
        
        _view.UpdateHealthBar(_model.HealthPercentage);
        _view.UpdateSprite(sprite);
        
        _attackCoroutine = StartCoroutine(AttackRoutine());
        
        Debug.Log($"[EnemyController] Initialized: Type={type}, HP={health}, Damage={damage}");
    }

    private void OnDestroy()
    {
        // Desabonne les evenements
        if (_model != null)
        {
            Initialize(health, damage, atkDelay, type);
        }

        private void Initialize(int health, int damage, float atkDelay, EnemyType type)
        {
            _model = new EnemyModel(health, damage, atkDelay, type);
        
            _model.OnHealthChanged += OnHealthChanged;
            _model.OnDeath += OnEnemyDeath;
            _model.OnBossOneShot += OnBossOneShot;
        
            CardDropFight.EAttack += Damage;
        
            _view.UpdateHealthBar(_model.HealthPercentage);
        
            _attackCoroutine = StartCoroutine(AttackRoutine());
        
            Debug.Log($"[EnemyController] Initialized: Type={type}, HP={health}, Damage={damage}");
        }

        private void OnDestroy()
        {
            // Desabonne les evenements
            if (_model != null)
            {
                _model.OnHealthChanged -= OnHealthChanged;
                _model.OnDeath -= OnEnemyDeath;
                _model.OnBossOneShot -= OnBossOneShot;
            }
        
            CardDropFight.EAttack -= Damage;
        
            // Arrete la coroutine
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
            int damage = card.Damage;
            _model.TakeDamage(damage);
        }

        private void OnHealthChanged()
        {
            _view.UpdateHealthBar(_model.HealthPercentage);
        }

        private void OnEnemyDeath()
        {
            OnDeath?.Invoke();
            Destroy(gameObject);
        }

        private void OnBossOneShot()
        {
            Debug.Log("[EnemyController] BOSS ONE-SHOT!");
        
            if (Core.AchievementManager.Instance != null)
            {
                Core.AchievementManager.Instance.OnBossOneShot();
            }
        }

        // Methodes publiques pour acceder aux donnees
        public int GetHealth() => _model?.Health ?? 0;
        public int GetMaxHealth() => _model?.MaxHealth ?? 0;
        public bool IsAlive() => _model?.IsAlive ?? false;
        public bool IsBoss() => _model?.IsBoss ?? false;
        public EnemyType GetEnemyType() => _model?.Type ?? EnemyType.Normal;
    }
}