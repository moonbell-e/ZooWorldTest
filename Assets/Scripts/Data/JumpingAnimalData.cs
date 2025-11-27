using UnityEngine;

namespace Data
{
    [CreateAssetMenu(fileName = "JumpingAnimalData", menuName = "Animals/Jumping Animal")]
    public class JumpingAnimalData : AnimalData
    {
        [Header("Jump Settings")]
        public float jumpInterval = 1.5f;
        public float jumpDistance = 2f;
        public float jumpHeight = 1.5f;
        public float jumpHeightMultiplier = 5f;
        public float jumpForceMultiplier = 3f;
        
        [Header("Ground Detection")]
        public float groundVelocityThreshold = 0.1f;
        public float groundHeightThreshold = 1.5f;
    }
}
