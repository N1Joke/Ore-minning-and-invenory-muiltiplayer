using System;

namespace Gameplay.Inventory.Items
{
    [Serializable]
    public struct ItemInstanceState : IEquatable<ItemInstanceState>
    {
        public byte ItemTypeId;
        public byte Durability;
        public byte ExtensionFlags;
        public int CustomData;

        public bool IsEmpty => ItemTypeId == byte.MaxValue;

        public static ItemInstanceState Empty => new() { ItemTypeId = byte.MaxValue };

        public static ItemInstanceState Create(ItemType type, byte durability = 100, ItemExtensionFlags flags = ItemExtensionFlags.None)
        {
            return new ItemInstanceState
            {
                ItemTypeId = (byte)type,
                Durability = durability,
                ExtensionFlags = (byte)flags,
                CustomData = 0
            };
        }

        public ItemType Type => (ItemType)ItemTypeId;

        public bool Equals(ItemInstanceState other) =>
            ItemTypeId == other.ItemTypeId &&
            Durability == other.Durability &&
            ExtensionFlags == other.ExtensionFlags &&
            CustomData == other.CustomData;

        public override bool Equals(object obj) => obj is ItemInstanceState other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(ItemTypeId, Durability, ExtensionFlags, CustomData);
    }
}
