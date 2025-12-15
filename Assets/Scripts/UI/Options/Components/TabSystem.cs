using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

namespace UI.Options.Components
{
    /// <summary>
    /// Systeme de tabs avec animation du selecteur violet
    /// </summary>
    public class TabSystem : MonoBehaviour
    {
        #region Serialized Fields
        
        [Header("Tabs")]
        [SerializeField] private Button videoTab;
        [SerializeField] private Button audioTab;
        
        [Header("Visual")]
        [SerializeField] private RectTransform selector;
        [SerializeField] private float animationDuration = 0.2f;
        
        [Header("Colors")]
        [SerializeField] private Color normalTextColor = new Color(0.7f, 0.7f, 0.7f, 1f);
        [SerializeField] private Color hoverTextColor = new Color(0.85f, 0.85f, 0.85f, 1f);
        [SerializeField] private Color selectedTextColor = Color.white;
        
        #endregion

        #region Private Fields
        
        private TMP_Text videoText;
        private TMP_Text audioText;
        private Coroutine animationCoroutine;
        private int currentTab = 0; // 0 = video, 1 = audio
        
        #endregion

        #region Events
        
        public event System.Action<int> OnTabChanged;
        
        #endregion

        #region Unity Lifecycle
        
        private void Start()
        {
            videoText = videoTab.GetComponentInChildren<TMP_Text>();
            audioText = audioTab.GetComponentInChildren<TMP_Text>();
            
            videoTab.onClick.AddListener(() => SelectTab(0));
            audioTab.onClick.AddListener(() => SelectTab(1));
            
            // Add hover events
            AddHoverEvents(videoTab, 0);
            AddHoverEvents(audioTab, 1);
            
            // Init sur Video
            SelectTab(0, false);
        }

        private void OnDestroy()
        {
            videoTab.onClick.RemoveAllListeners();
        }
        
        #endregion
        
        #region Hover Events
        
        private void AddHoverEvents(Button button, int tabIndex)
        {
            EventTrigger trigger = button.gameObject.GetComponent<EventTrigger>();
            if (trigger == null)
            {
                trigger = button.gameObject.AddComponent<EventTrigger>();
            }
            
            // PointerEnter
            EventTrigger.Entry entryEnter = new EventTrigger.Entry();
            entryEnter.eventID = EventTriggerType.PointerEnter;
            entryEnter.callback.AddListener((data) => { OnTabHoverEnter(tabIndex); });
            trigger.triggers.Add(entryEnter);
            
            // PointerExit
            EventTrigger.Entry entryExit = new EventTrigger.Entry();
            entryExit.eventID = EventTriggerType.PointerExit;
            entryExit.callback.AddListener((data) => { OnTabHoverExit(tabIndex); });
            trigger.triggers.Add(entryExit);
        }
        
        private void OnTabHoverEnter(int tabIndex)
        {
            // Only change color if not selected
            if (tabIndex != currentTab)
            {
                TMP_Text text = tabIndex == 0 ? videoText : audioText;
                text.color = hoverTextColor;
            }
        }
        
        private void OnTabHoverExit(int tabIndex)
        {
            // Only restore color if not selected
            if (tabIndex != currentTab)
            {
                TMP_Text text = tabIndex == 0 ? videoText : audioText;
                text.color = normalTextColor;
            }
        }
        
        #endregion

        #region Tab Selection
        
        public void SelectTab(int index, bool animate = true)
        {
            if (currentTab == index) return;
            
            currentTab = index;
            OnTabChanged?.Invoke(index);
            
            // Update text colors
            videoText.color = index == 0 ? selectedTextColor : normalTextColor;
            audioText.color = index == 1 ? selectedTextColor : normalTextColor;
            
            // Animate selector
            RectTransform targetRect = index == 0 ? videoTab.GetComponent<RectTransform>() : audioTab.GetComponent<RectTransform>();
            
            if (animationCoroutine != null)
            {
                StopCoroutine(animationCoroutine);
            }
            
            if (animate)
            {
                animationCoroutine = StartCoroutine(AnimateSelector(targetRect));
            }
            else
            {
                selector.anchoredPosition = targetRect.anchoredPosition;
                selector.sizeDelta = targetRect.sizeDelta;
            }
        }
        
        #endregion

        #region Animation
        
        private IEnumerator AnimateSelector(RectTransform target)
        {
            Vector2 startPos = selector.anchoredPosition;
            Vector2 endPos = target.anchoredPosition;
            Vector2 startSize = selector.sizeDelta;
            Vector2 endSize = target.sizeDelta;
            
            float elapsed = 0f;
            
            while (elapsed < animationDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / animationDuration;
                
                // Smooth easing
                t = Mathf.SmoothStep(0f, 1f, t);
                
                selector.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
                selector.sizeDelta = Vector2.Lerp(startSize, endSize, t);
                
                yield return null;
            }
            
            selector.anchoredPosition = endPos;
            selector.sizeDelta = endSize;
        }
        
        #endregion
    }
}