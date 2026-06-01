using UnityEngine;
using Infrastructure.Data;

namespace Gameplay.Player.Movement
{
    public class CameraLookView : MonoBehaviour
    {
        [SerializeField] private Transform _cameraHolder;

        private float _pitch;
        private float _yaw;

        public float Yaw => _yaw;
        public float Pitch => _pitch;

        public void ApplyLook(Vector2 lookDelta, MovementConfigSO config)
        {
            if (config == null) return;

            _yaw += lookDelta.x * config.MouseSensitivity;
            _pitch -= lookDelta.y * config.MouseSensitivity;
            _pitch = Mathf.Clamp(_pitch, config.PitchMin, config.PitchMax);

            transform.rotation = Quaternion.Euler(0f, _yaw, 0f);
            if (_cameraHolder != null)
                _cameraHolder.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }

        public void SetYaw(float yaw)
        {
            _yaw = yaw;
            transform.rotation = Quaternion.Euler(0f, _yaw, 0f);
        }
    }
}
