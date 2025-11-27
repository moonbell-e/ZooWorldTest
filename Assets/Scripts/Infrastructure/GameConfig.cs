using UnityEngine;

namespace Infrastructure
{
	[CreateAssetMenu(fileName = "GameConfig", menuName = "Systems/Game Config")]
	public class GameConfig : ScriptableObject
	{
		[Header("Object Pool")] [SerializeField]
		private int _poolDefaultCapacity = 50;

		[SerializeField] private int _poolMaxSize = 1000;

		[Header("UI Pool")] [SerializeField] private int _tastyLabelPoolDefaultCapacity = 5;
		[SerializeField] private int _tastyLabelPoolMaxSize = 20;

		[Header("Spawn Settings")] [SerializeField]
		private float _minSpawnInterval = 1f;

		[SerializeField] private float _maxSpawnInterval = 3f;

		[Header("Spawn Limits")] [SerializeField]
		private int _maxAnimalsTotal = 1000;

		[Header("Bounds")] [SerializeField] private float _boundsMargin = 2f;

		[Header("Viewport Spawn")] [SerializeField]
		private float _minViewportX = 0.1f;

		[SerializeField] private float _maxViewportX = 0.9f;
		[SerializeField] private float _minViewportY = 0.1f;
		[SerializeField] private float _maxViewportY = 0.9f;

		public int PoolDefaultCapacity => _poolDefaultCapacity;
		public int PoolMaxSize => _poolMaxSize;
		public int TastyLabelPoolDefaultCapacity => _tastyLabelPoolDefaultCapacity;
		public int TastyLabelPoolMaxSize => _tastyLabelPoolMaxSize;
		public float MinSpawnInterval => _minSpawnInterval;
		public float MaxSpawnInterval => _maxSpawnInterval;
		public int MaxAnimalsTotal => _maxAnimalsTotal;

		public float BoundsMargin => _boundsMargin;
		public float MinViewportX => _minViewportX;
		public float MaxViewportX => _maxViewportX;
		public float MinViewportY => _minViewportY;
		public float MaxViewportY => _maxViewportY;
	}
}