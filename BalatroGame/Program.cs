namespace BalatroGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool playing = true;

            while (playing)
            {
                PlayRound();

                Console.WriteLine("\nPlay again? (y/n)");
                string answer = Console.ReadLine();

                if (answer.ToLower() != "y")
                {
                    playing = false;
                }
            }

            Console.WriteLine("Thanks for playing!");
        }

        static void PlayRound()
        {
            Deck deck = new Deck();
            deck.Shuffle();

            Hand playerHand = new Hand();

            List<Card> drawnCards = deck.DrawMultiple(5);

            foreach (Card card in drawnCards)
            {
                playerHand.AddCard(card);
            }

            playerHand.AddCard(new ExtraCard(Suit.Spades, CardValue.King));
            playerHand.AddCard(new GlassCard(Suit.Diamonds, CardValue.Queen));
            playerHand.AddCard(new WildCard(CardValue.Two));

            Console.Clear();
            Console.WriteLine("=== BALATRO GAME ===\n");

            Console.WriteLine("Your hand:");
            playerHand.ShowHand();

            Console.WriteLine("\nChoose cards to play (example: 1,3,5):");
            string input = Console.ReadLine();

            List<Card> selectedCards = playerHand.GetSelectedCards(input);

            if (selectedCards.Count == 0)
            {
                Console.WriteLine("\nNo valid cards selected. Please choose numbers between 1 and 5.");
                return;
            }

            ShowSelectedCards(selectedCards);

            HandEvaluator evaluator = new HandEvaluator();
            HandType result = evaluator.EvaluateHand(selectedCards);

            ScoreCalculator scoreCalculator = new ScoreCalculator();
            int score = scoreCalculator.CalculateScore(selectedCards, result);

            Console.WriteLine($"\nHand type: {result}");
            Console.WriteLine($"Score: {score}");

            foreach (Card card in selectedCards)
            {
                if (card is GlassCard)
                {
                    bool glassCardBroke = card.BreaksAfterUse();

                    if (glassCardBroke)
                    {
                        Console.WriteLine("The GlassCard broke after use!");
                    }
                    else
                    {
                        Console.WriteLine("The GlassCard survived.");
                    }
                }
            }
            Console.WriteLine($"\nCards left in deck: {deck.Cards.Count}");


            static void ShowSelectedCards(List<Card> selectedCards)
            {
                Console.WriteLine("\nSelected cards:");

                for (int i = 0; i < selectedCards.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {selectedCards[i]}");
                }
            }
        }
    }
}