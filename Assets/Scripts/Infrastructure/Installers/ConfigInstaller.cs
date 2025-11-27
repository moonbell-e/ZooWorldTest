using Animals.Behaviours.Collision;
using Animals.Behaviours.States;
using UI;
using UnityEngine;
using Zenject;

namespace Infrastructure.Installers
{
	public class ConfigInstaller : MonoInstaller
	{
		[SerializeField] private GameConfig _gameConfig;
		[SerializeField] private StateConfig _stateConfig;
		[SerializeField] private CollisionConfig _collisionConfig;
		[SerializeField] private UIConfig _uiConfig;

		public override void InstallBindings()
		{
			Container.Bind<GameConfig>().FromScriptableObject(_gameConfig).AsSingle();
			Container.Bind<StateConfig>().FromScriptableObject(_stateConfig).AsSingle();
			Container.Bind<CollisionConfig>().FromScriptableObject(_collisionConfig).AsSingle();
			Container.Bind<UIConfig>().FromScriptableObject(_uiConfig).AsSingle();
		}
	}
}