using UnityEngine;
using VContainer;
using Infrastructure.Data;
using Gameplay.Level;

namespace Gameplay.Networking
{
    public static class NetworkGameplayContext
    {
        public static IObjectResolver RootResolver { get; private set; }
        public static LevelInstaller LevelInstaller { get; private set; }
        public static IItemDefinitionRegistry ItemRegistry { get; private set; }
        public static MovementConfigSO MovementConfig { get; private set; }
        public static InventoryConfigSO InventoryConfig { get; private set; }
        public static GameObject OreDropPrefab { get; private set; }

        public static void SetRoot(IObjectResolver resolver) => RootResolver = resolver;

        public static void SetLevel(LevelInstaller installer) => LevelInstaller = installer;

        public static void Configure(
            IItemDefinitionRegistry registry,
            MovementConfigSO movement,
            InventoryConfigSO inventory,
            GameObject orePrefab)
        {
            ItemRegistry = registry;
            MovementConfig = movement;
            InventoryConfig = inventory;
            OreDropPrefab = orePrefab;
        }
    }
}