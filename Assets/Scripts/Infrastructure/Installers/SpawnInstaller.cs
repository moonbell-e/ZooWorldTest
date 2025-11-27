using System.Collections.Generic;
using Data;
using Spawning;
using UnityEngine;
using Zenject;

namespace Infrastructure.Installers
{
	public class SpawnInstaller : MonoInstaller
	{
		[SerializeField] private Camera _mainCamera;
		[SerializeField] private List<AnimalData> _availableAnimals;
		[SerializeField] private RandomIntervalScheduler _spawnScheduler;

		public override void InstallBindings()
		{
			Container.Bind<ISpawnPositionStrategy>().FromMethod(context =>
			{
				var config = context.Container.Resolve<GameConfig>();
				return new ViewportSpawnPositionStrategy(
					_mainCamera,
					config.MinViewportX,
					config.MaxViewportX,
					config.MinViewportY,
					config.MaxViewportY
				);
			}).AsSingle();

			if (_spawnScheduler != null)
			{
				Container.Bind<ISpawnScheduler>()
					.FromInstance(_spawnScheduler)
					.AsSingle()
					.OnInstantiated((context, scheduler) =>
					{
						var config = context.Container.Resolve<GameConfig>();
						var randomScheduler = scheduler as RandomIntervalScheduler;
						randomScheduler?.Initialize(config.MinSpawnInterval, config.MaxSpawnInterval);
					});
			}

			Container.Bind<IAnimalSpawnService>().To<AnimalSpawnService>().AsSingle().OnInstantiated<AnimalSpawnService>((_, service) =>
			{
				service.Initialize(_availableAnimals);
			});
		}
	}
}