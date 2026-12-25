using PrimeTween;
using UnityEngine;

namespace TwoOneTwoGames.UIManager.Effects
{
    public sealed class LabelPunch : MonoBehaviour
    {
        [SerializeField]
        [Tooltip("Peak extra scale of the punch (0.08 = 8% bigger).")]
        private float _strength = 0.08f;

        [SerializeField]
        private float _duration = 0.25f;

        [SerializeField]
        [Tooltip("Seconds after a punch starts before another may start.")]
        private float _cooldown = 0.2f;

        private Tween _tween;
        private Vector3 _restScale;
        private float _nextAllowedTime;

        private void Awake()
        {
            _restScale = transform.localScale;
        }

        public void Play()
        {
            float now = Time.unscaledTime;
            if (now < _nextAllowedTime)
            {
                return;
            }
            _nextAllowedTime = now + _cooldown;
            Stop();
            _tween = Tween.PunchScale(
                transform,
                _restScale * _strength,
                _duration,
                frequency: 2f,
                useUnscaledTime: true);
        }

        private void OnDisable()
        {
            Stop();
        }

        private void Stop()
        {
            if (_tween.isAlive)
            {
                _tween.Stop();
            }
            transform.localScale = _restScale;
        }
    }
}
