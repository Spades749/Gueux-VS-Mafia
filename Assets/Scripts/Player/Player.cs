using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    public static event Action<int, int> EUpdateHealthBar;

    [SerializeField] private Animator _animator;
    private int _health;
    private int _maxHealth;
    void Start()
    {
        _health = 100;
        _maxHealth = _health;
        CardDropFight.EDropCard += Attack;
        Enemy.EDamagePlayer += Damage;
    }

    private void OnDestroy()
    {
        CardDropFight.EDropCard -= Attack;
        Enemy.EDamagePlayer -= Damage;
    }
    void Update()
    { 
    }

    void Attack()
    {
        _animator.SetTrigger("attack");


        // Instantiate card => Random Card form dictio 
        //  - Invoke in Main ?
        //  - Init Here ? 
    }

    void Damage(int amount)
    {
        if (_health - amount <= 0)
        {
            
            return;
        } 

        _health -= amount;
        EUpdateHealthBar?.Invoke(_health, _maxHealth);

    }
}
