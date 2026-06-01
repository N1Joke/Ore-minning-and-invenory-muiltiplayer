using Gameplay.Inventory.Items;
using Gameplay.Networking;
using Infrastructure.Data;

namespace Gameplay.Inventory.Strategies
{
    public interface IItemUseStrategy
    {
        ItemType ItemType { get; }
        bool TryUse(PlayerNetworkBridge player, int slotIndex, ref ItemInstanceState state, IItemDefinitionRegistry registry);
    }
}
