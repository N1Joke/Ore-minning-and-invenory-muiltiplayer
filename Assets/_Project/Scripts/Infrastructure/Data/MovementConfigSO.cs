using UnityEngine;

namespace Infrastructure.Data
{
    [CreateAssetMenu(fileName = "MovementConfig", menuName = "ZooWorld/Movement Config")]
    public class MovementConfigSO : ScriptableObject
    {
        public float WalkSpeed = 5f;
        public float Gravity = -20f;
        public float JumpHeight = 1.2f;
        public float MouseSensitivity = 0.15f;
        public float PitchMin = -80f;
        public float PitchMax = 80f;
        public float ReconcileThreshold = 0.15f;
        public float ReconcileLerpSpeed = 12f;
    }
}
