using UI.Views;
using UnityEngine;
using UnityEngine.Pool;

namespace UI.Pool
{
    public class TastyLabelPool : ITastyLabelPool
    {
        private readonly ObjectPool<TastyLabelView> _pool;
        private readonly TastyLabelView _prefab;
        private readonly Transform _parent;

        public TastyLabelPool(TastyLabelView prefab, Transform parent, int defaultCapacity, int maxSize)
        {
            _prefab = prefab;
            _parent = parent;

            _pool = new ObjectPool<TastyLabelView>(
                createFunc: OnCreate,
                actionOnGet: OnGet,
                actionOnRelease: OnRelease,
                actionOnDestroy: OnDestroy,
                collectionCheck: true,
                defaultCapacity: defaultCapacity,
                maxSize: maxSize
            );
        }

        public TastyLabelView Get()
        {
            return _pool.Get();
        }

        public void Release(TastyLabelView label)
        {
            if (label != null)
            {
                _pool.Release(label);
            }
        }

        private TastyLabelView OnCreate()
        {
            var instance = Object.Instantiate(_prefab, _parent);
            instance.gameObject.SetActive(false);
            return instance;
        }

        private void OnGet(TastyLabelView label)
        {
            label.gameObject.SetActive(true);
        }

        private void OnRelease(TastyLabelView label)
        {
            label.gameObject.SetActive(false);
        }

        private void OnDestroy(TastyLabelView label)
        {
            if (label != null)
            {
                Object.Destroy(label.gameObject);
            }
        }
    }
}
