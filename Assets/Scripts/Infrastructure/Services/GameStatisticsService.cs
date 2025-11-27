using System;
using Animals.Base;
using Infrastructure.Events;

namespace Infrastructure.Services
{
	public class GameStatisticsService : IGameStatisticsService
	{
		public int DeadPreyCount { get; private set; }
		public int DeadPredatorCount { get; private set; }

		public event Action<int> OnDeadPreyCountChanged;
		public event Action<int> OnDeadPredatorCountChanged;

		public void IncrementDeadPrey()
		{
			DeadPreyCount++;
			OnDeadPreyCountChanged?.Invoke(DeadPreyCount);
		}

		public void IncrementDeadPredator()
		{
			DeadPredatorCount++;
			OnDeadPredatorCountChanged?.Invoke(DeadPredatorCount);
		}
		
		public void OnAnimalDied(AnimalDiedEvent eventData)
		{
			switch (eventData.AnimalType)
			{
				case AnimalType.Prey:
					IncrementDeadPrey();
					break;
				case AnimalType.Predator:
					IncrementDeadPredator();
					break;
			}
		}
	}
}