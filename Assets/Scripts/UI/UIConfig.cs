using UnityEngine;

namespace UI
{
    [CreateAssetMenu(fileName = "UIConfig", menuName = "Systems/UI Config")]
    public class UIConfig : ScriptableObject
    {
        [Header("Tasty Label")]
        [SerializeField] private float _fadeInDuration = 0.2f;
        [SerializeField] private float _fadeOutDuration = 0.3f;
        [SerializeField] private float _displayDuration = 1f;
        [SerializeField] private float _labelOffset = 0.5f;
        
        [Header("Statistics Text")]
        [SerializeField] private string _preyCountFormat = "Dead Prey: {0}";
        [SerializeField] private string _predatorCountFormat = "Dead Predators: {0}";
        
        public float FadeInDuration => _fadeInDuration;
        public float FadeOutDuration => _fadeOutDuration;
        public float DisplayDuration => _displayDuration;
        public float LabelOffset => _labelOffset;
        public string PreyCountFormat => _preyCountFormat;
        public string PredatorCountFormat => _predatorCountFormat;
    }
}
