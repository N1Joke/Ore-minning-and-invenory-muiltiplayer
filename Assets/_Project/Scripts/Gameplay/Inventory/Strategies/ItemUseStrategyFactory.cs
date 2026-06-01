using System.Collections.Generic;
using Gameplay.Inventory.Items;

namespace Gameplay.Inventory.Strategies
{
    public class ItemUseStrategyFactory
    {
        private readonly Dictionary<ItemType, IItemUseStrategy> _strategies = new();

        public ItemUseStrategyFactory(IEnumerable<IItemUseStrategy> strategies)
        {
            foreach (IItemUseStrategy s in strategies)
                _strategies[s.ItemType] = s;
        }

        public IItemUseStrategy Get(ItemType type) =>
            _strategies.TryGetValue(type, out IItemUseStrategy s) ? s : null;
    }
}
