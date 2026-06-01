using Mirror;
using UnityEngine;
using Gameplay.Inventory.Items;
using Infrastructure.Data;

namespace Gameplay.Networking
{
    public class ServerSceneBootstrap : MonoBehaviour
    {
        [SerializeField] private bool _spawnDefaultItems = true;
        private bool _ran;

        public void RunServerBootstrap()
        {
            if (_ran || !_spawnDefaultItems || !NetworkServer.active) return;
            _ran = true;

            SpawnWorldItem(ItemType.Pickaxe, new Vector3(2f, 0.5f, 2f));
            SpawnWorldItem(ItemType.Flask, new Vector3(-2f, 0.5f, 2f));
            SpawnWorldItem(ItemType.Ore, new Vector3(0f, 0.5f, 4f));
        }

        private static void SpawnWorldItem(ItemType type, Vector3 pos)
        {
            IItemDefinitionRegistry registry = NetworkGameplayContext.ItemRegistry;
            if (registry == null) return;

            ItemDefinitionSO def = registry.Get(type);
            if (def?.WorldPrefab == null) return;

            GameObject obj = Instantiate(def.WorldPrefab, pos, Quaternion.identity);
            WorldItemNetworkView view = obj.GetComponent<WorldItemNetworkView>();
            if (view != null)
            {
                view.ServerInitialize(ItemInstanceState.Create(type, 100));
                NetworkServer.Spawn(obj);
            }
            else
            {
                Destroy(obj);
            }
        }
    }
}
