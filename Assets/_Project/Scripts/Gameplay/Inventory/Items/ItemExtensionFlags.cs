using System;

namespace Gameplay.Inventory.Items
{
    [Flags]
    public enum ItemExtensionFlags : byte
    {
        None = 0,
        DirtyWater = 1 << 0,
        Poisoned = 1 << 1
    }
}
