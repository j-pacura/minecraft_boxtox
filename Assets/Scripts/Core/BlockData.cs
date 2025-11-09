using UnityEngine;

namespace BoxtoxCraft.Core
{
    /// <summary>
    /// ScriptableObject przechowujący właściwości bloków.
    /// Tworzymy jeden asset w Unity dla każdego typu bloku.
    /// </summary>
    [CreateAssetMenu(fileName = "BlockData", menuName = "BoxtoxCraft/Block Data")]
    public class BlockData : ScriptableObject
    {
        [Header("Basic Info")]
        public BlockType blockType;
        public string blockName;

        [Header("Physics")]
        public bool isSolid = true;
        public bool isTransparent = false;
        public bool isLiquid = false;

        [Header("Mining")]
        [Tooltip("Czas potrzebny do zniszczenia bloku (w sekundach)")]
        public float hardness = 1.0f;

        [Tooltip("Czy blok wymaga narzędzia do zniszczenia")]
        public bool requiresTool = false;

        [Tooltip("Minimalny tier narzędzia (0=drewno, 1=kamień, 2=żelazo, 3=diament)")]
        public int minToolTier = 0;

        [Header("Drops")]
        [Tooltip("Co wypada po zniszczeniu bloku")]
        public BlockType dropType;

        [Tooltip("Ile itemów wypada (min-max)")]
        public Vector2Int dropCount = new Vector2Int(1, 1);

        [Header("Textures")]
        [Tooltip("Tekstura dla górnej strony bloku")]
        public Texture2D topTexture;

        [Tooltip("Tekstura dla dolnej strony bloku")]
        public Texture2D bottomTexture;

        [Tooltip("Tekstura dla boków bloku (north, south, east, west)")]
        public Texture2D sideTexture;

        [Header("Audio")]
        public AudioClip breakSound;
        public AudioClip placeSound;
        public AudioClip stepSound;

        [Header("Particles")]
        public GameObject breakParticlesPrefab;

        [Header("Lighting")]
        [Tooltip("Czy blok emituje światło (np. pochodnia)")]
        public bool emitsLight = false;

        [Tooltip("Poziom światła emitowanego przez blok (0-15)")]
        [Range(0, 15)]
        public byte lightEmission = 0;

        /// <summary>
        /// Losuje ilość drop'ów w zakresie min-max
        /// </summary>
        public int GetDropCount()
        {
            return Random.Range(dropCount.x, dropCount.y + 1);
        }

        /// <summary>
        /// Oblicza czas kopania z uwzględnieniem narzędzia
        /// </summary>
        public float GetMiningTime(int toolTier, bool hasCorrectTool)
        {
            float time = hardness;

            // Jeśli wymaga narzędzia ale go nie ma - bardzo długo
            if (requiresTool && !hasCorrectTool)
            {
                time *= 5.0f;
            }

            // Jeśli ma odpowiednie narzędzie - przyspieszenie
            if (hasCorrectTool && toolTier >= minToolTier)
            {
                float speedMultiplier = 1.0f + (toolTier * 0.5f);
                time /= speedMultiplier;
            }

            return Mathf.Max(0.1f, time);
        }
    }
}
