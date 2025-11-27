using Infrastructure.Events;
using Infrastructure.Services;
using UnityEngine;
using Zenject;

namespace Infrastructure.Installers
{
	public class ServicesInstaller : MonoInstaller
	{
		[SerializeField] private Camera _mainCamera;

		public override void InstallBindings()
		{
			Container.Bind<IEventBus>().To<EventBus>().AsSingle();
			Container.Bind<IGameStatisticsService>().To<GameStatisticsService>().AsSingle();

			Container.Bind<IBoundsCheckService>().To<BoundsCheckService>().AsSingle()
				.OnInstantiated<BoundsCheckService>((context, service) =>
				{
					var config = context.Container.Resolve<GameConfig>();
					service.Initialize(_mainCamera, config.BoundsMargin);
				});
		}
	}
}