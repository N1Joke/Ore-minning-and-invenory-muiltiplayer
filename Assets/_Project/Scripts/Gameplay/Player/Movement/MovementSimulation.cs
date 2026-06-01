using UnityEngine;
using Infrastructure.Data;

namespace Gameplay.Player.Movement
{
    public static class MovementSimulation
    {
        public static void Simulate(
            CharacterController controller,
            in PlayerInputPacket input,
            MovementConfigSO config,
            float deltaTime,
            ref MovementKinematicState state)
        {
            if (controller == null || config == null) return;

            Vector3 worldMove = Quaternion.Euler(0f, input.Yaw, 0f) * new Vector3(input.Move.x, 0f, input.Move.y);
            if (worldMove.sqrMagnitude > 1f)
                worldMove.Normalize();

            bool grounded = controller.isGrounded;
            if (grounded && state.VerticalVelocity < 0f)
                state.VerticalVelocity = -2f;

            if (input.Jump && grounded)
                state.VerticalVelocity = Mathf.Sqrt(config.JumpHeight * -2f * config.Gravity);

            state.VerticalVelocity += config.Gravity * deltaTime;

            Vector3 velocity = worldMove * config.WalkSpeed;
            velocity.y = state.VerticalVelocity;
            controller.Move(velocity * deltaTime);

            state.WasGrounded = grounded;
        }
    }
}
