using Core;
using Tools.Extensions;
using Gameplay.Networking;
using Gameplay.Player.Movement;

namespace Gameplay.Player
{
    public class PlayerGameplayController : BaseDisposable
    {
        private readonly PlayerNetworkBridge _bridge;
        private readonly PlayerInputReader _input;

        public PlayerGameplayController(
            PlayerNetworkBridge bridge,
            PlayerInputReader input,
            CameraLookView cameraLook,
            PlayerMovementView movementView)
        {
            _bridge = bridge;
            _input = input;
        }

        protected override void OnDispose()
        {
            _input?.Disable();
        }
    }
}
