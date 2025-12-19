using UnityEngine;
using UnityEngine.UI;

namespace Player.Vue
{
    public class PlayerHealthBar : MonoBehaviour
    {
        [SerializeField] private Image _hpBar;

        void Start()
        {
            Player.EUpdateHealthBar += UpdateHealthBar;   
        }

        private void OnDestroy()
        {
            Player.EUpdateHealthBar -= UpdateHealthBar;
        }

        private void UpdateHealthBar(int _current, int max)
        {
            _hpBar.fillAmount = (float)_current / max;
            Debug.Log("Degat");
        }
    }
}
