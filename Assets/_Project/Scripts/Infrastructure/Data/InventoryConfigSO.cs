using UnityEngine;

namespace Infrastructure.Data
{
    [CreateAssetMenu(fileName = "InventoryConfig", menuName = "ZooWorld/Inventory Config")]
    public class InventoryConfigSO : ScriptableObject
    {
        public int SlotCount = 16;
        public int HotbarSlotCount = 8;
        public float PickupRange = 3f;
        public float DirtyWaterGroundSeconds = 5f;
    }
}
