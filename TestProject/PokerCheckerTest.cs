using BalatroConsole;

namespace TestProject
{
    public class PokerCheckerTest
    {
        [Fact]
        public void TestPair()
        {
            PokerChecker pokerChecker1 = new PokerChecker();

            List<Card> cards = new List<Card>();

            Card card1 = new Card(Suit.Spades, Rank.King);
            Card card2 = new Card(Suit.Diamonds, Rank.King);
            Card card3 = new Card(Suit.Hearts, Rank.Three);
            Card card4 = new Card(Suit.Clubs, Rank.Seven);
            Card card5 = new Card(Suit.Diamonds, Rank.Nine);

            cards.Add(card1);
            cards.Add(card2);
            cards.Add(card3);
            cards.Add(card4);
            cards.Add(card5);

            string handType = pokerChecker1.GetHandType(cards);

            Assert.Equal("Pair", handType);
        }

        [Fact]
        public void TestThreeOfAKind()
        {
            PokerChecker pokerChecker2 = new PokerChecker();

            List<Card> cards = new List<Card>();

            Card card1 = new Card(Suit.Hearts, Rank.King);
            Card card2 = new Card(Suit.Clubs, Rank.Three);
            Card card3 = new Card(Suit.Hearts, Rank.Seven);
            Card card4 = new Card(Suit.Clubs, Rank.Seven);
            Card card5 = new Card(Suit.Diamonds, Rank.Seven);

            cards.Add(card1);
            cards.Add(card2);
            cards.Add(card3);
            cards.Add(card4);
            cards.Add(card5);

            string handType = pokerChecker2.GetHandType(cards);

            Assert.Equal("Three of a Kind", handType);
        }

        [Fact]
        public void TestHighCard()
        {
            PokerChecker pokerChecker3 = new PokerChecker();

            List<Card> cards = new List<Card>();

            Card card1 = new Card(Suit.Hearts, Rank.Ace);
            Card card2 = new Card(Suit.Clubs, Rank.King);
            Card card3 = new Card(Suit.Hearts, Rank.Nine);
            Card card4 = new Card(Suit.Clubs, Rank.Five);
            Card card5 = new Card(Suit.Diamonds, Rank.Two);

            cards.Add(card1);
            cards.Add(card2);
            cards.Add(card3);
            cards.Add(card4);
            cards.Add(card5);

            string handType = pokerChecker3.GetHandType(cards);

            Assert.Equal("High Card", handType);
        }
    }
}
