using System;
using System.Collections.Generic;
using System.Text;

namespace BalatroGame
{
    public class HandEvaluator
    {
        public HandType EvaluateHand(List<Card> cards)
        {
            bool isFlush = IsFlush(cards);

            Dictionary<CardValue, int> valueCounts = GetValueCounts(cards);

            int pairCount = 0;
            bool hasThreeOfAKind = false;

            foreach (var count in valueCounts.Values)
            {
                if (count == 2)
                {
                    pairCount++;
                }
                else if (count == 3)
                {
                    hasThreeOfAKind = true;
                }
            }

            if (isFlush)
            {
                return HandType.Flush;
            }
            else if (hasThreeOfAKind)
            {
                return HandType.ThreeOfAKind;
            }
            else if (pairCount == 2)
            {
                return HandType.TwoPair;
            }
            else if (pairCount == 1)
            {
                return HandType.Pair;
            }
            else
            {
                return HandType.HighCard;
            }
        }

        private bool IsFlush(List<Card> cards)
        {
            Suit? flushSuit = null;

            foreach (Card card in cards)
            {
                if (card is WildCard)
                {
                    continue;
                }

                if (flushSuit == null)
                {
                    flushSuit = card.Suit;
                }
                else if (card.Suit != flushSuit)
                {
                    return false;
                }
            }

            return true;
        }

        private Dictionary<CardValue, int> GetValueCounts(List<Card> cards)
        {
            Dictionary<CardValue, int> counts = new Dictionary<CardValue, int>();

            foreach (Card card in cards)
            {
                if (counts.ContainsKey(card.Value))
                {
                    counts[card.Value]++;
                }
                else
                {
                    counts[card.Value] = 1;
                }
            }

            return counts;
        }
    }
}
