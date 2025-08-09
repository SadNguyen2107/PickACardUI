using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PickACardUI
{
    internal class CardPicker
    {
        private static readonly string[] values = { "2", "3", "4", "5", "6", "7", "8", "9", "10", "Jack", "Queen", "King", "Ace" };
        private static readonly string[] suits = { "Hearts", "Diamonds", "Clubs", "Spades" };

        private static readonly Random random = new();

        private static readonly HashSet<(int valueIndex, int suitIndex)> pickedCards = [];
        public static string[] PickSomeCards(int numberOfCards)
        {
            string[] cards = new string[numberOfCards];

            for (int i = 0; i < cards.Length; i++)
            {
                int randomValueIndex = RandomValueIndex();
                int randomSuitIndex = RandomSuitIndex();

                // Ensure the card has not been picked before
                if (pickedCards.Contains((randomValueIndex, randomSuitIndex)))
                {
                    i--; // Decrement i to retry this iteration
                    continue;
                }

                string randomValue = values[randomValueIndex];
                string randomSuit = suits[randomSuitIndex];
                cards[i] = $"{randomValue} of {randomSuit}";
            }

            return cards;
        }
        private static int RandomValueIndex()
        {
            int index = random.Next(values.Length);

            return index;
        }

        private static int RandomSuitIndex()
        {
            int index = random.Next(suits.Length);

            return index;
        }
    }
}
