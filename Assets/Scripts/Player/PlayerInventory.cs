using UnityEngine;
using System.Collections.Generic;
using BoxtoxCraft.Core;

namespace BoxtoxCraft.Player
{
    /// <summary>
    /// System inwentarza gracza.
    /// Obsługuje hotbar (9 slotów) i główny inwentarz (27 slotów).
    /// </summary>
    public class PlayerInventory : MonoBehaviour
    {
        [Header("Inventory Settings")]
        [SerializeField] private int hotbarSize = 9;
        [SerializeField] private int mainInventorySize = 27;
        [SerializeField] private int maxStackSize = 64;

        [Header("Current Selection")]
        [SerializeField] private int selectedHotbarSlot = 0;

        // Inventory storage
        private ItemStack[] hotbar;
        private ItemStack[] mainInventory;

        // Events (dla UI)
        public System.Action<int> OnHotbarChanged;
        public System.Action OnInventoryChanged;
        public System.Action<int> OnSelectedSlotChanged;

        /// <summary>
        /// Inicjalizacja inwentarza
        /// </summary>
        private void Awake()
        {
            hotbar = new ItemStack[hotbarSize];
            mainInventory = new ItemStack[mainInventorySize];

            // Inicjalizuj puste sloty
            for (int i = 0; i < hotbarSize; i++)
            {
                hotbar[i] = new ItemStack();
            }

            for (int i = 0; i < mainInventorySize; i++)
            {
                mainInventory[i] = new ItemStack();
            }

            // Debug starting items
            AddStartingItems();
        }

        /// <summary>
        /// Dodaje początkowe itemy (do testów)
        /// </summary>
        private void AddStartingItems()
        {
            AddItem(BlockType.Dirt, 64);
            AddItem(BlockType.Stone, 64);
            AddItem(BlockType.OakPlanks, 32);
            AddItem(BlockType.Glass, 16);
        }

        /// <summary>
        /// Update - obsługa scroll wheel dla zmiany slotu
        /// </summary>
        private void Update()
        {
            // Scroll wheel do zmiany slotu
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (scroll != 0)
            {
                int direction = scroll > 0 ? -1 : 1;
                ChangeSelectedSlot(direction);
            }

            // Number keys (1-9) do bezpośredniego wyboru
            for (int i = 0; i < hotbarSize; i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                {
                    SetSelectedSlot(i);
                }
            }
        }

        /// <summary>
        /// Dodaje item do inwentarza
        /// </summary>
        public bool AddItem(BlockType blockType, int count = 1)
        {
            if (blockType == BlockType.Air || count <= 0)
                return false;

            int remaining = count;

            // Najpierw spróbuj dodać do istniejących stacków w hotbarze
            for (int i = 0; i < hotbarSize && remaining > 0; i++)
            {
                if (hotbar[i].blockType == blockType && hotbar[i].count < maxStackSize)
                {
                    int spaceInStack = maxStackSize - hotbar[i].count;
                    int toAdd = Mathf.Min(spaceInStack, remaining);

                    hotbar[i].count += toAdd;
                    remaining -= toAdd;

                    OnHotbarChanged?.Invoke(i);
                }
            }

            // Potem w głównym inwentarzu
            for (int i = 0; i < mainInventorySize && remaining > 0; i++)
            {
                if (mainInventory[i].blockType == blockType && mainInventory[i].count < maxStackSize)
                {
                    int spaceInStack = maxStackSize - mainInventory[i].count;
                    int toAdd = Mathf.Min(spaceInStack, remaining);

                    mainInventory[i].count += toAdd;
                    remaining -= toAdd;

                    OnInventoryChanged?.Invoke();
                }
            }

            // Jeśli nadal coś zostało, stwórz nowe stacki w pustych slotach
            for (int i = 0; i < hotbarSize && remaining > 0; i++)
            {
                if (hotbar[i].IsEmpty)
                {
                    int toAdd = Mathf.Min(maxStackSize, remaining);
                    hotbar[i] = new ItemStack(blockType, toAdd);
                    remaining -= toAdd;

                    OnHotbarChanged?.Invoke(i);
                }
            }

            for (int i = 0; i < mainInventorySize && remaining > 0; i++)
            {
                if (mainInventory[i].IsEmpty)
                {
                    int toAdd = Mathf.Min(maxStackSize, remaining);
                    mainInventory[i] = new ItemStack(blockType, toAdd);
                    remaining -= toAdd;

                    OnInventoryChanged?.Invoke();
                }
            }

            // Jeśli coś zostało - inwentarz pełny
            if (remaining > 0)
            {
                Debug.LogWarning($"Inwentarz pełny! Nie dodano {remaining} x {blockType}");
                return false;
            }

            return true;
        }

