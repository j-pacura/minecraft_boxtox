using UnityEngine;
using BoxtoxCraft.Core;

namespace BoxtoxCraft.World
{
    /// <summary>
    /// Generator świata używający Perlin Noise do proceduralnego generowania terenu.
    /// Obsługuje wiele biomów, jaskinie i struktury.
    /// </summary>
    public class WorldGenerator : MonoBehaviour
    {
        [Header("World Settings")]
        [SerializeField] private int seed = 12345;
        [SerializeField] private int seaLevel = 64;

        [Header("Terrain Generation")]
        [Tooltip("Główna skala terenu - mniejsza = bardziej płaski")]
        [SerializeField] private float terrainScale = 0.01f;

        [Tooltip("Wysokość terenu - większa = wyższe góry")]
        [SerializeField] private float terrainHeight = 64f;

        [Tooltip("Offset dla terenu (dodany do base height)")]
        [SerializeField] private float terrainOffset = 64f;

        [Header("Octaves (Multi-layer Noise)")]
        [SerializeField] private int octaves = 4;
        [SerializeField] private float persistence = 0.5f;
        [SerializeField] private float lacunarity = 2.0f;

        [Header("Biomes")]
        [SerializeField] private float biomeScale = 0.005f;

        [Header("Caves")]
        [SerializeField] private bool generateCaves = true;
        [SerializeField] private float caveScale = 0.05f;
        [SerializeField] private float caveThreshold = 0.5f;

        // Offset seed'u dla różnych noise functions
        private float seedOffsetX;
        private float seedOffsetZ;

        /// <summary>
        /// Inicjalizacja generatora
        /// </summary>
        public void Initialize(int worldSeed)
        {
            seed = worldSeed;

            // Losowe offsety z seed'a dla deterministyczności
            Random.InitState(seed);
            seedOffsetX = Random.Range(-100000f, 100000f);
            seedOffsetZ = Random.Range(-100000f, 100000f);

            Debug.Log($"WorldGenerator zainicjalizowany z seed'em: {seed}");
        }

        /// <summary>
        /// Generuje teren dla danego chunka
        /// </summary>
        public void GenerateChunk(Chunk chunk)
        {
            int chunkWorldX = chunk.coord.x * Chunk.CHUNK_WIDTH;
            int chunkWorldZ = chunk.coord.z * Chunk.CHUNK_DEPTH;

            // Dla każdego bloku w chunku
            for (int x = 0; x < Chunk.CHUNK_WIDTH; x++)
            {
                for (int z = 0; z < Chunk.CHUNK_DEPTH; z++)
                {
                    int worldX = chunkWorldX + x;
                    int worldZ = chunkWorldZ + z;

                    // Wygeneruj wysokość terenu
                    int terrainHeight = GetTerrainHeight(worldX, worldZ);

                    // Określ biom
                    BiomeType biome = GetBiome(worldX, worldZ);

                    // Generuj kolumnę bloków
                    GenerateColumn(chunk, x, z, terrainHeight, biome);
                }
            }
        }

        /// <summary>
        /// Generuje kolumnę bloków w chunku
        /// </summary>
        private void GenerateColumn(Chunk chunk, int x, int z, int height, BiomeType biome)
        {
            for (int y = 0; y < Chunk.CHUNK_HEIGHT; y++)
            {
                BlockType blockType = BlockType.Air;

                // Bedrock na dole
                if (y == 0)
                {
                    blockType = BlockType.Bedrock;
                }
                // Pod powierzchnią
                else if (y < height)
                {
                    // Sprawdź jaskinie
                    if (generateCaves && IsCave(x + chunk.coord.x * Chunk.CHUNK_WIDTH, y, z + chunk.coord.z * Chunk.CHUNK_DEPTH))
                    {
                        blockType = BlockType.Air;
                    }
                    // Głęboko pod ziemią - kamień
                    else if (y < height - 4)
                    {
                        blockType = GetUndergroundBlock(y);
                    }
                    // Powierzchniowa ziemia
                    else if (y < height - 1)
                    {
                        blockType = GetSurfaceBlock(biome, false);
                    }
                    // Najwyższa warstwa - zależy od biomu
                    else
                    {
                        blockType = GetSurfaceBlock(biome, true);
                    }
                }
                // Woda (sea level)
                else if (y < seaLevel)
                {
                    blockType = BlockType.Water;
                }
                // Powietrze
                else
                {
                    blockType = BlockType.Air;
                }

                chunk.SetBlock(x, y, z, blockType);
            }

            // Dodaj roślinność na powierzchni
            if (height >= seaLevel)
            {
                GenerateVegetation(chunk, x, z, height, biome);
            }
        }

        /// <summary>
        /// Oblicza wysokość terenu używając multi-octave Perlin noise
        /// </summary>
        private int GetTerrainHeight(int worldX, int worldZ)
        {
            float height = 0;
            float amplitude = 1;
            float frequency = 1;
            float maxValue = 0; // Do normalizacji

            for (int i = 0; i < octaves; i++)
            {
                float sampleX = (worldX + seedOffsetX) * terrainScale * frequency;
                float sampleZ = (worldZ + seedOffsetZ) * terrainScale * frequency;

                float perlinValue = Mathf.PerlinNoise(sampleX, sampleZ);
                height += perlinValue * amplitude;

                maxValue += amplitude;
                amplitude *= persistence;
                frequency *= lacunarity;
            }

            // Normalizacja do zakresu 0-1
            height /= maxValue;

            // Skalowanie do rzeczywistej wysokości
            int finalHeight = Mathf.FloorToInt(height * terrainHeight + terrainOffset);

            return Mathf.Clamp(finalHeight, 1, Chunk.CHUNK_HEIGHT - 1);
        }

