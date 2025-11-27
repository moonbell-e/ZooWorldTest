using UnityEngine;

namespace Data
{
    [CreateAssetMenu(fileName = "RandomAnimalData", menuName = "Animals/Random Movement Animal")]
    public class RandomAnimalData : AnimalData
    {
        public float directionChangeInterval = 2f;
    }
}
