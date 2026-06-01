using UnityEngine;
using Gameplay.Inventory.Items;

namespace Infrastructure.Data
{
    [CreateAssetMenu(fileName = "ItemDefinition", menuName = "ZooWorld/Item Definition")]
    public class ItemDefinitionSO : ScriptableObject
    {
        public ItemType ItemType;
        public string DisplayName;
        public byte MaxDurability = 100;
        public float StaminaCost;
        public float StaminaRecovery;
        public float DirtyWaterDamage = 15f;
        public GameObject WorldPrefab;
        [Tooltip("Display-only mesh (no NetworkIdentity). Used for world/equipped visuals.")]
        public GameObject VisualPrefab;
        public Sprite Icon;
    }
}
