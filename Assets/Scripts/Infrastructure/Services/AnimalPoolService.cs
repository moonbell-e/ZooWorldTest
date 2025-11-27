using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Animals.Base;
using Animals.Factory;
using Data;

namespace Infrastructure.Services
{
	public class AnimalPoolService : IAnimalPoolService
	{
		private readonly IAnimalFactory _instanceFactory;
		private readonly GameConfig _config;
		private readonly Dictionary<AnimalData, ObjectPool<IAnimal>> _pools;
		private readonly Transform _poolRoot;
		private readonly AnimalUpdateHub _updateHub;

		public AnimalPoolService(IAnimalFactory instanceFactory, GameConfig config, Transform poolRoot, AnimalUpdateHub updateHub)
		{
			_instanceFactory = instanceFactory;
			_config = config;
			_pools = new Dictionary<AnimalData, ObjectPool<IAnimal>>();
			_poolRoot = poolRoot;
			_updateHub = updateHub;
		}

		public IAnimal Get(AnimalData data, Vector3 position)
		{
			if (!_pools.ContainsKey(data))
			{
				_pools[data] = CreatePool(data);
			}

			var animal = _pools[data].Get();
			animal.Transform.position = position;
			animal.GameObject.SetActive(true);
			animal.ResetState();

			return animal;
		}

		public void Release(IAnimal animal)
		{
			if (animal.GameObject == null || animal.Data == null)
			{
				return;
			}

			var data = animal.Data;
			if (_pools.TryGetValue(data, out var pool))
			{
				pool.Release(animal);
			}
			else
			{
				Object.Destroy(animal.GameObject);
			}
		}

		public void Clear()
		{
			foreach (var pool in _pools.Values)
			{
				pool.Clear();
			}

			_pools.Clear();
		}

		private ObjectPool<IAnimal> CreatePool(AnimalData data)
		{
			return new ObjectPool<IAnimal>(
				createFunc: () => CreateAnimal(data),
				actionOnGet: OnGetFromPool,
				actionOnRelease: OnReleaseToPool,
				actionOnDestroy: OnDestroyPoolObject,
				collectionCheck: true,
				defaultCapacity: _config.PoolDefaultCapacity,
				maxSize: _config.PoolMaxSize
			);
		}

		private IAnimal CreateAnimal(AnimalData data)
		{
			var animal = _instanceFactory is AnimalFactory factory ? factory.CreateInstance(data, Vector3.zero) : _instanceFactory.Create(data, Vector3.zero);

			animal.Initialize();
			animal.Transform.SetParent(_poolRoot);
			animal.GameObject.SetActive(false);
			return animal;
		}

		private void OnGetFromPool(IAnimal animal)
		{
			if (animal.GameObject == null)
			{
				return;
			}

			if (animal is IAnimalFixedUpdate fixedUpdateAnimal)
			{
				_updateHub.Register(fixedUpdateAnimal);
			}

			animal.GameObject.SetActive(true);
		}

		private void OnReleaseToPool(IAnimal animal)
		{
			if (animal.GameObject == null)
			{
				return;
			}

			if (animal is IAnimalFixedUpdate fixedUpdateAnimal)
			{
				_updateHub.Unregister(fixedUpdateAnimal);
			}

			animal.GameObject.SetActive(false);
		}

		private void OnDestroyPoolObject(IAnimal animal)
		{
			if (animal.GameObject != null)
			{
				Object.Destroy(animal.GameObject);
			}
		}
	}
}