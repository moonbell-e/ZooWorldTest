using Data;
using UnityEngine;

namespace Animals.Base
{
	public interface IAnimal
	{
		AnimalData Data { get; }
		AnimalType Type { get; }
		bool IsDead { get; }
		Transform Transform { get; }
		GameObject GameObject { get; }

		void Initialize();
		void ResetState();
		void Die();
		void OnEaten();
	}
}