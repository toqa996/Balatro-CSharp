
using BalatroConsole;
Console.OutputEncoding = System.Text.Encoding.UTF8;

// Create and shuffle deck
Deck deck = new Deck();
deck.Shuffle();

// Create round and fill player's hand
Round round = new Round(deck);
round.FillHand();

// Display player's cards
Console.WriteLine("Your cards:");

foreach (Card card in round.hand.Cards)
{
    Console.WriteLine(card.GetDisplayName());
}

// Check poker combinations
PokerChecker pokerChecker = new PokerChecker();

Console.WriteLine($"Pair: {pokerChecker.HasPair(round.hand.Cards)}");
Console.WriteLine($"Three of a Kind: {pokerChecker.HasThreeOfAKind(round.hand.Cards)}");
Console.WriteLine($"Four of a Kind: {pokerChecker.HasFourOfAKind(round.hand.Cards)}");
Console.WriteLine($"Full House: {pokerChecker.HasFullHouse(round.hand.Cards)}");

// Select the first two cards
round.hand.SelectCard(round.hand.Cards[0]);
round.hand.SelectCard(round.hand.Cards[1]);

Console.WriteLine("Selected cards:");

foreach (Card card in round.hand.SelectedCards)
{
    Console.WriteLine(card.GetDisplayName());
}


string handType = pokerChecker.GetHandType(round.hand.SelectedCards);

Console.WriteLine($"Hand Type: {handType}");

// Play selected cards
round.PlayHand();

// Display score and remaining cards
Console.WriteLine($"Total Score: {round.TotalScore}");
Console.WriteLine($"Hand Cards: {round.hand.Cards.Count}");


