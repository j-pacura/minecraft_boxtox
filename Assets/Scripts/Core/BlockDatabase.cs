using UnityEngine;
using System.Collections.Generic;

namespace BoxtoxCraft.Core
{
    /// <summary>
    /// Centralna baza danych bloków.
    /// Singleton przechowujący wszystkie BlockData w Dictionary dla szybkiego dostępu.
    /// </summary>
    [CreateAssetMenu(fileName = "BlockDatabase", menuName = "BoxtoxCraft/Block Database")]
    public class BlockDatabase : ScriptableObject
    {
        [Header("Block Data Assets")]
        [Tooltip("Lista wszystkich BlockData w grze")]
        public List<BlockData> blockDataList = new List<BlockData>();

        // Dictionary dla szybkiego dostępu O(1)
        private Dictionary<BlockType, BlockData> blockDataDict;

        // Singleton instance
        private static BlockDatabase instance;
        public static BlockDatabase Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = Resources.Load<BlockDatabase>("BlockDatabase");
                    if (instance == null)
                    {
                        Debug.LogError("BlockDatabase nie znaleziona w Resources! Stwórz asset w folderze Resources/");
                    }
                    else
                    {
                        instance.Initialize();
                    }
                }
                return instance;
            }
        }

        /// <summary>
        /// Inicjalizacja Dictionary przy pierwszym użyciu
        /// </summary>
        public void Initialize()
        {
            if (blockDataDict == null)
            {
                blockDataDict = new Dictionary<BlockType, BlockData>();

                foreach (var blockData in blockDataList)
                {
                    if (blockData != null)
                    {
                        if (!blockDataDict.ContainsKey(blockData.blockType))
                        {
                            blockDataDict.Add(blockData.blockType, blockData);
                        }
                        else
                        {
                            Debug.LogWarning($"Duplikat BlockType: {blockData.blockType} w BlockDatabase!");
                        }
                    }
                }

                Debug.Log($"BlockDatabase zainicjalizowana: {blockDataDict.Count} typów bloków");
            }
        }

        /// <summary>
        /// Pobiera BlockData dla danego typu
        /// </summary>
        public BlockData GetBlockData(BlockType type)
        {
            if (blockDataDict == null)
            {
                Initialize();
            }

            if (blockDataDict.TryGetValue(type, out BlockData data))
            {
                return data;
            }

            Debug.LogWarning($"BlockData nie znaleziona dla typu: {type}");
            return null;
        }

        /// <summary>
        /// Sprawdza czy blok jest solidny
        /// </summary>
        public bool IsSolid(BlockType type)
        {
            var data = GetBlockData(type);
            return data != null && data.isSolid;
        }

        /// <summary>
        /// Sprawdza czy blok jest przezroczysty
        /// </summary>
        public bool IsTransparent(BlockType type)
        {
            if (type == BlockType.Air) return true;

            var data = GetBlockData(type);
            return data != null && data.isTransparent;
        }

        /// <summary>
        /// Sprawdza czy blok emituje światło
        /// </summary>
        public bool EmitsLight(BlockType type)
        {
            var data = GetBlockData(type);
            return data != null && data.emitsLight;
        }

        /// <summary>
        /// Pobiera poziom światła emitowanego przez blok
        /// </summary>
        public byte GetLightEmission(BlockType type)
        {
            var data = GetBlockData(type);
            return data != null ? data.lightEmission : (byte)0;
        }

        /// <summary>
        /// Pobiera teksturę dla danej strony bloku
        /// </summary>
        public Texture2D GetTexture(BlockType type, BlockFace face)
        {
            var data = GetBlockData(type);
            if (data == null) return null;

            switch (face)
            {
                case BlockFace.Top:
                    return data.topTexture;
                case BlockFace.Bottom:
                    return data.bottomTexture;
                default:
                    return data.sideTexture;
            }
        }

#if UNITY_EDITOR
        /// <summary>
        /// Helper do walidacji w Edytorze
        /// </summary>
        private void OnValidate()
        {
            // Sprawdź duplikaty
            HashSet<BlockType> types = new HashSet<BlockType>();
            foreach (var blockData in blockDataList)
            {
                if (blockData != null)
                {
                    if (types.Contains(blockData.blockType))
                    {
                        Debug.LogError($"Duplikat BlockType: {blockData.blockType}!");
                    }
                    else
                    {
                        types.Add(blockData.blockType);
                    }
                }
            }
        }
#endif
    }

    /// <summary>
    /// Enum reprezentujący strony bloku
    /// </summary>
    public enum BlockFace
    {
        Top,
        Bottom,
        North,
        South,
        East,
        West
    }
}
