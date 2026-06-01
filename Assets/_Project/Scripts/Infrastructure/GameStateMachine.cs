using System;
using System.Collections.Generic;
using Core.StateMachine;
using VContainer;
using Infrastructure.Data;
using Infrastructure.States;

namespace Infrastructure
{
    public class GameStateMachine : StateMachineBase, IGameStateChanger
    {
        public GameStateMachine(
            IObjectResolver rootResolver,
            ISceneReferences sceneReferences)
        {
            IItemDefinitionRegistry itemRegistry = rootResolver.Resolve<IItemDefinitionRegistry>();

            _states = new Dictionary<Type, IExitableState>
            {
                [typeof(BootstrapState)]      = new BootstrapState(this, itemRegistry),
                [typeof(Game_LevelState)]     = new Game_LevelState(this, rootResolver, sceneReferences),
                [typeof(Game_CleanUpState)]   = new Game_CleanUpState(this),
                [typeof(Game_AppQuit_State)]  = new Game_AppQuit_State(),
            };
        }
    }
}
