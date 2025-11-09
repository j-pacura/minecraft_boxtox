using UnityEngine;
using BoxtoxCraft.Core;
using BoxtoxCraft.World;

namespace BoxtoxCraft.Player
{
    /// <summary>
    /// Kontroler gracza obsługujący ruch, kamerę i interakcje z blokami.
    /// Zoptymalizowany pod kontrolę dotykową (mobile).
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float walkSpeed = 5f;
        [SerializeField] private float sprintSpeed = 8f;
        [SerializeField] private float jumpForce = 8f;
        [SerializeField] private float gravity = 20f;

        [Header("Camera")]
        [SerializeField] private Camera playerCamera;
        [SerializeField] private float lookSensitivity = 2f;
        [SerializeField] private float maxLookAngle = 80f;

        [Header("Block Interaction")]
        [SerializeField] private float reach = 5f;
        [SerializeField] private float miningSpeed = 1f;
        [SerializeField] private LayerMask blockLayer;

        [Header("Mobile Controls")]
        [SerializeField] private bool useTouchControls = true;
        [SerializeField] private bool useGyroscope = false;

        // Components
        private CharacterController characterController;
        private PlayerInventory inventory;

        // Movement state
        private Vector3 moveDirection;
        private Vector3 velocity;
        private bool isGrounded;
        private bool isSprinting;

        // Camera state
        private float cameraPitch = 0f;
        private float cameraYaw = 0f;

        // Block interaction state
        private RaycastHit currentHitInfo;
        private bool isLookingAtBlock;
        private float miningProgress = 0f;
        private Vector3 lastMinedBlockPos;

        // Mobile input
        private Vector2 moveInput;
        private Vector2 lookInput;
        private bool jumpPressed;

        // References
        private ChunkManager chunkManager;

        /// <summary>
        /// Inicjalizacja
        /// </summary>
        private void Start()
        {
            characterController = GetComponent<CharacterController>();
            inventory = GetComponent<PlayerInventory>();

            // Camera setup
            if (playerCamera == null)
            {
                playerCamera = GetComponentInChildren<Camera>();
            }

            if (playerCamera == null)
            {
                Debug.LogError("Player Camera nie znaleziona!");
            }

            // Lock cursor (tylko na PC)
            if (!useTouchControls)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }

            // Find ChunkManager
            chunkManager = FindObjectOfType<ChunkManager>();

