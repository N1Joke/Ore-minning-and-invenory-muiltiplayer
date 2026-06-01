using Mirror;
using UnityEngine;
using Gameplay.Inventory.Items;
using Gameplay.World;
using Infrastructure.Data;

namespace Gameplay.Networking
{
    public class WorldItemNetworkView : NetworkBehaviour
    {
        [SyncVar(hook = nameof(OnStateChanged))]
        private ItemInstanceState _state = ItemInstanceState.Empty;

        [SerializeField] private Transform _visualRoot;
        [SerializeField] private Rigidbody _rigidbody;

        public ItemInstanceState State => _state;

        public void ServerInitialize(ItemInstanceState state)
        {
            _state = state;
            ApplyVisual();
        }

        [Server]
        public void ServerSetState(ItemInstanceState state)
        {
            _state = state;
        }

        private void OnStateChanged(ItemInstanceState _, ItemInstanceState newState) => ApplyVisual();

        private void ApplyVisual()
        {
            if (_visualRoot == null) return;

            for (int i = _visualRoot.childCount - 1; i >= 0; i--)
                Object.Destroy(_visualRoot.GetChild(i).gameObject);

            if (_state.IsEmpty) return;

            IItemDefinitionRegistry registry = NetworkGameplayContext.ItemRegistry;
            if (registry == null) return;

            ItemDefinitionSO def = registry.Get(_state.Type);
            if (def == null) return;

            GameObject visualSource = def.VisualPrefab != null ? def.VisualPrefab : null;
            if (visualSource == null) return;

            GameObject visual = Instantiate(visualSource, _visualRoot);
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.identity;

            StripNetworkComponents(visual);
        }

        public static void StripNetworkComponentsPublic(GameObject root) => StripNetworkComponents(root);

        private static void StripNetworkComponents(GameObject root)
        {
            NetworkIdentity[] identities = root.GetComponentsInChildren<NetworkIdentity>(true);
            for (int i = identities.Length - 1; i >= 0; i--)
            {
                NetworkIdentity ni = identities[i];
                if (ni != null && ni.gameObject != root)
                    Object.Destroy(ni.gameObject);
            }

            Collider[] colliders = root.GetComponentsInChildren<Collider>(true);
            for (int i = colliders.Length - 1; i >= 0; i--)
            {
                Collider col = colliders[i];
                if (col != null && col.gameObject != root)
                    Object.Destroy(col);
            }

            Rigidbody[] bodies = root.GetComponentsInChildren<Rigidbody>(true);
            for (int i = bodies.Length - 1; i >= 0; i--)
            {
                Rigidbody rb = bodies[i];
                if (rb != null && rb.gameObject != root)
                    Object.Destroy(rb);
            }
        }

        [Server]
        public void ServerOnDropped(Vector3 direction)
        {
            if (_rigidbody != null)
            {
                _rigidbody.isKinematic = true;
                _rigidbody.linearVelocity = Vector3.zero;
                _rigidbody.angularVelocity = Vector3.zero;
            }

            WorldItemDirtyTracker tracker = GetComponent<WorldItemDirtyTracker>();
            tracker?.MarkDropped();
        }
    }
}
