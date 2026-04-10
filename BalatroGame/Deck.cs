using BalatroGame;

public class Deck
{
    public List<Card> Cards { get; set; }
    private Random random = new Random();

    public Deck()
    {
        Cards = new List<Card>();
        CreateDeck();
    }

    private void CreateDeck()
    {
        foreach (Suit suit in Enum.GetValues(typeof(Suit)))
        {
            if (suit == Suit.None)
            {
                continue;
            }

            foreach (CardValue value in Enum.GetValues(typeof(CardValue)))
            {
                Cards.Add(new Card(suit, value));
            }
        }
    }
    public void Shuffle()
    {
        for (int i = 0; i < Cards.Count; i++)
        {
            int j = random.Next(i, Cards.Count);

            Card temp = Cards[i];
            Cards[i] = Cards[j];
            Cards[j] = temp;
        }
    }

    public Card Draw()
    {
        if (Cards.Count == 0)
        {
            return null;
        }

        Card topCard = Cards[0];
        Cards.RemoveAt(0);
        return topCard;
    }
    public List<Card> DrawMultiple(int amount)
    {
        List<Card> drawnCards = new List<Card>();

        for (int i = 0; i < amount; i++)
        {
            Card drawnCard = Draw();

            if (drawnCard != null)
            {
                drawnCards.Add(drawnCard);
            }
        }

        return drawnCards;
    }

}