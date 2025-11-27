using UnityEngine;
using Animals.Base;
using Data;

namespace Infrastructure.Services
{
	public interface IAnimalPoolService
	{
		IAnimal Get(AnimalData data, Vector3 position);
		void Release(IAnimal animal);
		void Clear();
	}
}