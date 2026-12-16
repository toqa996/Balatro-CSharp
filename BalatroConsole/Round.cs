using System;
using System.Collections.Generic;
using System.Text;

namespace BalatroConsole
{
    internal class Round
    {
        Deck deck;
        public Hand hand = new Hand();
        ScoreCalculator scoreCalculator = new ScoreCalculator();

       public int TotalScore;

        //Constructor
        public Round(Deck deck)
        {
            this.deck = deck;
            TotalScore = 0;
        }

        public void FillHand()
        {
           while(hand.Cards.Count < 8 && deck.Cards.Count > 0)
            {
                Card card = deck.Draw();
                hand.AddCard(card);
            }
            
        }
        public void PlayHand()
        {
            List<Card> playedCards = hand.RemoveSelectedCards();

            PokerChecker pokerChecker1 = new PokerChecker();

            string handType = pokerChecker1.GetHandType(playedCards);

            List<Card> scoringCards = pokerChecker1.GetScoringCards(playedCards);

            int points = scoreCalculator.CalculateFinalScore(scoringCards , handType);

            TotalScore += points;

            FillHand();

        }
    }
}
