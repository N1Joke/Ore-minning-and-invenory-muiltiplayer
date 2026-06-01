using Core;
using UniRx;
using Gameplay.Inventory.Items;
using Gameplay.Networking;

namespace UI.InventoryPresenter
{
    public class InventoryUiModel : BaseDisposable
    {
        public ReactiveProperty<float> Stamina { get; } = new(100f);
        public ReactiveCollection<ItemInstanceState> Slots { get; } = new();
        public ReactiveProperty<int> SelectedHotbar { get; } = new();

        public void Bind(PlayerNetworkBridge bridge)
        {
            if (bridge == null) return;

            Stamina.Value = bridge.Stamina;
            SelectedHotbar.Value = bridge.SelectedHotbar;

            bridge.StaminaUpdated += v => Stamina.Value = v;
            bridge.HotbarUpdated += v => SelectedHotbar.Value = v;
            bridge.InventoryUpdated += () => SelectedHotbar.SetValueAndForceNotify(SelectedHotbar.Value);
        }
    }
}
