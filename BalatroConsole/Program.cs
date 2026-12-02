using BalatroConsole;

Deck deck = new Deck();
Hand hand = new Hand();

deck.Shuffle();

// Draw 5 cards
for (int i = 0; i < 5; i++)
{
    Card card = deck.Draw();
    hand.AddCard(card);
}

// Print the player's cards
foreach (Card card in hand.Cards)
{
    Console.WriteLine($"{card.Suit} {card.Rank}");
}

// Print the number of cards
Console.WriteLine($"Deck: {deck.Cards.Count}");
Console.WriteLine($"Hand: {hand.Cards.Count}");

//Pair two cards
PokerChecker pokerChecker = new PokerChecker();
bool hasPair = pokerChecker.HasPair(hand.Cards);
Console.WriteLine($"Pair: {hasPair}");

//Three of a kind
bool hasThree = pokerChecker.HasThreeOfAKind(hand.Cards);
Console.WriteLine($"Three of a Kind: {hasThree}");

//Has four of a kind
bool hasFour = pokerChecker.HasFourOfAKind(hand.Cards);
Console.WriteLine($"Four of a kind: {hasFour}");

//Full House
bool hasFullHouse = pokerChecker.HasFullHouse(hand.Cards);
Console.WriteLine($"Full House: {hasFullHouse}");

Card card1 = new Card(Suit.Hearts, Rank.King);
hand.AddCard(card1);
hand.SelectCard(card1);
List<Card> playedCards = hand.RemoveSelectedCards();
Console.WriteLine($"Cards: {hand.Cards.Count}");
Console.WriteLine($"SelectedCards: {hand.SelectedCards.Count}");
Console.WriteLine($"PlayedCards: {playedCards.Count}");