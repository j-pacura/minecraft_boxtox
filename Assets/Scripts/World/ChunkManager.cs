using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using BoxtoxCraft.Core;

namespace BoxtoxCraft.World
{
    /// <summary>
    /// Zarządza wszystkimi chunkami w świecie.
    /// Ładuje/wyładowuje chunki na podstawie pozycji gracza.
    /// Używa object pooling i async generation dla wydajności.
    /// </summary>
    public class ChunkManager : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private int renderDistance = 8;
        [SerializeField] private int unloadDistance = 10;

        [Header("Performance")]
        [SerializeField] private int maxChunksPerFrame = 2;
        [SerializeField] private bool asyncGeneration = true;

        [Header("Prefabs")]
        [SerializeField] private GameObject chunkPrefab;

        [Header("Materials")]
        [SerializeField] private Material chunkMaterial;

        // References
        private WorldGenerator worldGenerator;

        // Chunk storage
        private Dictionary<ChunkCoord, Chunk> loadedChunks = new Dictionary<ChunkCoord, Chunk>();
        private Queue<ChunkCoord> chunksToGenerate = new Queue<ChunkCoord>();
        private Queue<Chunk> chunkPool = new Queue<Chunk>();

        // Tracking
        private ChunkCoord lastPlayerChunk;
        private bool isInitialized = false;

        public int LoadedChunksCount => loadedChunks.Count;

        /// <summary>
        /// Inicjalizacja ChunkManagera
        /// </summary>
        public void Initialize(WorldGenerator generator, int renderDist)
        {
            worldGenerator = generator;
            renderDistance = renderDist;
            unloadDistance = renderDist + 2;

            // Stwórz chunk prefab jeśli nie ma
            if (chunkPrefab == null)
            {
                chunkPrefab = new GameObject("ChunkPrefab");
                chunkPrefab.AddComponent<MeshFilter>();
                chunkPrefab.AddComponent<MeshRenderer>();
                chunkPrefab.AddComponent<MeshCollider>();
                chunkPrefab.AddComponent<Chunk>();
                chunkPrefab.SetActive(false);
            }

            // Default material jeśli nie przypisany
            if (chunkMaterial == null)
            {
                chunkMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            }

            isInitialized = true;

            // Start coroutine do generowania chunków
            StartCoroutine(ChunkGenerationCoroutine());

            Debug.Log($"ChunkManager zainicjalizowany (render distance: {renderDistance})");
        }

        /// <summary>
        /// Update chunków na podstawie pozycji gracza
        /// </summary>
        public void UpdateChunks(Vector3 playerPosition)
        {
            if (!isInitialized) return;

            ChunkCoord playerChunk = GetChunkCoordFromPosition(playerPosition);

            // Jeśli gracz zmienił chunk
            if (playerChunk != lastPlayerChunk)
            {
                lastPlayerChunk = playerChunk;

                // Załaduj nowe chunki
                LoadChunksAroundPlayer(playerChunk);

                // Wyładuj daleki chunki
                UnloadDistantChunks(playerChunk);
            }
        }

