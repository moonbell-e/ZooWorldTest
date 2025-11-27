using System;
using System.Collections;
using Animals.Components;
using Data;
using UnityEngine;

namespace Animals.Base
{
	[RequireComponent(typeof(Rigidbody))]
	public class AnimalView : MonoBehaviour
	{
		private AnimalController _controller;
		private AnimalPhysicsComponent _physicsComponent;
		private AnimalVisualComponent _visualComponent;
		private AnimalReference _animalReference;

		public void SetController(AnimalController controller)
		{
			_controller = controller;
		}

		public void Initialize(AnimalData data)
		{
			SetupComponents(data);
		}

		private void SetupComponents(AnimalData data)
		{
			_physicsComponent = GetComponent<AnimalPhysicsComponent>();
			_physicsComponent.Initialize();

			_visualComponent = GetComponent<AnimalVisualComponent>();
			_visualComponent.Initialize(data);

			_animalReference = GetComponent<AnimalReference>();
			_animalReference.Animal = _controller;
		}

		public void ResetVisuals(AnimalData data)
		{
			_physicsComponent.ResetPhysics();
			_visualComponent.Initialize(data);
			_visualComponent.Enable();
		}

		public void StartReturnToPoolCoroutine(float delay, Action onComplete)
		{
			StartCoroutine(ReturnToPoolCoroutine(delay, onComplete));
		}

		private IEnumerator ReturnToPoolCoroutine(float delay, Action onComplete)
		{
			yield return new WaitForSeconds(delay);

			if (gameObject != null)
			{
				onComplete?.Invoke();
			}
		}

		private void OnCollisionEnter(Collision collision)
		{
			if (collision.collider.TryGetComponent<AnimalReference>(out var otherReference) && otherReference.Animal != null)
			{
				_controller.HandleCollision(otherReference.Animal);
			}
		}
	}
}