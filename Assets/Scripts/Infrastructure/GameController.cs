using System;
using Infrastructure.Events;
using Infrastructure.Services;
using Spawning;
using UI.Presenters;

namespace Infrastructure
{
	public class GameController : IDisposable
	{
		private readonly IEventBus _eventBus;
		private readonly IGameStatisticsService _statisticsService;
		private readonly IAnimalSpawnService _spawnService;
		private readonly StatisticsPresenter _statisticsPresenter;
		private readonly TastyLabelPresenter _tastyLabelPresenter;

		public GameController(IEventBus eventBus,
			IGameStatisticsService statisticsService,
			IAnimalSpawnService spawnService,
			StatisticsPresenter statisticsPresenter,
			TastyLabelPresenter tastyLabelPresenter)
		{
			_eventBus = eventBus;
			_statisticsService = statisticsService;
			_spawnService = spawnService;
			_statisticsPresenter = statisticsPresenter;
			_tastyLabelPresenter = tastyLabelPresenter;
		}

		public void Initialize()
		{
			_statisticsPresenter.Initialize();
			_tastyLabelPresenter.Initialize();
			_eventBus.Subscribe<AnimalDiedEvent>(_statisticsService.OnAnimalDied);
			_spawnService.StartSpawning();
		}

		public void Dispose()
		{
			_eventBus.Unsubscribe<AnimalDiedEvent>(_statisticsService.OnAnimalDied);
			_spawnService?.Dispose();
			_statisticsPresenter?.Dispose();
			_tastyLabelPresenter?.Dispose();
			_eventBus?.Clear();
		}
	}
}