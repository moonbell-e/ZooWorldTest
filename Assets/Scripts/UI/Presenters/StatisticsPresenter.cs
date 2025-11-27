using Infrastructure.Services;
using UI.Views;

namespace UI.Presenters
{
    public class StatisticsPresenter
    {
        private readonly StatisticsView _view;
        private readonly IGameStatisticsService _statisticsService;
        private readonly UIConfig _uiConfig;

        public StatisticsPresenter(StatisticsView view, IGameStatisticsService statisticsService, UIConfig uiConfig)
        {
            _view = view;
            _statisticsService = statisticsService;
            _uiConfig = uiConfig;
        }

        public void Initialize()
        {
            _view.Initialize(_uiConfig);
            
            _statisticsService.OnDeadPreyCountChanged += _view.UpdatePreyCount;
            _statisticsService.OnDeadPredatorCountChanged += _view.UpdatePredatorCount;

            _view.UpdatePreyCount(_statisticsService.DeadPreyCount);
            _view.UpdatePredatorCount(_statisticsService.DeadPredatorCount);
        }

        public void Dispose()
        {
            _statisticsService.OnDeadPreyCountChanged -= _view.UpdatePreyCount;
            _statisticsService.OnDeadPredatorCountChanged -= _view.UpdatePredatorCount;
        }
    }
}
