using Core;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Gameplay.Inventory.Items;
using Gameplay.Networking;
using Infrastructure.Data;

namespace UI.InventoryPresenter
{
    public class InventoryPresenter : BaseDisposable
    {
        public static InventoryPresenter Instance { get; private set; }

        private readonly InventoryUiModel _model;
        private readonly InventoryGridView _gridView;
        private readonly InventoryGridView _hotbarView;
        private readonly Slider _staminaSlider;
        private readonly TMP_Text _staminaText;
        private readonly IItemDefinitionRegistry _registry;
        private PlayerNetworkBridge _bridge;
        private bool _bound;

        public InventoryPresenter(
            InventoryUiModel model,
            InventoryGridView gridView,
            InventoryGridView hotbarView,
            Slider staminaSlider,
            TMP_Text staminaText,
            IItemDefinitionRegistry registry,
            InventoryConfigSO config)
        {
            Instance = this;
            _model = model;
            _gridView = gridView;
            _hotbarView = hotbarView;
            _staminaSlider = staminaSlider;
            _staminaText = staminaText;
            _registry = registry;

            if (config != null)
            {
                _gridView?.BuildGrid(config.SlotCount, config);
                _hotbarView?.BuildGrid(config.HotbarSlotCount, config);
            }

            AddDispose(_model.Stamina.Subscribe(v =>
            {
                if (_staminaSlider != null) _staminaSlider.value = v / 100f;
                if (_staminaText != null) _staminaText.text = $"Stamina: {v:0}";
            }));

            AddDispose(_model.SelectedHotbar.Subscribe(RefreshSelection));
        }

        public void BindPlayer(PlayerNetworkBridge bridge)
        {
            if (_bound || bridge == null) return;
            _bound = true;
            _bridge = bridge;
            _model.Bind(bridge);
            bridge.InventoryUpdated += RefreshAll;
            AddDispose(new DisposeAction(() => bridge.InventoryUpdated -= RefreshAll));
            RefreshAll();
        }

        public void RequestSwap(int a, int b)
        {
            if (_bridge == null || !(_bridge.isLocalPlayer)) return;
            _bridge.CmdSwapSlotsPublic(a, b);
        }

        private void RefreshAll() => RefreshSelection(_model.SelectedHotbar.Value);

        private void RefreshSelection(int hotbar)
        {
            RefreshGrid(_gridView, _bridge);
            RefreshGrid(_hotbarView, _bridge);

            if (_hotbarView != null)
            {
                foreach (InventorySlotView slot in _hotbarView.Slots)
                    slot.SetSelected(slot.SlotIndex == hotbar);
            }
        }

        private void RefreshGrid(InventoryGridView grid, PlayerNetworkBridge bridge)
        {
            if (grid == null || bridge == null) return;
            foreach (InventorySlotView slot in grid.Slots)
            {
                int idx = slot.SlotIndex;
                ItemInstanceState state = idx < bridge.Inventory.Count ? bridge.Inventory[idx] : ItemInstanceState.Empty;
                ItemDefinitionSO def = state.IsEmpty ? null : _registry.Get(state.Type);
                slot.SetItem(state, def);
            }
        }

        protected override void OnDispose()
        {
            if (Instance == this) Instance = null;
        }

        private sealed class DisposeAction : System.IDisposable
        {
            private readonly System.Action _action;
            public DisposeAction(System.Action action) => _action = action;
            public void Dispose() => _action?.Invoke();
        }
    }
}
