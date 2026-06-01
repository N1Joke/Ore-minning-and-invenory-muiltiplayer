using System;
using UnityEngine;

namespace Gameplay.Player.Movement
{
    [Serializable]
    public struct PlayerInputPacket
    {
        public Vector2 Move;
        public bool Jump;
        public float Yaw;
    }
}
