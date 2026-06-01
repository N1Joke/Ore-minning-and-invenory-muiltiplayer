using Mirror;
using UnityEngine;
using UnityEngine.InputSystem;
using Gameplay.Inventory;
using Gameplay.Inventory.Items;
using Gameplay.Inventory.Strategies;
using Gameplay.Player;
using Gameplay.Player.Movement;
using Gameplay.World;
using Infrastructure.Data;

namespace Gameplay.Networking
{
    public class PlayerNetworkBridge : NetworkBehaviour
    {
        private const float MaxStamina = 100f;

        [Header("References")]
        [SerializeField] private PlayerMovementView _movementView;
        [SerializeField] private CameraLookView _cameraLook;
        [SerializeField] private Camera _playerCamera;
        [SerializeField] private InputActionAsset _inputActions;
        [SerializeField] private Transform _handAnchor;
        [SerializeField] private PlayerAnimationView _animationView;

        [SyncVar(hook = nameof(OnStaminaChanged))]
        private float _stamina = MaxStamina;

        [SyncVar(hook = nameof(OnSelectedHotbarChanged))]
        private int _selectedHotbar;

        [SyncVar(hook = nameof(OnServerPoseChanged))]
        private Vector3 _serverPosition;

        [SyncVar(hook = nameof(OnServerYawChanged))]
        private float _serverYaw;

        public readonly SyncList<ItemInstanceState> Inventory = new();
               
        private MovementKinematicState _moveState;
        private PlayerInputReader _inputReader;
        private InventoryService _inventoryService;
        private ItemUseStrategyFactory _strategyFactory;
        private GameObject _equippedVisual;
        private Vector2 _pendingLook;
        public float Stamina => _stamina;
        public int SelectedHotbar => _selectedHotbar;
        public bool IsLocal => isLocalPlayer;

        public event System.Action<float> StaminaUpdated;
        public event System.Action InventoryUpdated;
        public event System.Action<int> HotbarUpdated;

        private void OnEnable()
        {
            Inventory.Callback += OnInventoryChanged;
        }

        private void OnDisable()
        {
            Inventory.Callback -= OnInventoryChanged;
        }

        public override void OnStartServer()
        {
            base.OnStartServer();
            _inventoryService = new InventoryService(NetworkGameplayContext.InventoryConfig);
            _strategyFactory = new ItemUseStrategyFactory(new IItemUseStrategy[]
            {
                new PickaxeUseStrategy(),
                new FlaskUseStrategy(),
                new OreUseStrategy()
            });

            int slots = NetworkGameplayContext.InventoryConfig != null
                ? NetworkGameplayContext.InventoryConfig.SlotCount
                : 16;
            Inventory.Clear();
            for (int i = 0; i < slots; i++)
                Inventory.Add(ItemInstanceState.Empty);
        }

        public override void OnStartClient()
        {
            base.OnStartClient();
            if (!isLocalPlayer)
            {
                if (_playerCamera != null) 
                    _playerCamera.enabled = false;
            }
        }

        public override void OnStartLocalPlayer()
        {
            base.OnStartLocalPlayer();

            if (_playerCamera != null) _playerCamera.enabled = true;

            _inputReader = new PlayerInputReader(_inputActions);
            _inputReader.Enable();

            var controller = new PlayerGameplayController(this, _inputReader, _cameraLook, _movementView);
            NetworkGameplayContext.LevelInstaller?.Attach(controller);

            Cursor.lockState = CursorLockMode.Locked;
        }

        private void FixedUpdate()
        {
            MovementConfigSO cfg = NetworkGameplayContext.MovementConfig;
            CharacterController cc = _movementView != null ? _movementView.Controller : null;

            if (isLocalPlayer && cfg != null)
            {
                ApplyPendingLook(cfg);

                if (cc != null && _inputReader != null)
                {
                    PlayerInputPacket packet = new()
                    {
                        Move = _inputReader.Move,
                        Jump = _inputReader.JumpPressed,
                        Yaw = _cameraLook != null ? _cameraLook.Yaw : transform.eulerAngles.y
                    };
                    MovementSimulation.Simulate(cc, in packet, cfg, Time.fixedDeltaTime, ref _moveState);
                }
            }
        }

