using UnityEngine;

namespace Animals.Behaviours.Collision
{
    [CreateAssetMenu(fileName = "CollisionConfig", menuName = "Systems/Collision Config")]
    public class CollisionConfig : ScriptableObject
    {
        [SerializeField, Range(0f, 1f)] 
        private float _predatorSurvivalChance = 0.5f;
        
        public float PredatorSurvivalChance => _predatorSurvivalChance;
    }
}
