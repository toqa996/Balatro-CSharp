using BalatroConsole;

namespace TestProject
{
    public class ScoreCalculatorTest
    {
        [Fact]
        public void TestKingPoints()
        {
            ScoreCalculator scoreCalculator1 = new ScoreCalculator();

            Card card1 = new Card(Suit.Spades, Rank.King);

            int points = scoreCalculator1.GetCardPoints(card1);

            Assert.Equal(10, points);

        }

        [Fact]
        public void TestAcePoints()
        {
            ScoreCalculator scoreCalculator2 = new ScoreCalculator();

            Card card1 = new Card(Suit.Hearts, Rank.Ace);

            int points = scoreCalculator2.GetCardPoints(card1);

            Assert.Equal(11, points);

        }
        [Fact]
        public void TestPairFinalScore()
        {
            ScoreCalculator scoreCalculator3 = new ScoreCalculator();

            List<Card> cards = new List<Card>();

            Card card1 = new Card(Suit.Spades, Rank.King);
            Card card2 = new Card(Suit.Diamonds, Rank.King);

            cards.Add(card1);
            cards.Add(card2);

            int finalScore = scoreCalculator3.CalculateFinalScore(cards, "Pair");

            Assert.Equal(60, finalScore);

        }

        [Fact]
        public void TestThreeOfAKindFinalScore()
        {
            ScoreCalculator scoreCalculator3 = new ScoreCalculator();

            List<Card> cards = new List<Card>();

            Card card1 = new Card(Suit.Spades, Rank.Seven);
            Card card2 = new Card(Suit.Diamonds, Rank.Seven);
            Card card3 = new Card(Suit.Hearts, Rank.Seven);

            cards.Add(card1);
            cards.Add(card2);
            cards.Add(card3);

            int finalScore = scoreCalculator3.CalculateFinalScore(cards, "Three of a Kind");

            Assert.Equal(153, finalScore);

        }

        [Fact]
        public void TestHighCardFinalScore()
        {
            ScoreCalculator scoreCalculator3 = new ScoreCalculator();

            List<Card> cards = new List<Card>();

            Card card1 = new Card(Suit.Spades, Rank.Ace);
       
            cards.Add(card1);
    
            int finalScore = scoreCalculator3.CalculateFinalScore(cards, "High Card");

            Assert.Equal(16, finalScore);

        }
    }
}
