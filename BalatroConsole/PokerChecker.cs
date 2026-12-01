using System;
using System.Collections.Generic;
using System.Text;

namespace BalatroConsole
{
     class PokerChecker
    {
        public bool HasPair(List<Card> cards)
        {
            bool hasPair = false;
            for (int i = 0; i < cards.Count; i++)
            {
                for (int j = i + 1; j < cards.Count; j++)
                {
                   if (cards[i].Rank == cards[j].Rank)
                    {
                        hasPair = true;
                    }
                }
            }
            return hasPair;
        }

        public bool HasThreeOfAKind(List<Card> cards)
        {
            bool hasThree = false;
            for (int i = 0; i < cards.Count; i++)
            {
                for (int j = i + 1; j < cards.Count; j++)
                {
                    for(int k = j + 1; k< cards.Count; k++)
                    {
                        if (cards[i].Rank == cards[j].Rank 
                            && cards[j].Rank == cards[k].Rank)
                        {
                            hasThree = true;
                        }
                    }
                }
            }
            return hasThree;
        }
    }
}
