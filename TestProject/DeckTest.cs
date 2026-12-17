using BalatroConsole;

namespace TestProject
{
    public class DeckTest
    {
        [Fact]
        public void Test52Card()
        {
            Deck deckTest = new Deck();
            Assert.Equal(52, deckTest.Cards.Count);
        }
        [Fact]
        public void test13Card()
        {
            var values = Enum.GetValues(typeof(Rank));
            Assert.Equal(13, values.Length);

        }
        [Fact]
        public void test4Card()
        {
            var values = Enum.GetValues(typeof(Suit));
            Assert.Equal(4, values.Length);

        }
        [Fact]
        public void TestUniqueCards()
        {
            Deck deck1 = new Deck();

            HashSet<String> uniqueCards = new HashSet<String>();

            foreach(Card card in deck1.Cards)
            {
                string cardName = card.Suit + "_" + card.Rank;
                bool isNew = uniqueCards.Add(cardName);
                Assert.True(isNew);

            }

            Assert.Equal(52, uniqueCards.Count);
        }
        [Fact]
        public void TestDrawCards()
        {
            Deck deck2 = new Deck();

            for(int i = 0; i < 5; i++)
            {
                deck2.Draw();

            }
            Assert.Equal(47 , deck2.Cards.Count);
        }

        [Fact]
        public void TestShuffle()
        {
            Deck deck3 = new Deck();

            List<Card> originalCards = new List<Card>(deck3.Cards);

            deck3.Shuffle();
            
            bool orderChanged = false;

            for(int i = 0; i < originalCards.Count; i++)
            {
                if (originalCards[i] != deck3.Cards[i])
                {
                    orderChanged = true;
                    break;
                }
            }

            Assert.True(orderChanged);
        }

    }
}
