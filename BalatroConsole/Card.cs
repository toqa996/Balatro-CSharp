using System;
using System.Collections.Generic;
using System.Text;

namespace BalatroConsole
{
    public class Card
    {
        public Suit Suit;
        public Rank Rank;
        public Card(Suit suit, Rank rank)
        {

            Suit = suit;
            Rank = rank;
        }

        public string GetDisplayName()
        {
            string suitSymbol = "";
            string rankSymbol = "";

            if (Suit == Suit.Hearts) {
                suitSymbol = "♥";
            }
            else if (Suit == Suit.Diamonds)
            {
                suitSymbol = "♦";
            }
            else if (Suit == Suit.Spades)
            {
                suitSymbol = "♠";
            }
            else if (Suit == Suit.Clubs)
            {
                suitSymbol = "♣";
            }

            if(Rank == Rank.Jack)
            {
                rankSymbol = "J";
            }
            else if(Rank == Rank.Queen)
            {
                rankSymbol = "Q";
            }
            else if(Rank == Rank.King)
            {
                rankSymbol = "K";
            }
            else if(Rank == Rank.Ace)
            {
                rankSymbol = "A";
            }
            else {
                rankSymbol = ((int)Rank).ToString();
            }

            return rankSymbol + suitSymbol;



        }


    }
}
