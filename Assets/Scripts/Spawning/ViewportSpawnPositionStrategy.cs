using UnityEngine;

namespace Spawning
{
    public class ViewportSpawnPositionStrategy : ISpawnPositionStrategy
    {
        private readonly Camera _camera;
        private readonly float _minViewportX;
        private readonly float _maxViewportX;
        private readonly float _minViewportY;
        private readonly float _maxViewportY;

        public ViewportSpawnPositionStrategy(
            Camera camera,
            float minViewportX = 0.1f,
            float maxViewportX = 0.9f,
            float minViewportY = 0.1f,
            float maxViewportY = 0.9f)
        {
            _camera = camera;
            _minViewportX = minViewportX;
            _maxViewportX = maxViewportX;
            _minViewportY = minViewportY;
            _maxViewportY = maxViewportY;
        }

        public Vector3 GetSpawnPosition()
        {
            var viewportPoint = new Vector3(
                Random.Range(_minViewportX, _maxViewportX),
                Random.Range(_minViewportY, _maxViewportY),
                _camera.transform.position.y
            );

            var worldPoint = _camera.ViewportToWorldPoint(viewportPoint);
            return new Vector3(worldPoint.x, 0.5f, worldPoint.z);
        }
    }
}
