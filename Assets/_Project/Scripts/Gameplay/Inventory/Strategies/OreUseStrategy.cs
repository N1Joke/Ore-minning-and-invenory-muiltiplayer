using Gameplay.Inventory.Items;
using Gameplay.Networking;
using Infrastructure.Data;

namespace Gameplay.Inventory.Strategies
{
    public class OreUseStrategy : IItemUseStrategy
    {
        public ItemType ItemType => ItemType.Ore;

        public bool TryUse(PlayerNetworkBridge player, int slotIndex, ref ItemInstanceState state, IItemDefinitionRegistry registry) =>
            false;
    }
}
