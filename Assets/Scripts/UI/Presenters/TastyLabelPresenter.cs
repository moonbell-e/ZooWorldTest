using Infrastructure.Events;
using UnityEngine;
using UI.Pool;

namespace UI.Presenters
{
    public class TastyLabelPresenter
    {
        private readonly IEventBus _eventBus;
        private readonly ITastyLabelPool _labelPool;
        private readonly UIConfig _config;

        public TastyLabelPresenter(IEventBus eventBus, ITastyLabelPool labelPool, UIConfig config)
        {
            _eventBus = eventBus;
            _labelPool = labelPool;
            _config = config;
        }

        public void Initialize()
        {
            _eventBus.Subscribe<AnimalEatenEvent>(OnAnimalEaten);
        }

        private void OnAnimalEaten(AnimalEatenEvent eventData)
        {
            var label = _labelPool.Get();
            var predatorPosition = eventData.Predator.Transform.position;
            var labelPosition = predatorPosition + Vector3.up * _config.LabelOffset;
            
            label.Show(
                labelPosition,
                _config.FadeInDuration,
                _config.DisplayDuration,
                _config.FadeOutDuration,
                () => _labelPool.Release(label)
            );
        }

        public void Dispose()
        {
            _eventBus.Unsubscribe<AnimalEatenEvent>(OnAnimalEaten);
        }
    }
}
