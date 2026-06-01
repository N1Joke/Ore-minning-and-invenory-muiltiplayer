using Mirror;
using UnityEngine;
using Gameplay.Inventory.Items;
using Gameplay.Networking;
using Gameplay.World;
using Infrastructure.Data;

namespace Gameplay.Inventory.Strategies
{
    public class PickaxeUseStrategy : IItemUseStrategy
    {
        public ItemType ItemType => ItemType.Pickaxe;

        public bool TryUse(PlayerNetworkBridge player, int slotIndex, ref ItemInstanceState state, IItemDefinitionRegistry registry)
        {
            ItemDefinitionSO def = registry.Get(ItemType.Pickaxe);
            if (def == null || state.Durability == 0) return false;

            if (!player.TryRaycastVein(out Vector3 spawnPos))
                return false;

            if (!player.ServerTrySpendStamina(def.StaminaCost))
                return false;

            GameObject orePrefab = NetworkGameplayContext.OreDropPrefab;
            if (orePrefab != null)
            {
                GameObject ore = Object.Instantiate(orePrefab, spawnPos, Quaternion.identity);
                WorldItemNetworkView view = ore.GetComponent<WorldItemNetworkView>();
                if (view == null)
                {
                    Object.Destroy(ore);
                }
                else
                {
                    view.ServerInitialize(ItemInstanceState.Create(ItemType.Ore, 100));
                    NetworkServer.Spawn(ore);
                }
            }

            byte newDurability = (byte)Mathf.Max(0, state.Durability - 20);
            if (newDurability == 0)
            {
                player.ServerClearSlot(slotIndex);
                return true;
            }

            state.Durability = newDurability;
            player.ServerSetSlot(slotIndex, state);
            player.RpcPlayUseAnimation(ItemType.Pickaxe);
            return true;
        }
    }
}
