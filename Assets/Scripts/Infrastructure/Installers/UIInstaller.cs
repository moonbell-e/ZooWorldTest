using UI.Pool;
using UI.Presenters;
using UI.Views;
using UnityEngine;
using Zenject;

namespace Infrastructure.Installers
{
	public class UIInstaller : MonoInstaller
	{
		[SerializeField] private StatisticsView _statisticsView;
		[SerializeField] private TastyLabelView _tastyLabelPrefab;
		[SerializeField] private Transform _uiRoot;

		public override void InstallBindings()
		{
			Container.Bind<ITastyLabelPool>().FromMethod(context =>
			{
				var config = context.Container.Resolve<GameConfig>();
				return new TastyLabelPool(
					_tastyLabelPrefab,
					_uiRoot,
					config.TastyLabelPoolDefaultCapacity,
					config.TastyLabelPoolMaxSize
				);
			}).AsSingle();

			Container.Bind<StatisticsView>().FromInstance(_statisticsView).AsSingle();
			Container.Bind<StatisticsPresenter>().AsSingle();
			Container.Bind<TastyLabelPresenter>().AsSingle();
		}
	}
}