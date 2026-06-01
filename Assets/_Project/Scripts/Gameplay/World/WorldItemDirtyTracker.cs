using Mirror;
using Gameplay.Inventory.Items;
using Gameplay.Networking;
using Infrastructure.Data;

namespace Gameplay.World
{
    public class WorldItemDirtyTracker : NetworkBehaviour
    {
        [SyncVar] private double _droppedTime;

        private WorldItemNetworkView _itemView;

        private void Awake()
        {
            _itemView = GetComponent<WorldItemNetworkView>();
        }

        [Server]
        public void MarkDropped()
        {
            _droppedTime = NetworkTime.time;
        }

        private void Update()
        {
            if (!isServer || _itemView == null) return;

            ItemInstanceState state = _itemView.State;
            if (state.IsEmpty || state.Type != ItemType.Flask) return;

            InventoryConfigSO cfg = NetworkGameplayContext.InventoryConfig;
            if (cfg == null) return;

            if (((ItemExtensionFlags)state.ExtensionFlags).HasFlag(ItemExtensionFlags.DirtyWater))
                return;

            // Only flasks that were dropped by a player can become dirty.
            if (_droppedTime <= 0)
                return;

            if (NetworkTime.time - _droppedTime < cfg.DirtyWaterGroundSeconds)
                return;

            state.ExtensionFlags |= (byte)ItemExtensionFlags.DirtyWater;
            _itemView.ServerSetState(state);
        }
    }
}
