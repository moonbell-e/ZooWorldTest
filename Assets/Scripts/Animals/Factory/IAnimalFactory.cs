using Animals.Base;
using UnityEngine;
using Data;
using Infrastructure.Services;

namespace Animals.Factory
{
    public interface IAnimalFactory
    {
        IAnimal Create(AnimalData data, Vector3 position);
        void SetPoolService(IAnimalPoolService poolService);
    }
}