        /// <summary>
        /// Usuwa item z inwentarza
        /// </summary>
        public bool RemoveItem(BlockType blockType, int count = 1)
        {
            if (blockType == BlockType.Air || count <= 0)
                return false;

            // Sprawdź czy ma wystarczająco
            if (!HasItem(blockType, count))
                return false;

            int remaining = count;

            // Usuń z hotbara
            for (int i = 0; i < hotbarSize && remaining > 0; i++)
            {
                if (hotbar[i].blockType == blockType)
                {
                    int toRemove = Mathf.Min(hotbar[i].count, remaining);
                    hotbar[i].count -= toRemove;
                    remaining -= toRemove;

                    if (hotbar[i].count <= 0)
                    {
                        hotbar[i] = new ItemStack(); // Wyczyść slot
                    }

                    OnHotbarChanged?.Invoke(i);
                }
            }

            // Usuń z głównego inwentarza
            for (int i = 0; i < mainInventorySize && remaining > 0; i++)
            {
                if (mainInventory[i].blockType == blockType)
                {
                    int toRemove = Mathf.Min(mainInventory[i].count, remaining);
                    mainInventory[i].count -= toRemove;
                    remaining -= toRemove;

                    if (mainInventory[i].count <= 0)
                    {
                        mainInventory[i] = new ItemStack();
                    }

                    OnInventoryChanged?.Invoke();
                }
            }

            return true;
        }

        /// <summary>
        /// Sprawdza czy posiada item
        /// </summary>
        public bool HasItem(BlockType blockType, int count = 1)
        {
            int totalCount = 0;

            // Policz w hotbarze
            for (int i = 0; i < hotbarSize; i++)
            {
                if (hotbar[i].blockType == blockType)
                {
                    totalCount += hotbar[i].count;
                }
            }

            // Policz w głównym inwentarzu
            for (int i = 0; i < mainInventorySize; i++)
            {
                if (mainInventory[i].blockType == blockType)
                {
                    totalCount += mainInventory[i].count;
                }
            }

            return totalCount >= count;
        }

        /// <summary>
        /// Pobiera typ bloku z wybranego slotu hotbara
        /// </summary>
        public BlockType GetSelectedBlockType()
        {
            if (selectedHotbarSlot >= 0 && selectedHotbarSlot < hotbarSize)
            {
                return hotbar[selectedHotbarSlot].blockType;
            }
            return BlockType.Air;
        }

        /// <summary>
        /// Zmienia wybrany slot o delta (-1 lub +1)
        /// </summary>
        public void ChangeSelectedSlot(int delta)
        {
            selectedHotbarSlot += delta;

            // Wrap around
            if (selectedHotbarSlot < 0)
                selectedHotbarSlot = hotbarSize - 1;
            else if (selectedHotbarSlot >= hotbarSize)
                selectedHotbarSlot = 0;

            OnSelectedSlotChanged?.Invoke(selectedHotbarSlot);
        }

        /// <summary>
        /// Ustawia wybrany slot bezpośrednio
        /// </summary>
        public void SetSelectedSlot(int slot)
        {
            if (slot >= 0 && slot < hotbarSize)
            {
                selectedHotbarSlot = slot;
                OnSelectedSlotChanged?.Invoke(selectedHotbarSlot);
            }
        }

        /// <summary>
        /// Pobiera item stack z hotbara
        /// </summary>
        public ItemStack GetHotbarSlot(int index)
        {
            if (index >= 0 && index < hotbarSize)
            {
                return hotbar[index];
            }
            return new ItemStack();
        }

        /// <summary>
        /// Pobiera item stack z głównego inwentarza
        /// </summary>
        public ItemStack GetMainInventorySlot(int index)
        {
            if (index >= 0 && index < mainInventorySize)
            {
                return mainInventory[index];
            }
            return new ItemStack();
        }

        /// <summary>
        /// Pobiera cały hotbar (dla UI)
        /// </summary>
        public ItemStack[] GetHotbar()
        {
            return hotbar;
        }

        /// <summary>
        /// Pobiera cały główny inwentarz (dla UI)
        /// </summary>
        public ItemStack[] GetMainInventory()
        {
            return mainInventory;
        }

        /// <summary>
        /// Gettery
        /// </summary>
        public int SelectedSlot => selectedHotbarSlot;
        public int HotbarSize => hotbarSize;
        public int MainInventorySize => mainInventorySize;
    }

    /// <summary>
    /// Reprezentuje stack itemów w slocie inwentarza
    /// </summary>
    [System.Serializable]
    public class ItemStack
    {
        public BlockType blockType;
        public int count;

        public ItemStack()
        {
            blockType = BlockType.Air;
            count = 0;
        }

        public ItemStack(BlockType type, int count)
        {
            this.blockType = type;
            this.count = Mathf.Max(0, count);
        }

        public bool IsEmpty => blockType == BlockType.Air || count <= 0;

        public override string ToString()
        {
            return IsEmpty ? "Empty" : $"{blockType} x{count}";
        }
    }
}
