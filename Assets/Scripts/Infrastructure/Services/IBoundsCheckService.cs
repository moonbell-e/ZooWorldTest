using UnityEngine;

namespace Infrastructure.Services
{
	public interface IBoundsCheckService
	{
		bool IsOutOfBounds(Vector3 position);
		Vector3 GetDirectionToCenter(Vector3 position);
		void Initialize(Camera camera, float margin);
	}
}