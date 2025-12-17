using System.Collections.Generic;
using UnityEngine;

namespace UI.CardCollection
{
    /// <summary>
    /// Configuration pour le menu Collection de Cartes
    /// </summary>
    [CreateAssetMenu(fileName = "CardCollectionConfig", menuName = "Gueux VS Mafia/Card Collection Config")]
    public class CardCollectionConfig : ScriptableObject
    {
        #region Card List
        
        [Header("Cards")]
        [Tooltip("Liste de toutes les cartes du jeu")]
        [SerializeField] private List<CardData> allCards = new List<CardData>();
        
        public List<CardData> AllCards => allCards;
        
        #endregion

        #region Colors
        
        [Header("Colors")]
        [SerializeField] private Color backgroundColor = new Color(0.15f, 0.15f, 0.15f, 0.95f);
        [SerializeField] private Color violetPastel = new Color(0.72f, 0.58f, 0.96f, 1f);
        [SerializeField] private Color cardBackgroundColor = Color.white;
        [SerializeField] private Color textColor = Color.black;
        [SerializeField] private Color textLockedColor = new Color(0.5f, 0.5f, 0.5f, 1f);
        
        public Color BackgroundColor => backgroundColor;
        public Color VioletPastel => violetPastel;
        public Color CardBackgroundColor => cardBackgroundColor;
        public Color TextColor => textColor;
        public Color TextLockedColor => textLockedColor;
        
        #endregion

        #region Layout
        
        [Header("Layout - Plus grosses cartes pour 2 rangees")]
        [SerializeField] private int cardsPerRow = 7;
        [SerializeField] private float cardWidth = 220f;
        [SerializeField] private float cardHeight = 300f;
        [SerializeField] private float horizontalSpacing = 20f;
        [SerializeField] private float verticalSpacing = 20f;
        
        public int CardsPerRow => cardsPerRow;
        public float CardWidth => cardWidth;
        public float CardHeight => cardHeight;
        public float HorizontalSpacing => horizontalSpacing;
        public float VerticalSpacing => verticalSpacing;
        
        #endregion

        #region Hover Animation
        
        [Header("Hover Animation")]
        [SerializeField] private float hoverScale = 1.05f;
        [SerializeField] private float hoverDuration = 0.2f;
        [SerializeField] private Color glowColor = new Color(0.72f, 0.58f, 0.96f, 1f);
        [SerializeField] private Vector2 glowDistance = new Vector2(0f, 0f);
        [SerializeField] private Vector2 glowSpread = new Vector2(5f, 5f);
        
        public float HoverScale => hoverScale;
        public float HoverDuration => hoverDuration;
        public Color GlowColor => glowColor;
        public Vector2 GlowDistance => glowDistance;
        public Vector2 GlowSpread => glowSpread;
        
        #endregion
    }
}