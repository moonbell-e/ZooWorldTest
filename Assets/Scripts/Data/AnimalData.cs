using UnityEngine;
using Animals.Base;

namespace Data
{
    [CreateAssetMenu(fileName = "AnimalData", menuName = "Animals/Linear Animal")]
    public class AnimalData : ScriptableObject
    {
        public AnimalType animalType;
        public GameObject prefab;
        
        [Header("Visual")]
        public Color color = Color.white;

        [Header("Movement")]
        public float moveSpeed = 2f;
    }
}
