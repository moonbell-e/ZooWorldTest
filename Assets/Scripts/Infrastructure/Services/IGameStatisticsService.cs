using System;
using Infrastructure.Events;

namespace Infrastructure.Services
{
	public interface IGameStatisticsService
	{
		int DeadPreyCount { get; }
		int DeadPredatorCount { get; }

		event Action<int> OnDeadPreyCountChanged;
		event Action<int> OnDeadPredatorCountChanged;

		void IncrementDeadPrey();
		void IncrementDeadPredator();
		void OnAnimalDied(AnimalDiedEvent eventData);
	}
}