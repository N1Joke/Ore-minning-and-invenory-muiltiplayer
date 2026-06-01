using VContainer;
using UnityEngine;
using Infrastructure;

namespace Gameplay.Level
{
    public class LevelScopeInstaller
    {
        private readonly Transform _worldTextParent;

        public LevelScopeInstaller(Transform worldTextParent, ISceneReferences scene)
        {
            _worldTextParent = worldTextParent;
        }

        public void Install(IContainerBuilder builder)
        {
            builder.Register<LevelInstaller>(Lifetime.Scoped);
        }
    }
}
