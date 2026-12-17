using System;
using System.Collections.Generic;
using System.Text;

namespace BalatroConsole
{
    public class PokerChecker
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

        public bool HasFourOfAKind(List<Card> cards)
        {
            bool hasFour = false;
            for(int i = 0; i < cards.Count; i++)
            {
                int count = 0 ;
                for( int j = 0;  j < cards.Count; j++)
                {
                    if (cards[i].Rank == cards[j].Rank)
                        count++;
                }
                if (count == 4)
                {
                    hasFour = true;
                }
            }
            return hasFour;
        }

        public bool HasFullHouse(List<Card> cards)
        {
            bool hasFullHouse = false;
            bool hasThree = false;
            bool hasPair = false; 
            for (int i = 0; i < cards.Count; i++)
            {
                int count = 0;
                for( int j = 0;j < cards.Count; j++)
                {
                    if (cards[i].Rank == cards[j].Rank)
                    {
                        count++; 
                    }
                }
                if(count == 3)
                {
                    hasThree = true;
                }
                if(count == 2)
                {
                    hasPair = true;
                }

            }

            if(hasPair == true && hasThree == true)
            {
                hasFullHouse = true;
            }

            return hasFullHouse;
        }

        public string GetHandType(List<Card> cards)
        {
            if (HasThreeOfAKind(cards) == true)
            {
                return "Three of a Kind";
            } 
            else if(HasPair(cards) == true)
            {
                return "Pair";
            }
            else
            {
                return "High Card";
            }
            
        }

        public List<Card> GetScoringCards(List<Card> cards)
        {
            List<Card> scoringCards = new List<Card>();

            if (cards.Count == 0)
            {
                return scoringCards;
            }
            // Three of a kind
            for(int i = 0; i < cards.Count; i++)
            {
                for(int j = i+1; j< cards.Count; j++)
                {
                    for (int k = j+1; k < cards.Count; k++)
                    {
                        if (cards[i].Rank == cards[j].Rank && cards[j].Rank == cards[k].Rank)
                        {
                            scoringCards.Add(cards[i]);
                            scoringCards.Add(cards[j]);
                            scoringCards.Add(cards[k]);
                            return scoringCards;
                        }
                    }
                }
            }

            //Pair
            for (int i = 0; i < cards.Count; i++)
            {
                for(int j = i+1; j < cards.Count; j++)
                {
                    if (cards[i].Rank == cards[j].Rank)
                    {
                        scoringCards.Add(cards[i]);
                        scoringCards.Add(cards[j]);
                        return scoringCards;
                    }
                }
            }
            //High card
            Card highestCard = cards[0];

            foreach(Card card in cards)
            {
                if (card.Rank > highestCard.Rank)
                {
                    highestCard = card;
                }
            }

            scoringCards.Add(highestCard);

            return scoringCards;
        }
        

    }
}
