using System;
using System.Collections.Generic;
using System.Text;

namespace BalatroGame
{
    public class ExtraCard : Card
    {
        public int ExtraPointsPerMatch { get; set; }

        public ExtraCard(Suit suit, CardValue value, int extraPointsPerMatch = 2)
            : base(suit, value)
        {
            ExtraPointsPerMatch = extraPointsPerMatch;
        }

        public override int GetBonusPoints(List<Card> playedCards)
        {
            int matchingCards = 0;

            foreach (Card card in playedCards)
            {
                if (card.Value == this.Value)
                {
                    matchingCards++;
                }
            }

            if (matchingCards > 1)
            {
                return matchingCards * ExtraPointsPerMatch;
            }

            return 0;
        }

        public override string ToString()
        {
            return $"{Value} of {Suit} [Extra +{ExtraPointsPerMatch} per match]";
        }
    }
}