        /// <summary>
        /// Określa biom na podstawie pozycji w świecie
        /// </summary>
        private BiomeType GetBiome(int worldX, int worldZ)
        {
            float sampleX = (worldX + seedOffsetX) * biomeScale;
            float sampleZ = (worldZ + seedOffsetZ) * biomeScale;

            float temperature = Mathf.PerlinNoise(sampleX, sampleZ);
            float humidity = Mathf.PerlinNoise(sampleX + 1000, sampleZ + 1000);

            // Prosta klasyfikacja biomów
            if (temperature < 0.3f)
            {
                return BiomeType.Mountains; // Zimno = góry
            }
            else if (temperature > 0.7f)
            {
                return BiomeType.Desert; // Gorąco = pustynia
            }
            else if (humidity < 0.3f)
            {
                return BiomeType.Plains; // Sucho = równiny
            }
            else if (humidity > 0.7f)
            {
                return BiomeType.Forest; // Wilgotno = las
            }
            else
            {
                return BiomeType.Plains; // Default
            }
        }

        /// <summary>
        /// Sprawdza czy na danej pozycji jest jaskinia
        /// </summary>
        private bool IsCave(int worldX, int worldY, int worldZ)
        {
            // Jaskinie tylko pomiędzy y=5 a y=60
            if (worldY < 5 || worldY > 60)
                return false;

            float sampleX = worldX * caveScale;
            float sampleY = worldY * caveScale;
            float sampleZ = worldZ * caveScale;

            // 3D Perlin noise (symulacja używając 2D)
            float noise1 = Mathf.PerlinNoise(sampleX, sampleY);
            float noise2 = Mathf.PerlinNoise(sampleY, sampleZ);
            float noise3 = Mathf.PerlinNoise(sampleZ, sampleX);

            float caveNoise = (noise1 + noise2 + noise3) / 3f;

            return caveNoise > caveThreshold;
        }

        /// <summary>
        /// Pobiera blok powierzchniowy w zależności od biomu
        /// </summary>
        private BlockType GetSurfaceBlock(BiomeType biome, bool isTop)
        {
            switch (biome)
            {
                case BiomeType.Plains:
                case BiomeType.Forest:
                    return isTop ? BlockType.Grass : BlockType.Dirt;

                case BiomeType.Desert:
                    return BlockType.Sand;

                case BiomeType.Mountains:
                    return BlockType.Stone;

                default:
                    return BlockType.Dirt;
            }
        }

        /// <summary>
        /// Pobiera blok podziemny (rudy etc.)
        /// </summary>
        private BlockType GetUndergroundBlock(int depth)
        {
            // Losowanie rud na podstawie głębokości
            float random = Random.value;

            // Diament - bardzo rzadki, głęboko
            if (depth < 16 && random < 0.001f)
                return BlockType.DiamondOre;

            // Złoto - rzadkie, średnio głęboko
            if (depth < 32 && random < 0.003f)
                return BlockType.GoldOre;

            // Żelazo - częste, średnio głęboko
            if (depth < 64 && random < 0.01f)
                return BlockType.IronOre;

            // Węgiel - bardzo częsty
            if (random < 0.02f)
                return BlockType.CoalOre;

            // Domyślnie - kamień
            return BlockType.Stone;
        }

        /// <summary>
        /// Generuje roślinność na powierzchni
        /// </summary>
        private void GenerateVegetation(Chunk chunk, int x, int z, int height, BiomeType biome)
        {
            float random = Random.value;

            switch (biome)
            {
                case BiomeType.Plains:
                    // Wysoka trawa
                    if (random < 0.3f && height + 1 < Chunk.CHUNK_HEIGHT)
                    {
                        chunk.SetBlock(x, height + 1, z, BlockType.TallGrass);
                    }
                    // Kwiaty
                    else if (random < 0.4f && height + 1 < Chunk.CHUNK_HEIGHT)
                    {
                        chunk.SetBlock(x, height + 1, z, BlockType.Flower);
                    }
                    break;

                case BiomeType.Forest:
                    // TODO: Drzewa (wymaga tree generator)
                    if (random < 0.2f && height + 1 < Chunk.CHUNK_HEIGHT)
                    {
                        chunk.SetBlock(x, height + 1, z, BlockType.TallGrass);
                    }
                    break;

                case BiomeType.Desert:
                    // Kaktus (TODO)
                    break;
            }
        }

        /// <summary>
        /// Pobiera seed generatora
        /// </summary>
        public int GetSeed()
        {
            return seed;
        }
    }

    /// <summary>
    /// Typy biomów w grze
    /// </summary>
    public enum BiomeType
    {
        Plains,     // Równiny - trawa, kwiaty
        Forest,     // Las - drzewa, krzaki
        Desert,     // Pustynia - piasek, kaktusy
        Mountains,  // Góry - kamień, śnieg
        Ocean       // Ocean - woda
    }
}
