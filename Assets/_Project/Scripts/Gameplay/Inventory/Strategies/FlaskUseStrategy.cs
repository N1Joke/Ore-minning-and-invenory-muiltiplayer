using UnityEngine;
using Gameplay.Inventory.Items;
using Gameplay.Networking;
using Infrastructure.Data;

namespace Gameplay.Inventory.Strategies
{
    public class FlaskUseStrategy : IItemUseStrategy
    {
        public ItemType ItemType => ItemType.Flask;

        public bool TryUse(PlayerNetworkBridge player, int slotIndex, ref ItemInstanceState state, IItemDefinitionRegistry registry)
        {
            ItemDefinitionSO def = registry.Get(ItemType.Flask);
            if (def == null || state.Durability == 0) return false;

            bool dirty = ((ItemExtensionFlags)state.ExtensionFlags).HasFlag(ItemExtensionFlags.DirtyWater);
            if (dirty)
                player.ServerAddStamina(-def.DirtyWaterDamage);
            else
                player.ServerAddStamina(def.StaminaRecovery);

            byte newDurability = (byte)Mathf.Max(0, state.Durability - 33);
            if (newDurability == 0)
            {
                player.ServerClearSlot(slotIndex);
                return true;
            }

            state.Durability = newDurability;
            player.ServerSetSlot(slotIndex, state);
            player.RpcPlayUseAnimation(ItemType.Flask);
            return true;
        }
    }
}
