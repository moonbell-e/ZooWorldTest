using UnityEngine;

namespace Infrastructure.Services
{
	public class BoundsCheckService : IBoundsCheckService
	{
		private Camera _camera;
		private float _margin;
		private Bounds _bounds;

		public void Initialize(Camera camera, float margin)
		{
			_camera = camera;
			_margin = margin;
			CalculateBounds();
		}

		private void CalculateBounds()
		{
			if (_camera == null)
			{
				return;
			}

			var bottomLeft = _camera.ViewportToWorldPoint(new Vector3(0, 0, _camera.transform.position.y));
			var topRight = _camera.ViewportToWorldPoint(new Vector3(1, 1, _camera.transform.position.y));

			var center = new Vector3((bottomLeft.x + topRight.x) / 2f, 0f, (bottomLeft.z + topRight.z) / 2f);
			var size = new Vector3(Mathf.Abs(topRight.x - bottomLeft.x) + _margin * 2, 100f, Mathf.Abs(topRight.z - bottomLeft.z) + _margin * 2);

			_bounds = new Bounds(center, size);
		}

		public bool IsOutOfBounds(Vector3 position)
		{
			return !_bounds.Contains(position);
		}

		public Vector3 GetDirectionToCenter(Vector3 position)
		{
			return (_bounds.center - position).normalized;
		}
	}
}