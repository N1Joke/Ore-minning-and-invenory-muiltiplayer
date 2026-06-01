using Mirror;
using UnityEngine;
using VContainer;
using Infrastructure.Save;

namespace Gameplay.Networking
{
    public class SaveLoadInputHandler : MonoBehaviour
    {
        private HostWorldSaveService _saveService;

        private void Start()
        {
            _saveService = NetworkGameplayContext.RootResolver?.Resolve<HostWorldSaveService>();
        }

        private void Update()
        {
            if (!NetworkServer.active || _saveService == null) return;
            if (UnityEngine.InputSystem.Keyboard.current == null) return;

            if (UnityEngine.InputSystem.Keyboard.current.f5Key.wasPressedThisFrame)
                _saveService.Save();
            if (UnityEngine.InputSystem.Keyboard.current.f9Key.wasPressedThisFrame)
                _saveService.Load();
        }
    }
}
