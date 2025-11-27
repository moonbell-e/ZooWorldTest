using UnityEngine;
using TMPro;

namespace UI.Views
{
	public class StatisticsView : MonoBehaviour
	{
		[SerializeField] private TextMeshProUGUI _preyCountText;
		[SerializeField] private TextMeshProUGUI _predatorCountText;

		private UIConfig _config;

		public void Initialize(UIConfig config)
		{
			_config = config;
		}

		public void UpdatePreyCount(int count)
		{
			_preyCountText.text = string.Format(_config.PreyCountFormat, count);
		}

		public void UpdatePredatorCount(int count)
		{
			_predatorCountText.text = string.Format(_config.PredatorCountFormat, count);
		}
	}
}