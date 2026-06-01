using Core.StateMachine;
using UnityEngine;
using Infrastructure.Data;

namespace Infrastructure.States
{
    public class BootstrapState : IState
    {
        private readonly IGameStateChanger _stateMachine;
        private readonly IItemDefinitionRegistry _itemRegistry;

        public BootstrapState(IGameStateChanger stateMachine, IItemDefinitionRegistry itemRegistry)
        {
            _stateMachine = stateMachine;
            _itemRegistry = itemRegistry;
        }

        public void Enter()
        {
            foreach (ItemDefinitionSO def in _itemRegistry.All)
            {
                if (def == null) continue;
                if (def.WorldPrefab == null)
                    Debug.LogWarning($"[Bootstrap] Item {def.ItemType} missing WorldPrefab.");
            }

            _stateMachine.Enter<Game_LevelState>();
        }

        public void Exit() { }
    }
}
