// PlayerController.cs
// Contrôleur qui gère la logique du joueur et fait le lien entre Model et View

using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private PlayerModel _model;
    private PlayerView _view;

    // Event statique pour communiquer avec l'UI
    public static event Action<int, int> EUpdateHealthBar;
    public static event Action EOnPlayerDeath;

    // Paramètres initiaux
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
        // Initialise le modèle
        _model = new PlayerModel(_initialHealth);

        // S'abonne aux événements du modèle
        _model.OnHealthChanged += OnHealthChanged;
        _model.OnDeath += OnPlayerDeath;

        // S'abonne aux événements externes
        CardDropFight.EDropCard += Attack;
        EnemyController.EDamagePlayer += Damage;

        // Notifie l'UI de l'état initial
        EUpdateHealthBar?.Invoke(_model.Health, _model.MaxHealth);
    }

    private void OnDestroy()
    {
        // Désabonne les événements
        if (_model != null)
        {
            _model.OnHealthChanged -= OnHealthChanged;
            _model.OnDeath -= OnPlayerDeath;
        }

        CardDropFight.EDropCard -= Attack;
        Enemy.EDamagePlayer -= Damage;
    }

    private void Attack()
    {
        _view.PlayAttackAnimation();

        // TODO: Instantiate card => Random Card from dictio
        //  - Invoke in Main ?
        //  - Init Here ?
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
        Debug.Log("Player is dead!");
    }

    // Méthodes publiques pour accéder aux données
    public int GetHealth() => _model.Health;
    public int GetMaxHealth() => _model.MaxHealth;
    public bool IsAlive() => _model.IsAlive;

    // Méthode publique pour soigner le joueur
    public void Heal(int amount)
    {
        _model.Heal(amount);
    }
}