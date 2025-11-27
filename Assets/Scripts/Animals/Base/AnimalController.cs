using Animals.Behaviours.Collision;
using Animals.Behaviours.Movement;
using Animals.Behaviours.States;
using Data;
using Infrastructure.Services;
using UnityEngine;

namespace Animals.Base
{
	public class AnimalController : IAnimal, IAnimalFixedUpdate
	{
		private readonly AnimalData _data;
		private readonly AnimalView _view;
		private readonly IStateMachine _stateMachine;
		private readonly IMovementStrategy _movementStrategy;
		private readonly ICollisionHandler _collisionHandler;
		private readonly IAnimalPoolService _poolService;
		private readonly StateConfig _stateConfig;
		private readonly Rigidbody _rigidbody;

		private bool _isDead;

		public AnimalData Data => _data;
		public AnimalType Type => _data.animalType;
		public bool IsDead => _isDead;
		public Transform Transform => _view.transform;
		public GameObject GameObject => _view.gameObject;

		public AnimalController(AnimalData data,
			AnimalView view,
			IMovementStrategy movementStrategy,
			ICollisionHandler collisionHandler,
			IAnimalPoolService poolService,
			StateConfig stateConfig,
			IStateMachine stateMachine)
		{
			_data = data;
			_view = view;
			_movementStrategy = movementStrategy;
			_collisionHandler = collisionHandler;
			_poolService = poolService;
			_stateConfig = stateConfig;
			_stateMachine = stateMachine;

			_view.SetController(this);
			_view.Initialize(_data);

			_rigidbody = _view.GetComponent<Rigidbody>();
			_movementStrategy.Initialize(_rigidbody, _data.moveSpeed);
		}

		public void Initialize()
		{
			_isDead = false;
		}

		public void FixedTick()
		{
			_stateMachine.FixedUpdate();
		}

		public void HandleCollision(IAnimal other)
		{
			if (_isDead)
			{
				return;
			}

			_collisionHandler.HandleCollision(this, other);
		}

		public void Die()
		{
			if (_isDead)
			{
				return;
			}

			_isDead = true;
			_stateMachine.SwitchState<DeadState>();
			_view.StartReturnToPoolCoroutine(_stateConfig.DeathDelay, ReturnToPool);
		}

		public void OnEaten()
		{
			Die();
		}

		public void ResetState()
		{
			_isDead = false;
			_view.ResetVisuals(_data);
			_movementStrategy.Initialize(_rigidbody, _data.moveSpeed);
			_stateMachine.SwitchState<IdleState>();
		}

		private void ReturnToPool()
		{
			_poolService.Release(this);
		}
	}
}