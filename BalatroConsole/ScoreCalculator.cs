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
    }
}
