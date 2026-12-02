using System;
using System.Collections.Generic;
using System.Text;

namespace BalatroConsole
{
     public class Hand
    {
        public List<Card> Cards = new List<Card> ();

        public void AddCard(Card card)
        {
            // Add a card to the hand 
            Cards.Add(card);
        }

        public List<Card> SelectedCards = new List<Card> ();

        public void SelectCard(Card card)
        {
           // for not to select the same card
            if (Cards.Contains(card) && !SelectedCards.Contains(card))
            {
                SelectedCards.Add(card);
            }
        }

        public void DeselectCard(Card card)
        {
            SelectedCards.Remove(card);
        }


    }
}
