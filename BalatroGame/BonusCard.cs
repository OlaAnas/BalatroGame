using System;
using System.Collections.Generic;
using System.Text;

namespace BalatroGame
{
    public class BonusCard : Card
    {
        public int BonusPoints { get; set; }

        public BonusCard(Suit suit, CardValue value, int bonusPoints = 10)
            : base(suit, value)
        {
            BonusPoints = bonusPoints;
        }

        public override int GetBonusPoints(List<Card> playedCards)
        {
            return BonusPoints;
        }

        public override string ToString()
        {
            return $"{Value} of {Suit} [Bonus +{BonusPoints}]";
        }
    }
}
