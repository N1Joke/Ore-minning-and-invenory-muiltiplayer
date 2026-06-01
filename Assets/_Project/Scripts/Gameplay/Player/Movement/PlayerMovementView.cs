using UnityEngine;

namespace Gameplay.Player.Movement
{
    public class PlayerMovementView : MonoBehaviour
    {
        [SerializeField] private CharacterController _controller;
        [SerializeField] private Transform _cameraHolder;

        public CharacterController Controller => _controller;
        public Transform CameraHolder => _cameraHolder;
    }
}
