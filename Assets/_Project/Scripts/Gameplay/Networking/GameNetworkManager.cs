using Mirror;
using UnityEngine;

namespace Gameplay.Networking
{
    public class GameNetworkManager : NetworkManager
    {
        [Header("Gameplay")]
        [SerializeField] private GameObject _oreDropPrefab;

        public GameObject OreDropPrefab => _oreDropPrefab;

        public override void OnServerAddPlayer(NetworkConnectionToClient conn)
        {
            Transform spawn = GetStartPosition();
            Vector3 pos = spawn != null ? spawn.position : Vector3.zero;
            Quaternion rot = spawn != null ? spawn.rotation : Quaternion.identity;
            GameObject player = Instantiate(playerPrefab, pos, rot);
            NetworkServer.AddPlayerForConnection(conn, player);
        }

        public override void OnStartServer()
        {
            base.OnStartServer();
            FindFirstObjectByType<ServerSceneBootstrap>()?.RunServerBootstrap();
        }

        public void StartHostGame()
        {
            if (!NetworkClient.active && !NetworkServer.active)
                StartHost();
        }

        public void StartClientGame(string address)
        {
            if (NetworkClient.active || NetworkServer.active) return;
            networkAddress = string.IsNullOrWhiteSpace(address) ? "localhost" : address;
            StartClient();
        }

        public void StopGame()
        {
            if (NetworkServer.active && NetworkClient.isConnected)
                StopHost();
            else if (NetworkClient.isConnected)
                StopClient();
            else if (NetworkServer.active)
                StopServer();
        }
    }
}
