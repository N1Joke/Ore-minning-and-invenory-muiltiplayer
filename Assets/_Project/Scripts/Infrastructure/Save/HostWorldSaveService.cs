using System.Collections.Generic;
using System.IO;
using Core;
using Mirror;
using Newtonsoft.Json;
using UnityEngine;
using Gameplay.Inventory.Items;
using Gameplay.Networking;

namespace Infrastructure.Save
{
    [System.Serializable]
    public class WorldItemSnapshot
    {
        public float Px, Py, Pz;
        public float Qx, Qy, Qz, Qw;
        public byte ItemTypeId;
        public byte Durability;
        public byte ExtensionFlags;
        public int CustomData;
    }

    [System.Serializable]
    public class WorldSaveData
    {
        public List<WorldItemSnapshot> Items = new();
    }

    public class HostWorldSaveService : BaseDisposable
    {
        private readonly string _path;

        public HostWorldSaveService()
        {
            _path = Path.Combine(Application.persistentDataPath, "world_save.json");
        }

        public string SavePath => _path;

        public void Save()
        {
            if (!NetworkServer.active) return;

            var data = new WorldSaveData();
            foreach (WorldItemNetworkView item in Object.FindObjectsByType<WorldItemNetworkView>(FindObjectsSortMode.None))
            {
                if (item == null || !item.isServer) continue;
                ItemInstanceState s = item.State;
                if (s.IsEmpty) continue;

                Transform t = item.transform;
                data.Items.Add(new WorldItemSnapshot
                {
                    Px = t.position.x, Py = t.position.y, Pz = t.position.z,
                    Qx = t.rotation.x, Qy = t.rotation.y, Qz = t.rotation.z, Qw = t.rotation.w,
                    ItemTypeId = s.ItemTypeId,
                    Durability = s.Durability,
                    ExtensionFlags = s.ExtensionFlags,
                    CustomData = s.CustomData
                });
            }

            File.WriteAllText(_path, JsonConvert.SerializeObject(data, Formatting.Indented));
            Debug.Log($"[Save] Written {_path} ({data.Items.Count} items)");
        }

        public void Load()
        {
            if (!NetworkServer.active || !File.Exists(_path)) return;

            WorldSaveData data = JsonConvert.DeserializeObject<WorldSaveData>(File.ReadAllText(_path));
            if (data?.Items == null) return;

            foreach (WorldItemNetworkView item in Object.FindObjectsByType<WorldItemNetworkView>(FindObjectsSortMode.None))
            {
                if (item != null && item.isServer)
                    NetworkServer.Destroy(item.gameObject);
            }

            foreach (WorldItemSnapshot snap in data.Items)
            {
                ItemType type = (ItemType)snap.ItemTypeId;
                var def = NetworkGameplayContext.ItemRegistry?.Get(type);
                if (def?.WorldPrefab == null) continue;

                var pos = new Vector3(snap.Px, snap.Py, snap.Pz);
                var rot = new Quaternion(snap.Qx, snap.Qy, snap.Qz, snap.Qw);
                GameObject obj = Object.Instantiate(def.WorldPrefab, pos, rot);
                WorldItemNetworkView view = obj.GetComponent<WorldItemNetworkView>();
                if (view == null)
                {
                    Object.Destroy(obj);
                    continue;
                }

                view.ServerInitialize(new ItemInstanceState
                {
                    ItemTypeId = snap.ItemTypeId,
                    Durability = snap.Durability,
                    ExtensionFlags = snap.ExtensionFlags,
                    CustomData = snap.CustomData
                });
                NetworkServer.Spawn(obj);
            }

            Debug.Log($"[Save] Loaded {data.Items.Count} items");
        }
    }
}
