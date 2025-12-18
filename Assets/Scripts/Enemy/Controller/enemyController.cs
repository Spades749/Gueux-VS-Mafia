// EnemyController.cs (Mise à jour)
// Ajout de la méthode InitializeWithStats pour le système de vagues

using System;
using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private EnemyModel _model;
    private EnemyView _view;
    private Coroutine _attackCoroutine;

    // Events statiques pour communiquer avec d'autres systèmes
    public static event Action OnDeath;
    public static event Action<int> EDamagePlayer;

    // Paramètres initiaux (peuvent être configurés dans l'Inspector)
    [SerializeField] private int _initialHealth = 50;
    [SerializeField] private int _initialDamage = 1;
    [SerializeField] private float _initialAtkDelay = 5f;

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
        // Si l'ennemi n'est pas initialisé via InitializeWithStats, utilise les valeurs par défaut
        if (_model == null)
        {
            Initialize(_initialHealth, _initialDamage, _initialAtkDelay);
        }
    }

    // NOUVELLE MÉTHODE : Permet d'initialiser l'ennemi avec des stats personnalisées
    public void InitializeWithStats(int health, int damage, float atkDelay)
    {
        Initialize(health, damage, atkDelay);
    }

    private void Initialize(int health, int damage, float atkDelay)
    {
        // Initialise le modèle
        _model = new EnemyModel(health, damage, atkDelay);
        
        // S'abonne aux événements du modèle
        _model.OnHealthChanged += OnHealthChanged;
        _model.OnDeath += OnEnemyDeath;
        
        // S'abonne aux événements externes
        CardDropFight.EAttack += Damage;
        
        // Met à jour l'affichage initial
        _view.UpdateHealthBar(_model.HealthPercentage);
        
        // Démarre la routine d'attaque
        _attackCoroutine = StartCoroutine(AttackRoutine());
    }

    private void OnDestroy()
    {
        // Désabonne les événements
        if (_model != null)
        {
            _model.OnHealthChanged -= OnHealthChanged;
            _model.OnDeath -= OnEnemyDeath;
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

    // Méthodes publiques pour accéder aux données
    public int GetHealth() => _model?.Health ?? 0;
    public int GetMaxHealth() => _model?.MaxHealth ?? 0;
    public bool IsAlive() => _model?.IsAlive ?? false;
}