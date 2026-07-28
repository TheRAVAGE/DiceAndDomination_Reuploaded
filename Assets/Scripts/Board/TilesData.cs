using UnityEngine;

namespace Game.Board
{
    [System.Serializable]
    public class TilesData
    {
        [Header("Name Information")]
        public int Number;
        public string TileName;
        public string Description;
        public int RouteNumber;

        [Header("Visual Color")]
        public Color TileColor;
        public string ColorGroup;

        [Header("Price Information")]
        public int BuyingPrice;
        public int SellingPrice;

        [Header("Tile Rent")]
        public int Rent;
        public int RentWithSet;
        public int NumRequiredForSet;

        [Header("Power Up Information")]
        public string PowerupString;
        public PowerUpType Powerup;
        public string EffectOfPowerup;

        [Header("Duration")]
        public float Duration;
        public float DurationWithSet;

    }
}

