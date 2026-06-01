using Core.StateMachine;
using UnityEngine;
using VContainer;
using Gameplay.Level;
using Gameplay.Networking;

namespace Infrastructure.States
{
    public class Game_LevelState : IState
    {
        private readonly IGameStateChanger _stateMachine;
        private readonly IObjectResolver _rootResolver;
        private readonly ISceneReferences _sceneReferences;

        private IScopedObjectResolver _levelScope;
        private LevelInstaller _levelInstaller;

        public Game_LevelState(
            IGameStateChanger stateMachine,
            IObjectResolver rootResolver,
            ISceneReferences sceneReferences)
        {
            _stateMachine = stateMachine;
            _rootResolver = rootResolver;
            _sceneReferences = sceneReferences;
        }

        public void Enter()
        {
            Transform worldTextParent = _sceneReferences.WorldTextParent;
            LevelScopeInstaller installer = new(worldTextParent, _sceneReferences);

            _levelScope = _rootResolver.CreateScope(installer.Install);
            _levelInstaller = _levelScope.Resolve<LevelInstaller>();
            NetworkGameplayContext.SetLevel(_levelInstaller);
            _levelInstaller.StartGameplay();

            Debug.Log("[Game_LevelState] Level started.");
        }

        public void Exit()
        {
            NetworkGameplayContext.SetLevel(null);
            _levelScope?.Dispose();
            _levelScope = null;
            _levelInstaller = null;
        }
    }
}
