using UnityEngine;
using TMPro;
using DG.Tweening;
using System;

namespace UI.Views
{
    public class TastyLabelView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _text;
        [SerializeField] private CanvasGroup _canvasGroup;
        
        private Sequence _currentSequence;

        private void Awake()
        {
            if (_canvasGroup == null)
            {
                _canvasGroup = GetComponent<CanvasGroup>();
            }

            if (_text == null)
            {
                _text = GetComponentInChildren<TextMeshProUGUI>();
            }

            _canvasGroup.alpha = 0f;
        }

        public void Show(Vector3 worldPosition, float fadeInDuration, float displayDuration, float fadeOutDuration, Action onComplete = null)
        {
            _currentSequence?.Kill();
            
            if (Camera.main != null)
            {
                var screenPosition = Camera.main.WorldToScreenPoint(worldPosition);
                transform.position = screenPosition;
            }

            _canvasGroup.alpha = 0f;
            
            _currentSequence = DOTween.Sequence();
            _currentSequence.Append(_canvasGroup.DOFade(1f, fadeInDuration));
            _currentSequence.AppendInterval(displayDuration);
            _currentSequence.Append(_canvasGroup.DOFade(0f, fadeOutDuration));
            _currentSequence.OnComplete(() =>
            {
                onComplete?.Invoke();
            });
        }
        
        private void OnDestroy()
        {
            _currentSequence?.Kill();
        }
    }
}
