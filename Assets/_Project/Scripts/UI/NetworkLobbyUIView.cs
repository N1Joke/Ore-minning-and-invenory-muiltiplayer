using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Gameplay.Networking;

namespace UI
{
    public class NetworkLobbyUIView : MonoBehaviour
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private TMP_InputField _addressField;
        [SerializeField] private Button _hostButton;
        [SerializeField] private Button _joinButton;
        [SerializeField] private Button _disconnectButton;
        [SerializeField] private GameNetworkManager _networkManager;

        private void Awake()
        {
            _hostButton?.onClick.AddListener(OnHost);
            _joinButton?.onClick.AddListener(OnJoin);
            _disconnectButton?.onClick.AddListener(OnDisconnect);
        }

        private void Update()
        {
            bool connected = Mirror.NetworkClient.active || Mirror.NetworkServer.active;
            if (_panel != null) _panel.SetActive(!connected || Mirror.NetworkServer.active && !Mirror.NetworkClient.active);
        }

        private void OnHost()
        {
            _networkManager?.StartHostGame();
            gameObject.SetActive(false);
        }

        private void OnJoin()
        {
            string addr = _addressField != null ? _addressField.text : "localhost";
            _networkManager?.StartClientGame(addr);
            gameObject.SetActive(false);
        }

        private void OnDisconnect() => _networkManager?.StopGame();
    }
}