            Debug.Log("PlayerController zainicjalizowany");
        }

        /// <summary>
        /// Update każdej klatki
        /// </summary>
        private void Update()
        {
            // Input handling
            HandleInput();

            // Movement
            HandleMovement();

            // Camera rotation
            HandleCameraRotation();

            // Block interaction
            HandleBlockInteraction();
        }

        /// <summary>
        /// Obsługa inputu (keyboard + touch)
        /// </summary>
        private void HandleInput()
        {
            if (useTouchControls)
            {
                // Mobile touch input (będzie obsługiwany przez UI)
                // Na razie używamy keyboard jako fallback
                moveInput.x = Input.GetAxis("Horizontal");
                moveInput.y = Input.GetAxis("Vertical");

                lookInput.x = Input.GetAxis("Mouse X");
                lookInput.y = Input.GetAxis("Mouse Y");

                jumpPressed = Input.GetButtonDown("Jump");
                isSprinting = Input.GetKey(KeyCode.LeftShift);
            }
            else
            {
                // PC keyboard/mouse input
                moveInput.x = Input.GetAxis("Horizontal");
                moveInput.y = Input.GetAxis("Vertical");

                lookInput.x = Input.GetAxis("Mouse X");
                lookInput.y = Input.GetAxis("Mouse Y");

                jumpPressed = Input.GetButtonDown("Jump");
                isSprinting = Input.GetKey(KeyCode.LeftShift);
            }
        }

        /// <summary>
        /// Obsługa ruchu gracza
        /// </summary>
        private void HandleMovement()
        {
            // Check if grounded
            isGrounded = characterController.isGrounded;

            if (isGrounded && velocity.y < 0)
            {
                velocity.y = -2f; // Small downward force
            }

            // Calculate movement direction
            float speed = isSprinting ? sprintSpeed : walkSpeed;

            Vector3 forward = transform.forward * moveInput.y;
            Vector3 right = transform.right * moveInput.x;

            moveDirection = (forward + right).normalized * speed;

            // Jumping
            if (jumpPressed && isGrounded)
            {
                velocity.y = jumpForce;
            }

            // Gravity
            velocity.y -= gravity * Time.deltaTime;

            // Apply movement
            Vector3 finalMovement = moveDirection * Time.deltaTime;
            finalMovement.y = velocity.y * Time.deltaTime;

            characterController.Move(finalMovement);
        }

        /// <summary>
        /// Obsługa rotacji kamery
        /// </summary>
        private void HandleCameraRotation()
        {
            // Yaw (left/right) - obracamy całego gracza
            cameraYaw += lookInput.x * lookSensitivity;
            transform.rotation = Quaternion.Euler(0, cameraYaw, 0);

            // Pitch (up/down) - obracamy tylko kamerę
            cameraPitch -= lookInput.y * lookSensitivity;
            cameraPitch = Mathf.Clamp(cameraPitch, -maxLookAngle, maxLookAngle);

            if (playerCamera != null)
            {
                playerCamera.transform.localRotation = Quaternion.Euler(cameraPitch, 0, 0);
            }
        }

        /// <summary>
        /// Obsługa interakcji z blokami (mining, placing)
        /// </summary>
        private void HandleBlockInteraction()
        {
            // Raycast od kamery
            Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

            if (Physics.Raycast(ray, out currentHitInfo, reach, blockLayer))
            {
                isLookingAtBlock = true;

                // Mining (Left Mouse / Touch Hold)
                if (Input.GetMouseButton(0))
                {
                    MineBlock();
                }
                else
                {
                    // Reset mining progress
                    miningProgress = 0f;
                    lastMinedBlockPos = Vector3.zero;
                }

                // Placing (Right Mouse / Touch Tap)
                if (Input.GetMouseButtonDown(1))
                {
                    PlaceBlock();
                }
            }
            else
            {
                isLookingAtBlock = false;
                miningProgress = 0f;
            }
        }

        /// <summary>
        /// Kopanie bloku
        /// </summary>
        private void MineBlock()
        {
            if (!isLookingAtBlock || chunkManager == null)
                return;

            Vector3 blockPos = currentHitInfo.point - currentHitInfo.normal * 0.5f;
            blockPos = new Vector3(
                Mathf.Floor(blockPos.x),
                Mathf.Floor(blockPos.y),
                Mathf.Floor(blockPos.z)
            );

            // Sprawdź czy to ten sam blok
            if (lastMinedBlockPos != blockPos)
            {
                miningProgress = 0f;
                lastMinedBlockPos = blockPos;
            }

            // Pobierz typ bloku
            Block block = chunkManager.GetBlockAtPosition(blockPos);

            if (block.type == BlockType.Air || block.type == BlockType.Bedrock)
                return;

            // Pobierz czas kopania
            BlockData blockData = BlockDatabase.Instance.GetBlockData(block.type);
            float miningTime = blockData != null ? blockData.hardness : 1f;

            // Update progress
            miningProgress += Time.deltaTime * miningSpeed;

            // Visual feedback (TODO: crack stages)
            // ...

            // Zniszcz blok
            if (miningProgress >= miningTime)
            {
                // Dodaj do inwentarza
                if (inventory != null && blockData != null)
                {
                    int dropCount = blockData.GetDropCount();
                    inventory.AddItem(blockData.dropType, dropCount);
                }

                // Usuń blok
                chunkManager.SetBlockAtPosition(blockPos, BlockType.Air);

                // Play sound (TODO)
                // ...

                // Reset
                miningProgress = 0f;
                lastMinedBlockPos = Vector3.zero;

                Debug.Log($"Wykopano blok: {block.type} na pozycji {blockPos}");
            }
        }

        /// <summary>
        /// Stawianie bloku
        /// </summary>
        private void PlaceBlock()
        {
            if (!isLookingAtBlock || chunkManager == null || inventory == null)
                return;

            // Oblicz pozycję nowego bloku (po stronie hitowanej)
            Vector3 blockPos = currentHitInfo.point + currentHitInfo.normal * 0.5f;
            blockPos = new Vector3(
                Mathf.Floor(blockPos.x),
                Mathf.Floor(blockPos.y),
                Mathf.Floor(blockPos.z)
            );

            // Sprawdź czy nie koliduje z graczem
            Bounds playerBounds = characterController.bounds;
            Bounds blockBounds = new Bounds(blockPos + Vector3.one * 0.5f, Vector3.one);

            if (playerBounds.Intersects(blockBounds))
            {
                Debug.Log("Nie można postawić bloku - kolizja z graczem");
                return;
            }

            // Pobierz wybrany blok z inwentarza
            BlockType selectedBlock = inventory.GetSelectedBlockType();

            if (selectedBlock == BlockType.Air)
            {
                Debug.Log("Brak bloku w ręce");
                return;
            }

            // Sprawdź czy ma blok w inwentarzu
            if (!inventory.HasItem(selectedBlock))
            {
                Debug.Log("Brak bloków w inwentarzu");
                return;
            }

            // Postaw blok
            chunkManager.SetBlockAtPosition(blockPos, selectedBlock);

            // Usuń z inwentarza
            inventory.RemoveItem(selectedBlock, 1);

            // Play sound (TODO)
            // ...

            Debug.Log($"Postawiono blok: {selectedBlock} na pozycji {blockPos}");
        }

        /// <summary>
        /// Public metody dla mobile UI
        /// </summary>
        public void SetMoveInput(Vector2 input)
        {
            moveInput = input;
        }

        public void SetLookInput(Vector2 input)
        {
            lookInput = input;
        }

        public void SetJump(bool jump)
        {
            jumpPressed = jump;
        }

        public void SetSprint(bool sprint)
        {
            isSprinting = sprint;
        }

        /// <summary>
        /// Gettery
        /// </summary>
        public bool IsGrounded => isGrounded;
        public bool IsSprinting => isSprinting;
        public Vector3 Velocity => velocity;

        /// <summary>
        /// Debug visualization
        /// </summary>
        private void OnDrawGizmos()
        {
            if (playerCamera != null && isLookingAtBlock)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireCube(lastMinedBlockPos + Vector3.one * 0.5f, Vector3.one * 1.02f);
            }
        }
    }
}
