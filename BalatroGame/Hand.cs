using System;
using System.Collections.Generic;
using System.Text;

namespace BalatroGame
{
    public class Hand
        
    {
        public List<Card> Cards { get; set; }

        public Hand()
        {
            Cards = new List<Card>();
        }

        public void AddCard(Card card)
        {
            Cards.Add(card);
        }

        public void ShowHand()
        {
            for (int i = 0; i < Cards.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Cards[i]}");
            }
        }

        public void ClearHand()
        {
            Cards.Clear();
        }

        public List<Card> GetSelectedCards(string input)
        {
            List<Card> selectedCards = new List<Card>();
            HashSet<int> usedIndexes = new HashSet<int>();

            string[] parts = input.Split(',');

            foreach (string part in parts)
            {
                if (int.TryParse(part.Trim(), out int index))
                {
                    if (index >= 1 && index <= Cards.Count && !usedIndexes.Contains(index))
                    {
                        selectedCards.Add(Cards[index - 1]);
                        usedIndexes.Add(index);
                    }
                }
            }

            return selectedCards;
        }
    }
}
