using UnityEngine;
using VContainer;
using VContainer.Unity;
using Gameplay.Networking;
using Infrastructure.Data;
using Infrastructure.Save;
using Infrastructure.States;
using UI;
using UI.InventoryPresenter;

namespace Infrastructure
{
    public class RootLifetimeScope : LifetimeScope, ISceneReferences
    {
        [Header("World")]
        [SerializeField] private Transform _worldTextParent;

        [Header("Networking")]
        [SerializeField] private GameNetworkManager _networkManager;

        [Header("UI")]
        [SerializeField] private NetworkLobbyUIView _lobbyUi;
        [SerializeField] private InventoryGridView _inventoryGrid;
        [SerializeField] private InventoryGridView _hotbarGrid;
        [SerializeField] private UnityEngine.UI.Slider _staminaSlider;
        [SerializeField] private TMPro.TMP_Text _staminaText;

        [Header("Config")]
        [SerializeField] private ItemDefinitionSO[] _itemDefinitions;
        [SerializeField] private MovementConfigSO _movementConfig;
        [SerializeField] private InventoryConfigSO _inventoryConfig;

        private GameStateMachine _stateMachine;
        private bool _cleanupRequested;

        public Transform WorldTextParent => _worldTextParent;
        public InventoryGridView InventoryGrid => _inventoryGrid;
        public InventoryGridView HotbarGrid => _hotbarGrid;
        public UnityEngine.UI.Slider StaminaSlider => _staminaSlider;
        public TMPro.TMP_Text StaminaText => _staminaText;
        public NetworkLobbyUIView LobbyUi => _lobbyUi;
        public GameNetworkManager NetworkManager => _networkManager;
        public ItemDefinitionSO[] ItemDefinitions => _itemDefinitions;
        public MovementConfigSO MovementConfig => _movementConfig;
        public InventoryConfigSO InventoryConfig => _inventoryConfig;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<ISceneReferences>(_ => this, Lifetime.Singleton);

            builder.Register<ItemDefinitionRegistry>(Lifetime.Singleton)
                .As<IItemDefinitionRegistry>()
                .AsSelf()
                .WithParameter(_itemDefinitions ?? System.Array.Empty<ItemDefinitionSO>());

            builder.Register<HostWorldSaveService>(Lifetime.Singleton);
            builder.Register<InventoryUiModel>(Lifetime.Singleton);

            builder.Register<InventoryPresenter>(resolver => new InventoryPresenter(
                resolver.Resolve<InventoryUiModel>(),
                _inventoryGrid,
                _hotbarGrid,
                _staminaSlider,
                _staminaText,
                resolver.Resolve<IItemDefinitionRegistry>(),
                _inventoryConfig), Lifetime.Singleton);

            builder.Register<GameStateMachine>(Lifetime.Singleton);
            builder.RegisterEntryPoint<AppBootstrapper>();

            builder.RegisterBuildCallback(resolver =>
            {
                _stateMachine = resolver.Resolve<GameStateMachine>();
                NetworkGameplayContext.SetRoot(resolver);
                NetworkGameplayContext.Configure(
                    resolver.Resolve<IItemDefinitionRegistry>(),
                    _movementConfig,
                    _inventoryConfig,
                    _networkManager != null ? _networkManager.OreDropPrefab : null);
            });
        }

        private void OnApplicationQuit() => RequestCleanup();

        private void RequestCleanup()
        {
            if (_cleanupRequested) return;
            _cleanupRequested = true;
            _stateMachine?.Enter<Game_CleanUpState>();
        }
    }
}
