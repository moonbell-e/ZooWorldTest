using UnityEngine;
using Data;

namespace Animals.Components
{
    public class AnimalVisualComponent : MonoBehaviour
    {
        [SerializeField] private Renderer _renderer;

        public void Initialize(AnimalData data)
        {
            SetColor(data.color);
        }
        
        public void Enable()
        {
            _renderer.enabled = true;
        }

        public void Disable()
        {
            _renderer.enabled = false;
        }

        private void SetColor(Color color)
        {
            if (_renderer != null)
            {
                _renderer.material.color = color;
            }
        }
    }
}
