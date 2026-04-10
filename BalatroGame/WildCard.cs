using System;
using System.Collections.Generic;
using System.Text;

namespace BalatroGame
{
    public class WildCard : Card
    {
        public WildCard(CardValue value) : base(Suit.None, value)
        {
        }

        public override string ToString()
        {
            return $"{Value} [WildCard]";
        }
    }
}
