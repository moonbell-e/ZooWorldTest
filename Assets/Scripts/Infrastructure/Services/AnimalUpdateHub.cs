using System.Collections.Generic;
using UnityEngine;

namespace Infrastructure.Services
{
	public interface IAnimalFixedUpdate
	{
		void FixedTick();
	}

	public class AnimalUpdateHub : MonoBehaviour
	{
		private readonly List<IAnimalFixedUpdate> _activeAnimals = new(2048);
		private readonly Dictionary<IAnimalFixedUpdate, int> _animalIndices = new(2048);

		public void Register(IAnimalFixedUpdate animal)
		{
			if (animal == null || _animalIndices.ContainsKey(animal))
			{
				return;
			}

			_animalIndices[animal] = _activeAnimals.Count;
			_activeAnimals.Add(animal);
		}

		public void Unregister(IAnimalFixedUpdate animal)
		{
			if (animal == null || !_animalIndices.TryGetValue(animal, out var index))
			{
				return;
			}

			var lastIndex = _activeAnimals.Count - 1;
			var lastAnimal = _activeAnimals[lastIndex];

			_activeAnimals[index] = lastAnimal;
			_animalIndices[lastAnimal] = index;

			_activeAnimals.RemoveAt(lastIndex);
			_animalIndices.Remove(animal);
		}

		private void FixedUpdate()
		{
			for (var i = 0; i < _activeAnimals.Count; i++)
			{
				_activeAnimals[i].FixedTick();
			}
		}

		public int ActiveCount => _activeAnimals.Count;
	}
}