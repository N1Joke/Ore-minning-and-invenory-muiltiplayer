using System.Collections.Generic;
using Core;

namespace Gameplay.Level
{
    // Main gameplay entry point for the level. Holds strong references to all
    // level controllers/services and disposes them when the level ends.
    public class LevelInstaller : BaseDisposable
    {
        private readonly List<System.IDisposable> _controllers = new();

        public LevelInstaller(           )
        {
            //_controllers.Add(AddDispose(viewProvider));
        }

        public void StartGameplay()
        {
            if (isDisposed) return;
        }

        public void Attach(System.IDisposable controller)
        {
            if (controller == null || isDisposed) return;
            _controllers.Add(AddDispose(controller));
        }
    }
}
