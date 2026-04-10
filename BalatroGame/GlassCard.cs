using System;
using System.Collections.Generic;
using System.Text;

namespace BalatroGame
{
    public class GlassCard : Card
    {
        private static Random random = new Random();

        public GlassCard(Suit suit, CardValue value) : base(suit, value)
        {
        }

        public override double GetMultiplier(List<Card> playedCards)
        {
            return 2.0;
        }

        public override bool BreaksAfterUse()
        {
            return random.Next(0, 100) < 25;
        }

        public override string ToString()
        {
            return $"{Value} of {Suit} [Glass x2]";
        }
    }
}
