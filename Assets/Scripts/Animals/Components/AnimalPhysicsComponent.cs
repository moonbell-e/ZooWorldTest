using UnityEngine;
using Data;

namespace Animals.Components
{
    [RequireComponent(typeof(Rigidbody))]
    public class AnimalPhysicsComponent : MonoBehaviour
    {
        [SerializeField] private Rigidbody _rigidbody;
        [SerializeField] private Collider _collider;

        public void Initialize()
        {
            _rigidbody.useGravity = true;
            _rigidbody.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            _rigidbody.drag = 0.5f; 
        }

        public void ResetPhysics()
        {
            if (_rigidbody != null)
            {
                _rigidbody.isKinematic = false;
                _collider.enabled = true;
                
                _rigidbody.velocity = Vector3.zero;
                _rigidbody.angularVelocity = Vector3.zero;
            }
        }

        public void Disable()
        {
            _rigidbody.isKinematic = true;
            _collider.enabled = false;
        }
    }
}
