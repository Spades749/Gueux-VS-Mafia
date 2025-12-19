// EnemyView.cs
// Gère l'affichage de l'ennemi (animations, barre de vie, etc.)

using UnityEngine;
using UnityEngine.UI;

namespace Enemy.Vue
{
    [SerializeField] private Animator _animator;
    [SerializeField] private Image _hpBar;
    [SerializeField] private Image _sprite;

    public void UpdateHealthBar(float healthPercentage)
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

    public void UpdateSprite(Sprite sprite)
    {
        _sprite.sprite = sprite;
    }

    public void PlayAttackAnimation()
    {
        if (_animator != null)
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