        private void Update()
        {
            if (!isLocalPlayer || _inputReader == null) return;

            _pendingLook += _inputReader.Look;

            if (_inputReader.InteractPressed)
                TryLocalPickup();

            if (_inputReader.AttackPressed)
                CmdUseItem(_selectedHotbar);

            if (_inputReader.DropPressed)
                CmdDropItem(_selectedHotbar, transform.forward);

            int hotbar = _inputReader.HotbarPressedThisFrame();
            if (hotbar >= 0)
                CmdSelectHotbar(hotbar);
        }

        private void LateUpdate()
        {
            if (!isLocalPlayer) return;
            ApplyPendingLook(NetworkGameplayContext.MovementConfig);
        }

        private void ApplyPendingLook(MovementConfigSO cfg)
        {
            if (_cameraLook == null || cfg == null || _pendingLook.sqrMagnitude <= 0.0001f) return;
            _cameraLook.ApplyLook(_pendingLook, cfg);
            _pendingLook = Vector2.zero;
        }
                
        private void OnServerPoseChanged(Vector3 _, Vector3 newPos)
        {
            if (isLocalPlayer) return;
            ApplyRemotePose(newPos, _serverYaw);
        }

        private void OnServerYawChanged(float _, float newYaw)
        {
            if (isLocalPlayer) return;
            ApplyRemotePose(_serverPosition, newYaw);
        }

