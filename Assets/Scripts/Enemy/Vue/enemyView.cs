// EnemyView.cs
// Gère l'affichage de l'ennemi (animations, barre de vie, etc.)

using UnityEngine;
using UnityEngine.UI;

namespace Enemy.Vue
{
    public class EnemyView : MonoBehaviour
    {
        [SerializeField] private Animator _animator;
        [SerializeField] private Image _hpBar;

        public void UpdateHealthBar(float healthPercentage)
        {
            if (_hpBar != null)
            {
                _hpBar.fillAmount = healthPercentage;
            }
        }

        public void PlayAttackAnimation()
        {
            if (_animator != null)
            {
                _animator.SetTrigger("attack");
            }
        }

        public void PlayDeathAnimation()
        {
            if (_animator != null)
            {
                _animator.SetTrigger("death");
            }
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}