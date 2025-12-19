namespace Cartes.Model
{
    public class CardModel
    {
        public string Name { get; private set; }
        public string AtkName { get; private set; }
        public int Damage { get; private set; }
        public string SpriteName { get; private set; }

        public CardModel(string name, string atkName, int damage, string spriteName)
        {
            Name = name;
            AtkName = atkName;
            Damage = damage;
            SpriteName = spriteName;
        }
    }
}