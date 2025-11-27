using System;
using System.Collections;
using UnityEngine;

namespace Spawning
{
    public class RandomIntervalScheduler : MonoBehaviour, ISpawnScheduler
    {
        private float _minInterval = 1f;
        private float _maxInterval = 2f;
        private Coroutine _scheduleCoroutine;
        private Action _onSpawnRequested;

        public void Initialize(float minInterval, float maxInterval)
        {
            _minInterval = minInterval;
            _maxInterval = maxInterval;
        }

        public void StartScheduling(Action onSpawnRequested)
        {
            _onSpawnRequested = onSpawnRequested;
            StopScheduling();
            _scheduleCoroutine = StartCoroutine(ScheduleCoroutine());
        }

        public void StopScheduling()
        {
            if (_scheduleCoroutine != null)
            {
                StopCoroutine(_scheduleCoroutine);
                _scheduleCoroutine = null;
            }
        }

        private IEnumerator ScheduleCoroutine()
        {
            while (true)
            {
                var delay = UnityEngine.Random.Range(_minInterval, _maxInterval);
                yield return new WaitForSeconds(delay);
                _onSpawnRequested?.Invoke();
            }
        }

        private void OnDestroy()
        {
            StopScheduling();
        }
    }
}
