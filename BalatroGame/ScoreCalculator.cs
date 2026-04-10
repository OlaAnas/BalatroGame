using System;
using System.Collections.Generic;
using System.Text;

namespace BalatroGame
{
    public class ScoreCalculator
    {
        public int CalculateScore(List<Card> cards, HandType handType)
        {
            int baseScore = GetBaseScore(handType);
            int cardPoints = 0;
            int bonusPoints = 0;
            double multiplier = 1.0;

            foreach (Card card in cards)
            {
                cardPoints += card.GetScoreValue();
                bonusPoints += card.GetBonusPoints(cards);
                multiplier *= card.GetMultiplier(cards);
            }

            double totalScore = (baseScore + cardPoints + bonusPoints) * multiplier;

            return (int)totalScore;
        }

        private int GetBaseScore(HandType handType)
        {
            switch (handType)
            {
                case HandType.Pair:
                    return 20;
                case HandType.TwoPair:
                    return 40;
                case HandType.ThreeOfAKind:
                    return 60;
                case HandType.Flush:
                    return 80;
                default:
                    return 10;
            }
        }
    }
}
