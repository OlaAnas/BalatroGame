using BalatroGame;

public class Card
{
    public Suit Suit { get; set; }
    public CardValue Value { get; set; }

    public Card(Suit suit, CardValue value)
    {
        Suit = suit;
        Value = value;
    }

    public virtual int GetScoreValue()
    {
        if (Value == CardValue.Jack || Value == CardValue.Queen || Value == CardValue.King)
        {
            return 10;
        }
        else if (Value == CardValue.Ace)
        {
            return 11;
        }
        else
        {
            return (int)Value;
        }
    }

    public virtual int GetBonusPoints(List<Card> playedCards)
    {
        return 0;
    }

    public override string ToString()
    {
        return $"{Value} of {Suit}";
    }

    public virtual double GetMultiplier(List<Card> playedCards)
    {
        return 1.0;
    }

    public virtual bool BreaksAfterUse()
    {
        return false;
    }
}
  