        private void ApplyRemotePose(Vector3 pos, float yaw)
        {
            CharacterController cc = _movementView != null ? _movementView.Controller : null;
            Transform t = cc != null ? cc.transform : transform;

            if (cc != null)
            {
                cc.enabled = false;
                t.position = pos;
                cc.enabled = true;
            }
            else
            {
                t.position = pos;
            }

            t.rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        private void TryLocalPickup()
        {
            Camera cam = _playerCamera != null ? _playerCamera : Camera.main;
            if (cam == null) return;

            Ray ray = new(cam.transform.position, cam.transform.forward);
            if (!Physics.Raycast(ray, out RaycastHit hit, NetworkGameplayContext.InventoryConfig.PickupRange))
                return;

            WorldItemNetworkView worldItem = hit.collider.GetComponentInParent<WorldItemNetworkView>();
            if (worldItem == null) return;

            NetworkIdentity id = worldItem.GetComponent<NetworkIdentity>();
            if (id == null || id.netId == 0) return;
            if (!NetworkClient.spawned.ContainsKey(id.netId)) return;

            CmdPickUp(id.netId);
        }

        [Command]
        private void CmdPickUp(uint netId)
        {
            if (!NetworkServer.spawned.TryGetValue(netId, out NetworkIdentity identity)) return;
            WorldItemNetworkView worldItem = identity.GetComponent<WorldItemNetworkView>();
            if (worldItem == null) return;

            if (!_inventoryService.CanPickup(transform.position, identity.transform.position))
                return;

            ItemInstanceState state = worldItem.State;
            if (state.IsEmpty) return;

            if (!_inventoryService.TryAdd(Inventory, state, out int slotIndex))
                return;

            int hotbarCount = NetworkGameplayContext.InventoryConfig != null
                ? NetworkGameplayContext.InventoryConfig.HotbarSlotCount
                : 8;
            if (slotIndex < hotbarCount)
                _selectedHotbar = slotIndex;

            NetworkServer.Destroy(identity.gameObject);
        }

        [Command]
        private void CmdDropItem(int slot, Vector3 direction)
        {
            if (slot < 0 || slot >= Inventory.Count) return;
            ItemInstanceState state = Inventory[slot];
            if (state.IsEmpty) return;

            Inventory[slot] = ItemInstanceState.Empty;

            ItemDefinitionSO def = NetworkGameplayContext.ItemRegistry?.Get(state.Type);
            if (def?.WorldPrefab == null) return;

            Vector3 pos = transform.position + transform.forward * 1.2f + Vector3.up * 0.25f;
            GameObject obj = Instantiate(def.WorldPrefab, pos, Quaternion.identity);
            WorldItemNetworkView view = obj.GetComponent<WorldItemNetworkView>();
            if (view != null)
            {
                view.ServerInitialize(state);
                view.ServerOnDropped(direction);
            }

            NetworkServer.Spawn(obj);
        }

        [Command]
        private void CmdUseItem(int slot)
        {
            if (slot < 0 || slot >= Inventory.Count) return;
            ItemInstanceState state = Inventory[slot];
            if (state.IsEmpty) return;

            IItemUseStrategy strategy = _strategyFactory?.Get(state.Type);
            if (strategy == null) return;

            strategy.TryUse(this, slot, ref state, NetworkGameplayContext.ItemRegistry);
        }

        [Command]
        public void CmdSwapSlotsPublic(int a, int b) => CmdSwapSlots(a, b);

        [Command]
        private void CmdSwapSlots(int a, int b)
        {
            if (a < 0 || b < 0 || a >= Inventory.Count || b >= Inventory.Count) return;
            (Inventory[a], Inventory[b]) = (Inventory[b], Inventory[a]);
        }

        [Command]
        private void CmdSelectHotbar(int index)
        {
            if (index < 0 || index >= NetworkGameplayContext.InventoryConfig.HotbarSlotCount) return;
            _selectedHotbar = index;
        }

        [ClientRpc]
        public void RpcPlayUseAnimation(ItemType type)
        {
            _animationView?.PlayUse(type);
        }

        public bool TryRaycastVein(out Vector3 spawnPos)
        {
            spawnPos = transform.position + transform.forward * 1.5f;
            Vector3 origin = transform.position + Vector3.up * 1.2f;
            if (!Physics.Raycast(origin, transform.forward, out RaycastHit hit, 3f))
                return false;

            if (hit.collider.GetComponentInParent<VeinView>() == null)
                return false;

            spawnPos = hit.point + hit.normal * 0.5f;
            return true;
        }

        [Server]
        public bool ServerTrySpendStamina(float cost)
        {
            if (_stamina < cost) return false;
            _stamina -= cost;
            return true;
        }

        [Server]
        public void ServerAddStamina(float amount)
        {
            _stamina = Mathf.Clamp(_stamina + amount, 0f, MaxStamina);
        }

        [Server]
        public void ServerSetSlot(int index, ItemInstanceState state)
        {
            if (index >= 0 && index < Inventory.Count)
                Inventory[index] = state;
        }

        [Server]
        public void ServerClearSlot(int index) => ServerSetSlot(index, ItemInstanceState.Empty);

        private void OnStaminaChanged(float _, float v) => StaminaUpdated?.Invoke(v);
        private void OnSelectedHotbarChanged(int _, int v)
        {
            HotbarUpdated?.Invoke(v);
            RefreshEquippedVisual();
        }

        private void OnInventoryChanged(SyncList<ItemInstanceState>.Operation op, int index, ItemInstanceState oldItem, ItemInstanceState newItem)
        {
            InventoryUpdated?.Invoke();
            if (index == _selectedHotbar)
                RefreshEquippedVisual();
        }

        private void RefreshEquippedVisual()
        {
            if (_handAnchor == null) return;
            if (_equippedVisual != null)
                Destroy(_equippedVisual);

            if (_selectedHotbar < 0 || _selectedHotbar >= Inventory.Count) return;
            ItemInstanceState state = Inventory[_selectedHotbar];
            if (state.IsEmpty) return;

            ItemDefinitionSO def = NetworkGameplayContext.ItemRegistry?.Get(state.Type);
            if (def?.WorldPrefab == null) return;

            GameObject visualPrefab = def.VisualPrefab != null ? def.VisualPrefab : null;
            if (visualPrefab == null) return;

            _equippedVisual = Instantiate(visualPrefab, _handAnchor);
            _equippedVisual.transform.localPosition = Vector3.zero;
            _equippedVisual.transform.localRotation = Quaternion.identity;
            WorldItemNetworkView.StripNetworkComponentsPublic(_equippedVisual);
        }
    }
}
