using System;
using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Image _hpBar;
    public static event Action OnDeath;


    [SerializeField] private int _health;
    [SerializeField] private int _maxHealth;

    void Start()
    {
        CardDropFight.EAttack += Attack;

        _health = 150;
        _maxHealth = _health;
    }
    private void OnDestroy()
    {
        CardDropFight.EAttack -= Attack;
        OnDeath?.Invoke();
        Debug.Log("ALED JE SUIS MORT");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Attack(int damage)
    {
        if (_health - damage <= 0)
        {
            Destroy(gameObject);
            _hpBar.fillAmount = 0f;
            return;
        }

        _health -= damage;
        _hpBar.fillAmount = (float)_health / _maxHealth;

    }
}
