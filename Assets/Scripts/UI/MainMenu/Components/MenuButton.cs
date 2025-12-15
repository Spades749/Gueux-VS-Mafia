using System.Collections;
using System.Collections.Generic;
using Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI.MainMenu.Components
{
    /// <summary>
    /// MenuButton
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class MenuButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        #region Serialized Fields
        
        [Header("Light Beam")]
        [SerializeField] private Image lightBeam;
        [SerializeField] private RectTransform lightBeamRect;
        
        [Header("Particles")]
        [SerializeField] private RectTransform particlesContainer;
        [SerializeField] private GameObject particlePrefab;
        
        [Header("Text")]
        [SerializeField] private Text buttonText;
        [SerializeField] private Outline textOutline;
        
        [Header("Configuration")]
        [SerializeField] private MainMenuConfig config;
        
        #endregion

        #region Private Fields
        
        private Button button;
        private Coroutine beamCoroutine;
        private Coroutine pulsationCoroutine;
        private List<ParticleUI> activeParticles = new List<ParticleUI>();
        private bool isHovering;
        private Color originalTextColor;
        private Color originalOutlineColor;
        private float screenStartX;
        private float beamEndX;
        
        #endregion

        #region Unity Lifecycle
        
        private void Awake()
        {
            button = GetComponent<Button>();
            
            if (buttonText != null)
            {
                originalTextColor = buttonText.color;
            }
            
            if (textOutline != null)
            {
                originalOutlineColor = textOutline.effectColor;
            }
            
            if (lightBeam != null)
            {
                lightBeam.enabled = false;
            }
            
            CalculatePositions();
        }

        private void CalculatePositions()
        {
            RectTransform canvasRect = GetComponentInParent<Canvas>().GetComponent<RectTransform>();
            RectTransform buttonRect = transform as RectTransform;
            
            screenStartX = -canvasRect.rect.width / 2f;
            
            beamEndX = buttonRect.anchoredPosition.x + buttonRect.rect.width + 400f;
        }

        private void Update()
        {
            if (isHovering)
            {
                UpdateParticles();
            }
        }
        
        #endregion

        #region Pointer Events
        
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!button.interactable) return;
            
            isHovering = true;
            AudioManager.Instance.PlayButtonHover();
            
            if (beamCoroutine != null) StopCoroutine(beamCoroutine);
            beamCoroutine = StartCoroutine(AnimateBeamEntry());
            
            if (buttonText != null)
            {
                buttonText.color = Color.white * config.TextGlowIntensity;
            }
            
            if (textOutline != null)
            {
                textOutline.effectColor = new Color(0f, 0f, 0f, 1f);
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            isHovering = false;
            
            if (beamCoroutine != null) StopCoroutine(beamCoroutine);
            if (pulsationCoroutine != null) StopCoroutine(pulsationCoroutine);
            beamCoroutine = StartCoroutine(AnimateBeamExit());
            
            StopAllParticles();
            
            if (buttonText != null)
            {
                buttonText.color = originalTextColor;
            }
            
            if (textOutline != null)
            {
                textOutline.effectColor = originalOutlineColor;
            }
        }
        
        #endregion

        #region Beam Animation
        
        private IEnumerator AnimateBeamEntry()
        {
            if (lightBeam == null || lightBeamRect == null) yield break;
            
            float duration = 0.05f;
            float elapsed = 0f;
            
            lightBeam.enabled = true;
            lightBeam.color = config.ParticleColor;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                lightBeamRect.anchoredPosition = new Vector2(screenStartX, 0f);
                float currentWidth = Mathf.Lerp(0f, beamEndX - screenStartX, t);
                lightBeamRect.sizeDelta = new Vector2(currentWidth, 150f);
                
                yield return null;
            }
            
            lightBeamRect.anchoredPosition = new Vector2(screenStartX, 0f);
            lightBeamRect.sizeDelta = new Vector2(beamEndX - screenStartX, 150f);
            
            pulsationCoroutine = StartCoroutine(PulsateBeam());
            SpawnParticles();
        }

        private IEnumerator AnimateBeamExit()
        {
            if (lightBeam == null || lightBeamRect == null) yield break;
            
            float duration = 0.3f;
            float elapsed = 0f;
            
            Vector2 currentSize = lightBeamRect.sizeDelta;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                float currentWidth = Mathf.Lerp(currentSize.x, 0f, t);
                lightBeamRect.sizeDelta = new Vector2(currentWidth, 150f);
                
                Color color = config.ParticleColor;
                color.a = Mathf.Lerp(1f, 0f, t);
                lightBeam.color = color;
                
                yield return null;
            }
            
            lightBeam.enabled = false;
        }

        private IEnumerator PulsateBeam()
        {
            while (isHovering)
            {
                float time = Time.time;
                float pulse = Mathf.Sin(time * 3f) * 0.15f + 0.85f;
                
                Color color = config.ParticleColor;
                color.a = pulse;
                lightBeam.color = color;
                
                yield return null;
            }
        }
        
        #endregion

        #region Particles System
        
        private void SpawnParticles()
        {
            if (particlesContainer == null || particlePrefab == null) return;
            
            RectTransform canvasRect = GetComponentInParent<Canvas>().GetComponent<RectTransform>();
            RectTransform buttonRect = transform as RectTransform;
            
            Vector3[] buttonCorners = new Vector3[4];
            buttonRect.GetWorldCorners(buttonCorners);
            Vector2 buttonWorldPos = (buttonCorners[0] + buttonCorners[2]) / 2f;
            
            Vector2 buttonCanvasPos;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect,
                RectTransformUtility.WorldToScreenPoint(null, buttonWorldPos),
                null,
                out buttonCanvasPos
            );
            
            float particleStartX = -100f;
            float particleEndX = beamEndX - screenStartX;
            
            for (int i = 0; i < 80; i++)
            {
                GameObject particleGO = Instantiate(particlePrefab, particlesContainer);
                ParticleUI particle = particleGO.AddComponent<ParticleUI>();
                
                particle.Initialize(particleStartX, particleEndX, Random.Range(0f, 2f), buttonCanvasPos.y);
                activeParticles.Add(particle);
            }
        }

        private void UpdateParticles()
        {
            foreach (var particle in activeParticles)
            {
                if (particle != null)
                {
                    particle.UpdatePosition(config.ParticleSpeed);
                }
            }
        }

        private void StopAllParticles()
        {
            foreach (var particle in activeParticles)
            {
                if (particle != null)
                {
                    Destroy(particle.gameObject);
                }
            }
            activeParticles.Clear();
        }
        
        #endregion

        #region Public Methods
        
        public void PlayClickSound()
        {
            AudioManager.Instance.PlayButtonClick();
        }
        
        #endregion
    }

    /// <summary>
    /// Classe pour gerer une particule UI individuelle
    /// </summary>
    public class ParticleUI : MonoBehaviour
    {
        private RectTransform rectTransform;
        private Image image;
        private float startX;
        private float endX;
        private float currentX;
        private float delay;
        private float lifetime;
        private bool isTrail;
        
        public void Initialize(float start, float end, float initialDelay, float yPosition)
        {
            rectTransform = GetComponent<RectTransform>();
            image = GetComponent<Image>();
            
            startX = start;
            endX = end;
            delay = initialDelay;
            lifetime = 0f;
            
            isTrail = Random.value > 0.5f;
            
            if (isTrail)
            {
                rectTransform.sizeDelta = new Vector2(Random.Range(20f, 35f), Random.Range(3f, 5f));
            }
            else
            {
                float size = Random.Range(8f, 12f);
                rectTransform.sizeDelta = new Vector2(size, size);
            }
            
            float randomY = yPosition + Random.Range(-75f, 75f);
            rectTransform.anchoredPosition = new Vector2(startX - 100f, randomY);
            
            image.color = new Color(1f, 1f, 1f, 0f);
        }

        public void UpdatePosition(float speed)
        {
            if (delay > 0f)
            {
                delay -= Time.deltaTime;
                return;
            }
            
            lifetime += Time.deltaTime;
            currentX = startX + (lifetime * speed);
            
            if (currentX > endX)
            {
                currentX = startX - 100f;
                lifetime = 0f;
            }
            
            rectTransform.anchoredPosition = new Vector2(currentX, rectTransform.anchoredPosition.y);
            
            float alpha;
            float totalDistance = endX - startX;
            float currentDistance = currentX - startX;
            float progress = currentDistance / totalDistance;
            
            if (progress < 0.15f)
            {
                alpha = progress / 0.15f;
            }
            else if (progress > 0.85f)
            {
                alpha = (1f - progress) / 0.15f;
            }
            else
            {
                alpha = 1f;
            }
            
            float brightness = Random.Range(1.2f, 1.5f);
            image.color = new Color(brightness, brightness, brightness, alpha);
        }
    }
}