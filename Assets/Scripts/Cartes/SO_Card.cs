using UnityEngine;

[CreateAssetMenu(fileName = "NewCard", menuName = "Cartes/Carte")]
public class CardData : ScriptableObject
{
    [Header("Informations de la carte")]
    [SerializeField] private string _cardName;
    [SerializeField] private string _attackName;
    [SerializeField] private int _damage;
    [SerializeField] private bool _unlocked;

    // Propriétés publiques pour accéder aux données
    public string CardName => _cardName;
    public string AttackName => _attackName;
    public int Damage => _damage;

    public bool IsUnlocked => _unlocked;
}