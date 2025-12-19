using TMPro;
using UnityEngine;

namespace AtK_Animation.View
{
    public class AnimationView : MonoBehaviour
    {
        [SerializeField] TMP_Text _text;
        [SerializeField] Animator _animator;
        void Start()
        {
        
        }

        public void Delete()
        {
            Destroy(gameObject);
        }

        internal void UpdateDisplay(string text)
        {
            _text.text = text;
        }

        public void ShowDamage()
        {
            //_animator.SetTrigger("text");
        }
    }
}
