using Animals.Base;
using UnityEngine;

namespace Animals.Components
{
    public class AnimalReference : MonoBehaviour
    {
        private IAnimal _animal;

        public IAnimal Animal
        {
            get
            {
                if (_animal == null)
                {
                    _animal = GetComponent<IAnimal>();
                }
                
                return _animal;
            }
            
            set => _animal = value;
        }
    }
}
