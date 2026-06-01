using UnityEngine;
using VContainer;
using UI.InventoryPresenter;

namespace Gameplay.Networking
{
    public class LocalPlayerUiBinder : MonoBehaviour
    {
        private void Update()
        {
            if (!Mirror.NetworkClient.active || Mirror.NetworkClient.localPlayer == null) return;

            PlayerNetworkBridge bridge = Mirror.NetworkClient.localPlayer.GetComponent<PlayerNetworkBridge>();
            if (bridge == null) return;

            if (NetworkGameplayContext.RootResolver == null) return;

            var presenter = NetworkGameplayContext.RootResolver.Resolve<InventoryPresenter>();
            presenter.BindPlayer(bridge);
            enabled = false;
        }
    }
}
