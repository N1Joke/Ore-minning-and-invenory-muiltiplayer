using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Gameplay.Networking;
using UI;
using UI.InventoryPresenter;

namespace Infrastructure
{
    public interface ISceneReferences
    {
        Transform WorldTextParent { get; }
        InventoryGridView InventoryGrid { get; }
        InventoryGridView HotbarGrid { get; }
        Slider StaminaSlider { get; }
        TMP_Text StaminaText { get; }
        NetworkLobbyUIView LobbyUi { get; }
        GameNetworkManager NetworkManager { get; }
        Data.ItemDefinitionSO[] ItemDefinitions { get; }
        Data.MovementConfigSO MovementConfig { get; }
        Data.InventoryConfigSO InventoryConfig { get; }
    }
}