        /// <summary>
        /// Ładuje chunki wokół gracza
        /// </summary>
        private void LoadChunksAroundPlayer(ChunkCoord playerChunk)
        {
            // Spirala od środka (player position) na zewnątrz
            for (int distance = 0; distance <= renderDistance; distance++)
            {
                for (int x = -distance; x <= distance; x++)
                {
                    for (int z = -distance; z <= distance; z++)
                    {
                        // Tylko chunki na krawędzi aktualnego dystansu
                        if (Mathf.Abs(x) != distance && Mathf.Abs(z) != distance)
                            continue;

                        ChunkCoord coord = new ChunkCoord(
                            playerChunk.x + x,
                            playerChunk.z + z
                        );

                        // Jeśli chunk nie jest załadowany
                        if (!loadedChunks.ContainsKey(coord) && !chunksToGenerate.Contains(coord))
                        {
                            chunksToGenerate.Enqueue(coord);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Wyładowuje chunki daleko od gracza
        /// </summary>
        private void UnloadDistantChunks(ChunkCoord playerChunk)
        {
            List<ChunkCoord> chunksToUnload = new List<ChunkCoord>();

            foreach (var kvp in loadedChunks)
            {
                ChunkCoord coord = kvp.Key;
                float distance = Vector2.Distance(
                    new Vector2(coord.x, coord.z),
                    new Vector2(playerChunk.x, playerChunk.z)
                );

                if (distance > unloadDistance)
                {
                    chunksToUnload.Add(coord);
                }
            }

            // Unload chunków
            foreach (var coord in chunksToUnload)
            {
                UnloadChunk(coord);
            }

            if (chunksToUnload.Count > 0)
            {
                Debug.Log($"Wyładowano {chunksToUnload.Count} chunków");
            }
        }

        /// <summary>
        /// Coroutine do generowania chunków asynchronicznie
        /// </summary>
        private IEnumerator ChunkGenerationCoroutine()
        {
            while (true)
            {
                int chunksGenerated = 0;

                while (chunksToGenerate.Count > 0 && chunksGenerated < maxChunksPerFrame)
                {
                    ChunkCoord coord = chunksToGenerate.Dequeue();

                    if (!loadedChunks.ContainsKey(coord))
                    {
                        LoadChunk(coord);
                        chunksGenerated++;
                    }
                }

                yield return null; // Wait for next frame
            }
        }

        /// <summary>
        /// Ładuje pojedynczy chunk
        /// </summary>
        private void LoadChunk(ChunkCoord coord)
        {
            // Pobierz chunk z poola lub stwórz nowy
            Chunk chunk = GetChunkFromPool();
            chunk.Initialize(coord);
            chunk.transform.SetParent(transform);

            // Generuj teren
            worldGenerator.GenerateChunk(chunk);

            // Generuj mesh
            Mesh mesh = ChunkRenderer.GenerateMesh(chunk);
            MeshFilter meshFilter = chunk.GetComponent<MeshFilter>();
            MeshRenderer meshRenderer = chunk.GetComponent<MeshRenderer>();
            MeshCollider meshCollider = chunk.GetComponent<MeshCollider>();

            meshFilter.mesh = mesh;
            meshRenderer.material = chunkMaterial;
            meshCollider.sharedMesh = mesh;

            // Dodaj do loaded chunks
            loadedChunks.Add(coord, chunk);

            chunk.gameObject.SetActive(true);
        }

        /// <summary>
        /// Wyładowuje pojedynczy chunk
        /// </summary>
        private void UnloadChunk(ChunkCoord coord)
        {
            if (loadedChunks.TryGetValue(coord, out Chunk chunk))
            {
                // TODO: Zapisz chunk jeśli został zmodyfikowany
                if (chunk.IsModified)
                {
                    // SaveChunk(chunk);
                }

                // Wyczyść mesh
                chunk.ClearMesh();

                // Zwróć do poola
                ReturnChunkToPool(chunk);

                // Usuń z loaded chunks
                loadedChunks.Remove(coord);
            }
        }

        /// <summary>
        /// Pobiera chunk z object pool'a
        /// </summary>
        private Chunk GetChunkFromPool()
        {
            if (chunkPool.Count > 0)
            {
                return chunkPool.Dequeue();
            }
            else
            {
                GameObject chunkObj = Instantiate(chunkPrefab);
                return chunkObj.GetComponent<Chunk>();
            }
        }

        /// <summary>
        /// Zwraca chunk do object pool'a
        /// </summary>
        private void ReturnChunkToPool(Chunk chunk)
        {
            chunk.gameObject.SetActive(false);
            chunkPool.Enqueue(chunk);
        }

        /// <summary>
        /// Konwertuje pozycję świata na współrzędne chunka
        /// </summary>
        private ChunkCoord GetChunkCoordFromPosition(Vector3 position)
        {
            int chunkX = Mathf.FloorToInt(position.x / Chunk.CHUNK_WIDTH);
            int chunkZ = Mathf.FloorToInt(position.z / Chunk.CHUNK_DEPTH);

            return new ChunkCoord(chunkX, chunkZ);
        }

        /// <summary>
        /// Pobiera chunk na danej pozycji (jeśli załadowany)
        /// </summary>
        public Chunk GetChunk(ChunkCoord coord)
        {
            loadedChunks.TryGetValue(coord, out Chunk chunk);
            return chunk;
        }

        /// <summary>
        /// Pobiera blok z pozycji świata
        /// </summary>
        public Block GetBlockAtPosition(Vector3 worldPosition)
        {
            ChunkCoord chunkCoord = GetChunkCoordFromPosition(worldPosition);
            Chunk chunk = GetChunk(chunkCoord);

            if (chunk != null)
            {
                int localX = Mathf.FloorToInt(worldPosition.x) % Chunk.CHUNK_WIDTH;
                int localY = Mathf.FloorToInt(worldPosition.y);
                int localZ = Mathf.FloorToInt(worldPosition.z) % Chunk.CHUNK_DEPTH;

                if (localX < 0) localX += Chunk.CHUNK_WIDTH;
                if (localZ < 0) localZ += Chunk.CHUNK_DEPTH;

                return chunk.GetBlock(localX, localY, localZ);
            }

            return new Block(BlockType.Air);
        }

        /// <summary>
        /// Ustawia blok na pozycji świata
        /// </summary>
        public void SetBlockAtPosition(Vector3 worldPosition, BlockType blockType)
        {
            ChunkCoord chunkCoord = GetChunkCoordFromPosition(worldPosition);
            Chunk chunk = GetChunk(chunkCoord);

            if (chunk != null)
            {
                int localX = Mathf.FloorToInt(worldPosition.x) % Chunk.CHUNK_WIDTH;
                int localY = Mathf.FloorToInt(worldPosition.y);
                int localZ = Mathf.FloorToInt(worldPosition.z) % Chunk.CHUNK_DEPTH;

                if (localX < 0) localX += Chunk.CHUNK_WIDTH;
                if (localZ < 0) localZ += Chunk.CHUNK_DEPTH;

                chunk.SetBlock(localX, localY, localZ, blockType);

                // Przebuduj mesh chunka
                Mesh newMesh = ChunkRenderer.GenerateMesh(chunk);
                chunk.GetComponent<MeshFilter>().mesh = newMesh;
                chunk.GetComponent<MeshCollider>().sharedMesh = newMesh;
            }
        }

        /// <summary>
        /// Cleanup przy wyłączaniu
        /// </summary>
        private void OnDestroy()
        {
            StopAllCoroutines();

            // Wyładuj wszystkie chunki
            foreach (var chunk in loadedChunks.Values)
            {
                if (chunk != null)
                {
                    chunk.ClearMesh();
                }
            }

            loadedChunks.Clear();
            chunksToGenerate.Clear();
        }
    }
}
