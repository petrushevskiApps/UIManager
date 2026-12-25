using PrimeTween;
using TwoOneTwoGames.UIManager.Components.NonInteractive;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TwoOneTwoGames.UIManager.Effects
{
    public sealed class AttentionPop : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField]
        [Tooltip("Pops in a row before each pause.")]
        private int _popsPerBeat = 2;

        [SerializeField]
        [Tooltip("Seconds from the start of one pop to the start of the next in a row.")]
        private float _popSpacing = 0.6f;

        [SerializeField]
        [Tooltip("Seconds from the last pop in a row to the first of the next row.")]
        private float _pause = 2.5f;

        [SerializeField]
        [Tooltip("Peak extra scale of a pop (0.08 = 8% bigger).")]
        private float _strength = 0.08f;

        [SerializeField]
        [Tooltip("Seconds one pop takes. Keep it at or under the spacing, so the pops stay apart.")]
        private float _duration = 0.5f;

        private bool _isOn;
        private Sequence _beat;
        private Tween _pauseBeforeBeat;
        private Vector3 _restScale;

        private void Awake()
        {
            _restScale = transform.localScale;
        }

        private void OnEnable()
        {
            if (_isOn)
            {
                StartBeat();
            }
        }

        private void OnDisable()
        {
            Stop();
        }

        public void SetData(UINotificationBadgeData data)
        {
            bool isOn = data.Count > 0;
            if (isOn == _isOn)
            {
                return;
            }
            _isOn = isOn;
            if (!isOn)
            {
                Stop();
                return;
            }
            if (isActiveAndEnabled)
            {
                StartBeat();
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!_isOn)
            {
                return;
            }
            Stop();
            _pauseBeforeBeat = Tween.Delay(this, _pause, pop => pop.StartBeat(), useUnscaledTime: true);
        }

        private void StartBeat()
        {
            Stop();
            int pops = Mathf.Max(1, _popsPerBeat);
            float beatLength = (pops - 1) * _popSpacing + _pause;
            _beat = Sequence.Create(cycles: -1, useUnscaledTime: true)
                .Group(Tween.Delay(beatLength, useUnscaledTime: true));
            for (int i = 0; i < pops; i++)
            {
                _beat.Insert(i * _popSpacing, CreatePop());
            }
        }

        private Tween CreatePop()
        {
            return Tween.Custom(
                this,
                0f,
                1f,
                _duration,
                (pop, t) => pop.transform.localScale = pop._restScale * (1f + pop._strength * (0.5f - 0.5f * Mathf.Cos(t * 2f * Mathf.PI))),
                useUnscaledTime: true);
        }

        private void Stop()
        {
            _pauseBeforeBeat.Stop();
            if (_beat.isAlive)
            {
                _beat.Stop();
                transform.localScale = _restScale;
            }
        }
    }
}
