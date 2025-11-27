using Animals.Behaviours.States;
using Animals.Factory;
using Infrastructure.Services;
using UnityEngine;
using Zenject;

namespace Infrastructure.Installers
{
	public class AnimalInstaller : MonoInstaller
	{
		[SerializeField] private Transform _animalPoolRoot;
		[SerializeField] private AnimalUpdateHub _animalUpdateHub;

		public override void InstallBindings()
		{
			Container.Bind<AnimalUpdateHub>().FromInstance(_animalUpdateHub).AsSingle();
			Container.Bind<IMovementStrategyFactory>().To<MovementStrategyFactory>().AsSingle();
			Container.Bind<IStateMachineFactory>().To<StateMachineFactory>().AsSingle();
			Container.Bind<ICollisionHandlerFactory>().To<CollisionHandlerFactory>().AsSingle();
			Container.Bind<IAnimalPoolService>().To<AnimalPoolService>().AsSingle()
				.WithArguments(_animalPoolRoot, _animalUpdateHub);

			Container.Bind<IAnimalFactory>().To<AnimalFactory>().AsSingle()
				.OnInstantiated<AnimalFactory>((context, factory) =>
				{
					var pool = context.Container.Resolve<IAnimalPoolService>();
					factory.SetPoolService(pool);
				});
		}
	}
}