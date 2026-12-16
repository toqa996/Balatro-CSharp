using System;
using System.Collections.Generic;
using System.Text;

namespace BalatroConsole
{
    internal class ScoreCalculator
    {
        public int GetCardPoints(Card card)
        {
            if (card.Rank <= Rank.Ten)
            {
                return (int)card.Rank;
            }
            if(card.Rank == Rank.King || card.Rank == Rank.Queen ||
                card.Rank == Rank.Jack)
            {
                return 10;
            }
            if(card.Rank == Rank.Ace)
            {
                return 11;
            }
            return 0;
        }

        public int CalculateTotalPoints(List<Card> cards)
        {
            int totalPoints = 0;
            foreach (Card card in cards)
            {
                totalPoints += GetCardPoints(card);
            }
            return totalPoints;
        }
        public int GetBasePoints(string handtype)
        {
           if (handtype == "High Card")
            {
                return 5;
            }
           else if (handtype == "Pair")
            {
                return 10;
            }
           else if (handtype == "Three of a Kind")
            {
                return 30;
            }
            return 0;
        }

        public int GetMultiplier(string handtype)
        {
            if(handtype == "High Card")
            {
                return 1;
            }
            else if( handtype == "Pair")
            {
                return 2;
            }
            else if(handtype == "Three of a Kind")
            {
                return 3;
            }
            return 1;
        }
        public int CalculateFinalScore(List<Card> cards , string handType)
        {
            int cardPoints = CalculateTotalPoints(cards);
            int basePoints = GetBasePoints(handType);
            int multiplier = GetMultiplier(handType);
            int finalScore = ( cardPoints + basePoints) * multiplier;
            return finalScore;
        }

    }
}
