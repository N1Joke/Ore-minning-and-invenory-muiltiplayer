using UnityEngine;
using UnityEngine.InputSystem;

namespace Gameplay.Player.Movement
{
    public class PlayerInputReader
    {
        private readonly InputActionAsset _asset;
        private InputAction _move;
        private InputAction _look;
        private InputAction _jump;
        private InputAction _interact;
        private InputAction _attack;
        private InputAction _drop;
        private InputAction[] _hotbar;

        public PlayerInputReader(InputActionAsset asset)
        {
            _asset = asset;
            if (_asset == null) return;

            InputActionMap map = _asset.FindActionMap("Player", true);
            _move = map.FindAction("Move", true);
            _look = map.FindAction("Look", true);
            _jump = map.FindAction("Jump", true);
            _interact = map.FindAction("Interact", true);
            _attack = map.FindAction("Attack", true);
            _drop = map.FindAction("Drop", true);

            _hotbar = new InputAction[8];
            for (int i = 0; i < 8; i++)
            {
                string name = i switch
                {
                    0 => "Previous",
                    1 => "Next",
                    _ => null
                };
                if (i >= 2)
                    _hotbar[i] = null;
            }
        }

        public void Enable()
        {
            _asset?.Enable();
        }

        public void Disable()
        {
            _asset?.Disable();
        }

        public Vector2 Move => _move?.ReadValue<Vector2>() ?? Vector2.zero;
        public Vector2 Look => _look?.ReadValue<Vector2>() ?? Vector2.zero;
        public bool JumpPressed => _jump != null && _jump.WasPressedThisFrame();
        public bool InteractPressed =>
            (_interact != null && _interact.WasPressedThisFrame()) ||
            (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame);

        public bool AttackPressed =>
            (_attack != null && _attack.WasPressedThisFrame()) ||
            (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);
        public bool DropPressed => Keyboard.current != null && Keyboard.current.gKey.wasPressedThisFrame;

        public int HotbarPressedThisFrame()
        {
            if (Keyboard.current == null) return -1;
            if (Keyboard.current.digit1Key.wasPressedThisFrame) return 0;
            if (Keyboard.current.digit2Key.wasPressedThisFrame) return 1;
            if (Keyboard.current.digit3Key.wasPressedThisFrame) return 2;
            if (Keyboard.current.digit4Key.wasPressedThisFrame) return 3;
            if (Keyboard.current.digit5Key.wasPressedThisFrame) return 4;
            if (Keyboard.current.digit6Key.wasPressedThisFrame) return 5;
            if (Keyboard.current.digit7Key.wasPressedThisFrame) return 6;
            if (Keyboard.current.digit8Key.wasPressedThisFrame) return 7;
            return -1;
        }
    }
}
