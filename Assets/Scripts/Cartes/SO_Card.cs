using UnityEngine;

[CreateAssetMenu(fileName = "NewCard", menuName = "Cartes/Carte")]
public class CardData : ScriptableObject
{
    #region Card Info
    
    [Header("Informations de la carte")]
    [SerializeField] private string _cardName;
    [SerializeField] private string _attackName;
    [SerializeField] private int _damage;
    [SerializeField] private bool _unlocked;
    
    [Header("Description")]
    [SerializeField] [TextArea(3, 6)] private string _description;
    
    #endregion

    #region Properties
    
    public string CardName => _cardName;
    public string AttackName => _attackName;
    public int Damage => _damage;
    public bool IsUnlocked => _unlocked;
    public string Description => _description;
    
    #endregion
}