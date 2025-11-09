using UnityEngine;
using BoxtoxCraft.Core;

namespace BoxtoxCraft.World
{
    /// <summary>
    /// Reprezentuje pojedynczy chunk świata (16x16x256 bloków).
    /// Chunk jest podstawową jednostką generowania i renderowania terenu.
    /// </summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
    public class Chunk : MonoBehaviour
    {
        // Stałe wymiary chunka
        public const int CHUNK_WIDTH = 16;
        public const int CHUNK_HEIGHT = 256;
        public const int CHUNK_DEPTH = 16;

        // Pozycja chunka w świecie (współrzędne chunkowe, nie blokowe)
        public ChunkCoord coord;

        // 3D array bloków [x, y, z]
        private Block[,,] blocks;

        // Komponenty Unity
        private MeshFilter meshFilter;
        private MeshRenderer meshRenderer;
        private MeshCollider meshCollider;

        // Flagi stanu
        private bool isGenerated = false;
        private bool isMeshBuilt = false;
        private bool isModified = false;

        // Referencje do sąsiednich chunków (dla mesh generation)
        public Chunk northChunk;
        public Chunk southChunk;
        public Chunk eastChunk;
        public Chunk westChunk;

        /// <summary>
        /// Inicjalizacja chunka
        /// </summary>
        public void Initialize(ChunkCoord coord)
        {
            this.coord = coord;
            this.name = $"Chunk_{coord.x}_{coord.z}";

            // Inicjalizacja array bloków
            blocks = new Block[CHUNK_WIDTH, CHUNK_HEIGHT, CHUNK_DEPTH];

            // Pobierz komponenty
            meshFilter = GetComponent<MeshFilter>();
            meshRenderer = GetComponent<MeshRenderer>();
            meshCollider = GetComponent<MeshCollider>();

            // Ustaw pozycję w świecie
            transform.position = new Vector3(
                coord.x * CHUNK_WIDTH,
                0,
                coord.z * CHUNK_DEPTH
            );
        }

        /// <summary>
        /// Generuje teren w chunku (wypełnia array bloków)
        /// </summary>
        public void GenerateTerrain()
        {
            // Wypełnij powietrzem
            for (int x = 0; x < CHUNK_WIDTH; x++)
            {
                for (int y = 0; y < CHUNK_HEIGHT; y++)
                {
                    for (int z = 0; z < CHUNK_DEPTH; z++)
                    {
                        blocks[x, y, z] = new Block(BlockType.Air);
                    }
                }
            }

            isGenerated = true;
            // Generowanie terenu będzie w WorldGenerator
        }

        /// <summary>
        /// Ustawia blok na danej pozycji lokalnej w chunku
        /// </summary>
        public void SetBlock(int x, int y, int z, BlockType type)
        {
            if (IsValidPosition(x, y, z))
            {
                blocks[x, y, z] = new Block(type);
                isModified = true;
                isMeshBuilt = false; // Wymaga przebudowania mesha
            }
            else
            {
                Debug.LogWarning($"Próba ustawienia bloku poza chunkiem: ({x}, {y}, {z})");
            }
        }

        /// <summary>
        /// Pobiera blok z danej pozycji lokalnej w chunku
        /// </summary>
        public Block GetBlock(int x, int y, int z)
        {
            if (IsValidPosition(x, y, z))
            {
                return blocks[x, y, z];
            }
            return new Block(BlockType.Air); // Poza chunkiem = air
        }

        /// <summary>
        /// Pobiera typ bloku (shorthand)
        /// </summary>
        public BlockType GetBlockType(int x, int y, int z)
        {
            return GetBlock(x, y, z).type;
        }

        /// <summary>
        /// Sprawdza czy pozycja jest w granicach chunka
        /// </summary>
        public bool IsValidPosition(int x, int y, int z)
        {
            return x >= 0 && x < CHUNK_WIDTH &&
                   y >= 0 && y < CHUNK_HEIGHT &&
                   z >= 0 && z < CHUNK_DEPTH;
        }

        /// <summary>
        /// Buduje mesh dla chunka
        /// </summary>
        public void BuildMesh()
        {
            if (!isGenerated)
            {
                Debug.LogWarning("Próba zbudowania mesha dla niegenerowanego chunka!");
                return;
            }

            // Mesh będzie generowany przez ChunkRenderer
            isMeshBuilt = true;
        }

        /// <summary>
        /// Czyści mesh (przy unload)
        /// </summary>
        public void ClearMesh()
        {
            if (meshFilter.sharedMesh != null)
            {
                Destroy(meshFilter.sharedMesh);
                meshFilter.sharedMesh = null;
            }

            if (meshCollider.sharedMesh != null)
            {
                meshCollider.sharedMesh = null;
            }

            isMeshBuilt = false;
        }

        /// <summary>
        /// Serializuje chunk do zapisu
        /// </summary>
        public ChunkData Serialize()
        {
            ChunkData data = new ChunkData();
            data.coord = coord;
            data.blocks = new byte[CHUNK_WIDTH * CHUNK_HEIGHT * CHUNK_DEPTH];

            int index = 0;
            for (int x = 0; x < CHUNK_WIDTH; x++)
            {
                for (int y = 0; y < CHUNK_HEIGHT; y++)
                {
                    for (int z = 0; z < CHUNK_DEPTH; z++)
                    {
                        data.blocks[index++] = (byte)blocks[x, y, z].type;
                    }
                }
            }

            return data;
        }

        /// <summary>
        /// Deserializuje chunk z zapisu
        /// </summary>
        public void Deserialize(ChunkData data)
        {
            if (blocks == null)
            {
                blocks = new Block[CHUNK_WIDTH, CHUNK_HEIGHT, CHUNK_DEPTH];
            }

            int index = 0;
            for (int x = 0; x < CHUNK_WIDTH; x++)
            {
                for (int y = 0; y < CHUNK_HEIGHT; y++)
                {
                    for (int z = 0; z < CHUNK_DEPTH; z++)
                    {
                        BlockType type = (BlockType)data.blocks[index++];
                        blocks[x, y, z] = new Block(type);
                    }
                }
            }

            isGenerated = true;
            isModified = true;
        }

        // Gettery/Settery
        public bool IsGenerated => isGenerated;
        public bool IsMeshBuilt => isMeshBuilt;
        public bool IsModified => isModified;

        /// <summary>
        /// Cleanup przy zniszczeniu chunka
        /// </summary>
        private void OnDestroy()
        {
            ClearMesh();
        }
    }

    /// <summary>
    /// Struktura współrzędnych chunka
    /// </summary>
    [System.Serializable]
    public struct ChunkCoord
    {
        public int x;
        public int z;

        public ChunkCoord(int x, int z)
        {
            this.x = x;
            this.z = z;
        }

        public override bool Equals(object obj)
        {
            if (obj is ChunkCoord other)
            {
                return x == other.x && z == other.z;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return (x, z).GetHashCode();
        }

        public static bool operator ==(ChunkCoord a, ChunkCoord b)
        {
            return a.x == b.x && a.z == b.z;
        }

        public static bool operator !=(ChunkCoord a, ChunkCoord b)
        {
            return !(a == b);
        }

        public override string ToString()
        {
            return $"({x}, {z})";
        }
    }

    /// <summary>
    /// Dane chunka do serializacji
    /// </summary>
    [System.Serializable]
    public class ChunkData
    {
        public ChunkCoord coord;
        public byte[] blocks; // Compressed block data
    }
}
