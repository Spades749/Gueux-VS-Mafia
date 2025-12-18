// PlayerView.cs
// Gère l'affichage du joueur (animations, effets visuels, etc.)

using UnityEngine;
using UnityEngine.UI;

public class PlayerView : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private Image _hpBar;
    void Start()
    {
        PlayerController.EUpdateHealthBar += UpdateHealthBar;
    }

    private void OnDestroy()
    {
        PlayerController.EUpdateHealthBar -= UpdateHealthBar;
    }
    public void PlayAttackAnimation()
    {
        if (_animator != null)
        {
            _animator.SetTrigger("attack");
        }
    }

    private void UpdateHealthBar(int _current, int max)
    {
        _hpBar.fillAmount = (float)_current / max;
    }
}