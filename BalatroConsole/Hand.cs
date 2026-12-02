using System;
using System.Collections.Generic;
using System.Text;

namespace BalatroConsole
{
    public class Hand
    {
        public List<Card> Cards = new List<Card>();

        // Add a card to the player's hand
        public void AddCard(Card card)
        {

            Cards.Add(card);
        }

        public List<Card> SelectedCards = new List<Card>();

        // Select a card from the player's hand
        public void SelectCard(Card card)
        {
            // for not to select the same card
            if (Cards.Contains(card) && !SelectedCards.Contains(card))
            {
                SelectedCards.Add(card);
            }
        }
        // Remove a card from the selected cards
        public void DeselectCard(Card card)
        {
            SelectedCards.Remove(card);
        }

        // Remove and return the selected cards
        public List<Card> RemoveSelectedCards()
        {
            List<Card> playedCards = new List<Card> ( SelectedCards);
            foreach (Card card in SelectedCards)
            {
                Cards.Remove(card);
            }
            SelectedCards.Clear();
            return playedCards;
        }
    }
}
