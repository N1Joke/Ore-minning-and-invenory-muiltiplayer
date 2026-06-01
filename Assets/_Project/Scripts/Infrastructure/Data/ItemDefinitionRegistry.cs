using System.Collections.Generic;
using UnityEngine;
using Gameplay.Inventory.Items;

namespace Infrastructure.Data
{
    public interface IItemDefinitionRegistry
    {
        ItemDefinitionSO Get(ItemType type);
        IReadOnlyList<ItemDefinitionSO> All { get; }
    }

    public class ItemDefinitionRegistry : IItemDefinitionRegistry
    {
        private readonly Dictionary<ItemType, ItemDefinitionSO> _byType = new();

        public ItemDefinitionRegistry(ItemDefinitionSO[] definitions)
        {
            if (definitions == null) return;
            foreach (ItemDefinitionSO def in definitions)
            {
                if (def != null)
                    _byType[def.ItemType] = def;
            }
        }

        public IReadOnlyList<ItemDefinitionSO> All => new List<ItemDefinitionSO>(_byType.Values);

        public ItemDefinitionSO Get(ItemType type) =>
            _byType.TryGetValue(type, out ItemDefinitionSO def) ? def : null;
    }
}
