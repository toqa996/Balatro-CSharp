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
        public void test14Card()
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
    }
}
