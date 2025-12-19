using System;
using System.Collections;
using Cartes.Controller;
using Fight;
using UnityEngine;
using UnityEngine.UI;

namespace Enemy
{
    public class Enemy : MonoBehaviour
    {
        [SerializeField] private Animator _animator;

        [SerializeField] private Image _hpBar;
        public static event Action OnDeath;
        public static event Action<int> EDamagePlayer;

        [SerializeField] private int _health;
        [SerializeField] private int _maxHealth;
        [SerializeField] private int _damage;
        [SerializeField] private float _atkDelay;

        private Coroutine _attackCoroutine;

        void Start()
        {
            CardDropFight.EAttack += Damage;
            _health = 150;
            _maxHealth = _health;
            _damage = 5;
            _atkDelay = 1f;

            // Start attacking when enemy spawns
            _attackCoroutine = StartCoroutine(AttackRoutine());
        }

        private void OnDestroy()
        {
            CardDropFight.EAttack -= Damage;

            // Stop the coroutine when enemy is destroyed
            if (_attackCoroutine != null)
            {
                StopCoroutine(_attackCoroutine);
            }

            OnDeath?.Invoke();
        }

        void Update()
        {

        }

        private IEnumerator AttackRoutine()
        {

            yield return new WaitForSeconds(_atkDelay);

            while (true)
            {
                Attack();
                yield return new WaitForSeconds(_atkDelay);
            }
        }

        void Attack()
        {
            EDamagePlayer?.Invoke(_damage);
            _animator.SetTrigger("attack");

        }

        void Damage(CardController card)
        {
            int damage = card.Damage;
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
}