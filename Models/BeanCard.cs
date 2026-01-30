
using System;

namespace BohnanzaSharp.Models;

public enum BeanType : ushort
{
    GardenBean = 6,
    RedBean = 8,
    BlackEyedBean = 10,
    SoyBean = 12,
    GreenBean = 14,
    StinkBean = 16,
    ChilliBean = 18,
    BlueBean = 20
}

public class BeanCard(BeanType type)
{
    public BeanType Type { get; } = type;

    public int GetCoinsForSelling(int cardCount)
    {
        // Coin tables based on official Bohnanza beanometer
        // Each array maps: array[cardCount - 1] = coins earned
        int[] coinTable = Type switch
        {
            // Garden Bean (6 total): 2 cards→1 coin, 3 cards→2 coins
            BeanType.GardenBean => [0, 1, 2],

            // Red Bean (8 total): 2→1, 3→2, 4→3, 5→4
            BeanType.RedBean => [0, 1, 2, 3, 4],

            // Black-Eyed Bean (10 total): 2→1, 4→2, 5→3, 6→4
            BeanType.BlackEyedBean => [0, 1, 1, 2, 3, 4, 4, 4, 4, 4],

            // Soy Bean (12 total): 2→1, 4→2, 6→3, 7→4
            BeanType.SoyBean => [0, 1, 1, 2, 2, 3, 4, 4, 4, 4, 4, 4],

            // Green Bean (14 total): 3→1, 5→2, 6→3, 7→4
            BeanType.GreenBean => [0, 0, 1, 1, 2, 3, 4, 4, 4, 4, 4, 4, 4, 4],

            // Stink Bean (16 total): 3→1, 5→2, 7→3, 8→4
            BeanType.StinkBean => [0, 0, 1, 1, 2, 2, 3, 4, 4, 4, 4, 4, 4, 4, 4, 4],

            // Chilli Bean (18 total): 3→1, 6→2, 8→3, 9→4
            BeanType.ChilliBean => [0, 0, 1, 1, 1, 2, 2, 3, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4],

            // Blue Bean (20 total): 4→1, 6→2, 8→3, 10→4
            BeanType.BlueBean => [0, 0, 0, 1, 1, 2, 2, 3, 3, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4],

            _ => throw new ArgumentException($"Unknown bean type: {Type}")
        };

        // Return coin value clamped to max
        if (cardCount <= 0) return 0;
        if (cardCount > coinTable.Length) return coinTable[^1];
        return coinTable[cardCount - 1];

    }

    // Get the bean deck (unshuffled)
    // TODO: Move factory to game state
    // static public List<BeanCard> GetBeanDeck()
    // {
    //     List<BeanCard> beanCards = [];

    //     foreach (BeanType type in Enum.GetValues<BeanType>())
    //     {
    //         // Get the pool count for that type
    //         int beanCount = (ushort)type;

    //         for (int i = 0; i < beanCount; i++)
    //         {
    //             beanCards.Add(new BeanCard(type));
    //         }
    //     }

    //     return beanCards;
    // }
}
