using UnityEngine;

namespace Animals.Behaviours.States
{
    [CreateAssetMenu(fileName = "StateConfig", menuName = "Systems/State Config")]
    public class StateConfig : ScriptableObject
    {
        [SerializeField] private float _idleDuration = 0.1f;
        [SerializeField] private float _eatingDuration = 0.5f;
        [SerializeField] private float _deathDelay = 0.5f;
        
        public float IdleDuration => _idleDuration;
        public float EatingDuration => _eatingDuration;
        public float DeathDelay => _deathDelay;
    }
}
