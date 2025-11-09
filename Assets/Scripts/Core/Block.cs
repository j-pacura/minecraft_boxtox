using UnityEngine;

namespace BoxtoxCraft.Core
{
    /// <summary>
    /// Podstawowa struktura reprezentująca pojedynczy blok w świecie.
    /// Używamy struct zamiast class dla lepszej wydajności (value type, stack allocation).
    /// </summary>
    [System.Serializable]
    public struct Block
    {
        // Typ bloku (Air, Stone, Grass, etc.)
        public BlockType type;

        // Poziom światła (0-15)
        public byte lightLevel;

        // Konstruktor
        public Block(BlockType type, byte lightLevel = 0)
        {
            this.type = type;
            this.lightLevel = lightLevel;
        }

        // Czy blok jest solidny (nie można przez niego przejść)
        public bool IsSolid()
        {
            return type != BlockType.Air && type != BlockType.Water;
        }

        // Czy blok jest przezroczysty (przepuszcza światło)
        public bool IsTransparent()
        {
            return type == BlockType.Air ||
                   type == BlockType.Water ||
                   type == BlockType.Glass ||
                   type == BlockType.Leaves;
        }
    }

    /// <summary>
    /// Enum wszystkich typów bloków w grze.
    /// Używamy byte (0-255) dla oszczędności pamięci.
    /// </summary>
    public enum BlockType : byte
    {
        Air = 0,            // Powietrze (pusty blok)

        // Naturalne bloki
        Grass = 1,          // Trawa
        Dirt = 2,           // Ziemia
        Stone = 3,          // Kamień
        Sand = 4,           // Piasek
        Gravel = 5,         // Żwir
        Clay = 6,           // Glina

        // Drewno
        OakLog = 10,        // Pień dębowy
        OakPlanks = 11,     // Deski dębowe
        BirchLog = 12,      // Pień brzozowy
        BirchPlanks = 13,   // Deski brzozowe
        SpruceLog = 14,     // Pień świerkowy
        SprucePlanks = 15,  // Deski świerkowe

        // Rudy
        CoalOre = 20,       // Ruda węgla
        IronOre = 21,       // Ruda żelaza
        GoldOre = 22,       // Ruda złota
        DiamondOre = 23,    // Ruda diamentu
        RedstoneOre = 24,   // Ruda redstone

        // Płyny
        Water = 30,         // Woda
        Lava = 31,          // Lawa

        // Dekoracyjne
        Glass = 40,         // Szkło
        Bricks = 41,        // Cegły
        StoneBricks = 42,   // Kamienne cegły
        Wool = 43,          // Wełna

        // Rośliny
        Leaves = 50,        // Liście
        TallGrass = 51,     // Wysoka trawa
        Flower = 52,        // Kwiat

        // Specjalne
        Bedrock = 100,      // Bedrock (niezniszczalny)
        Torch = 101         // Pochodnia
    }
}
