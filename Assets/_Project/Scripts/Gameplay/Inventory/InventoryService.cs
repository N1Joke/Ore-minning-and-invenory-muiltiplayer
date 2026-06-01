using System.Collections.Generic;
using UnityEngine;
using Gameplay.Inventory.Items;
using Infrastructure.Data;

namespace Gameplay.Inventory
{
    public class InventoryService
    {
        private readonly InventoryConfigSO _config;

        public InventoryService(InventoryConfigSO config)
        {
            _config = config;
        }

        public int SlotCount => _config != null ? _config.SlotCount : 16;

        public void EnsureSize(IList<ItemInstanceState> slots)
        {
            while (slots.Count < SlotCount)
                slots.Add(ItemInstanceState.Empty);
        }

        public int FindEmptySlot(IList<ItemInstanceState> slots)
        {
            for (int i = 0; i < slots.Count; i++)
            {
                if (slots[i].IsEmpty)
                    return i;
            }

            if (slots.Count < SlotCount)
                return slots.Count;
            return -1;
        }

        public bool TryAdd(IList<ItemInstanceState> slots, ItemInstanceState item, out int slotIndex)
        {
            slotIndex = FindEmptySlot(slots);
            if (slotIndex < 0) return false;

            if (slotIndex >= slots.Count)
                slots.Add(item);
            else
                slots[slotIndex] = item;
            return true;
        }

        public bool CanPickup(Vector3 playerPos, Vector3 itemPos) =>
            _config != null && Vector3.Distance(playerPos, itemPos) <= _config.PickupRange;
    }
}
