using UnityEngine;
using BoxtoxCraft.World;

namespace BoxtoxCraft.Core
{
    /// <summary>
    /// Główny manager gry - Singleton zarządzający wszystkimi systemami.
    /// Pierwszy skrypt który się uruchamia i ostatni który się wyłącza.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        // Singleton instance
        private static GameManager instance;
        public static GameManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindObjectOfType<GameManager>();
                    if (instance == null)
                    {
                        GameObject go = new GameObject("GameManager");
                        instance = go.AddComponent<GameManager>();
                    }
                }
                return instance;
            }
        }

        [Header("Game State")]
        [SerializeField] private GameMode currentGameMode = GameMode.Survival;
        [SerializeField] private bool isPaused = false;

        [Header("World Settings")]
        [SerializeField] private int worldSeed = 12345;
        [SerializeField] private int renderDistance = 8; // Chunki wokół gracza
        [SerializeField] private bool generateStructures = true;

        [Header("Performance Settings")]
        [SerializeField] private int targetFrameRate = 60;
        [SerializeField] private bool vsyncEnabled = true;

        [Header("References")]
        [SerializeField] private WorldGenerator worldGenerator;
        [SerializeField] private ChunkManager chunkManager;
        [SerializeField] private GameObject playerPrefab;

        // Runtime references
        private GameObject playerInstance;
        private float gameTime = 0f;

        // Properties
        public GameMode CurrentGameMode => currentGameMode;
        public bool IsPaused => isPaused;
        public int WorldSeed => worldSeed;
        public int RenderDistance => renderDistance;
        public GameObject Player => playerInstance;

        /// <summary>
        /// Inicjalizacja przy starcie gry
        /// </summary>
        private void Awake()
        {
            // Singleton pattern
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeGame();
        }

        /// <summary>
        /// Inicjalizacja systemów gry
        /// </summary>
        private void InitializeGame()
        {
            Debug.Log("=== Boxtox-Craft - Inicjalizacja ===");

            // Ustawienia wydajności
            Application.targetFrameRate = targetFrameRate;
            QualitySettings.vSyncCount = vsyncEnabled ? 1 : 0;

            // Inicjalizacja BlockDatabase
            BlockDatabase.Instance.Initialize();

            // Znajdź lub stwórz WorldGenerator
            if (worldGenerator == null)
            {
                GameObject worldGenObj = new GameObject("WorldGenerator");
                worldGenObj.transform.SetParent(transform);
                worldGenerator = worldGenObj.AddComponent<WorldGenerator>();
            }
            worldGenerator.Initialize(worldSeed);

            // Znajdź lub stwórz ChunkManager
            if (chunkManager == null)
            {
                GameObject chunkManObj = new GameObject("ChunkManager");
                chunkManObj.transform.SetParent(transform);
                chunkManager = chunkManObj.AddComponent<ChunkManager>();
            }
            chunkManager.Initialize(worldGenerator, renderDistance);

            Debug.Log("=== Inicjalizacja zakończona ===");
        }

        /// <summary>
        /// Rozpoczyna nową grę
        /// </summary>
        public void StartNewGame(GameMode mode = GameMode.Survival)
        {
            Debug.Log($"Rozpoczynanie nowej gry w trybie: {mode}");

            currentGameMode = mode;
            gameTime = 0f;

            // Spawn gracza
            SpawnPlayer();

            // Start generowania świata wokół gracza
            if (chunkManager != null && playerInstance != null)
            {
                chunkManager.UpdateChunks(playerInstance.transform.position);
            }
        }

        /// <summary>
        /// Tworzy gracza w świecie
        /// </summary>
        private void SpawnPlayer()
        {
            if (playerPrefab == null)
            {
                Debug.LogError("Player Prefab nie został przypisany!");
                return;
            }

            // Spawn na wysokości
            Vector3 spawnPosition = new Vector3(0, 100, 0);

            playerInstance = Instantiate(playerPrefab, spawnPosition, Quaternion.identity);
            playerInstance.name = "Player";

            Debug.Log($"Gracz spawn'owany na pozycji: {spawnPosition}");
        }

        /// <summary>
        /// Update każdej klatki
        /// </summary>
        private void Update()
        {
            if (isPaused) return;

            // Update czasu gry
            gameTime += Time.deltaTime;

            // Update chunków wokół gracza
            if (playerInstance != null && chunkManager != null)
            {
                chunkManager.UpdateChunks(playerInstance.transform.position);
            }

            // Input do pauzowania (dla testów)
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }
        }

        /// <summary>
        /// Pauzuje/wznawianie gry
        /// </summary>
        public void TogglePause()
        {
            isPaused = !isPaused;
            Time.timeScale = isPaused ? 0f : 1f;
            Debug.Log(isPaused ? "Gra zapauzowana" : "Gra wznowiona");
        }

        /// <summary>
        /// Zmienia tryb gry
        /// </summary>
        public void SetGameMode(GameMode mode)
        {
            currentGameMode = mode;
            Debug.Log($"Tryb gry zmieniony na: {mode}");

            // TODO: Zmień właściwości gracza (lot, nieśmiertelność etc.)
        }

        /// <summary>
        /// Zapisuje stan gry
        /// </summary>
        public void SaveGame()
        {
            Debug.Log("Zapisywanie gry...");

            // TODO: Implementacja save systemu
            // - Zapisz pozycję gracza
            // - Zapisz inwentarz
            // - Zapisz zmodyfikowane chunki
            // - Zapisz czas gry

            Debug.Log("Gra zapisana!");
        }

        /// <summary>
        /// Wczytuje stan gry
        /// </summary>
        public void LoadGame()
        {
            Debug.Log("Wczytywanie gry...");

            // TODO: Implementacja load systemu

            Debug.Log("Gra wczytana!");
        }

        /// <summary>
        /// Cleanup przy wyłączaniu gry
        /// </summary>
        private void OnApplicationQuit()
        {
            Debug.Log("Zamykanie gry...");

            // Auto-save przed wyjściem
            if (!isPaused)
            {
                SaveGame();
            }
        }

        /// <summary>
        /// Cleanup przy pauzowaniu aplikacji (Android)
        /// </summary>
        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                Debug.Log("Aplikacja zminimalizowana - auto-save");
                SaveGame();
            }
        }

        /// <summary>
        /// Debug info
        /// </summary>
        private void OnGUI()
        {
            if (!Application.isEditor) return;

            GUILayout.BeginArea(new Rect(10, 10, 300, 200));
            GUILayout.Label($"FPS: {1f / Time.deltaTime:F0}");
            GUILayout.Label($"Game Mode: {currentGameMode}");
            GUILayout.Label($"Game Time: {gameTime:F1}s");
            GUILayout.Label($"Loaded Chunks: {(chunkManager != null ? chunkManager.LoadedChunksCount : 0)}");

            if (playerInstance != null)
            {
                Vector3 pos = playerInstance.transform.position;
                GUILayout.Label($"Player Pos: ({pos.x:F1}, {pos.y:F1}, {pos.z:F1})");
            }

            GUILayout.EndArea();
        }
    }

    /// <summary>
    /// Enum trybów gry
    /// </summary>
    public enum GameMode
    {
        Survival,   // Tryb przetrwania - health, hunger, mobs
        Creative    // Tryb kreatywny - lot, nieograniczone zasoby
    }
}
