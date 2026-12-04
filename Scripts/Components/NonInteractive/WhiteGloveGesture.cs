using UnityEngine;

namespace TwoOneTwoGames.UIManager.Components
{
    /// <summary>Plays the reusable white-glove tutorial gestures on an unscaled UI Animator.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Animator))]
    public sealed class WhiteGloveGesture : MonoBehaviour
    {
        /// <summary>The values match those saved in prefabs, so they are kept when gestures are removed.</summary>
        public enum Gesture { Tap = 1, TouchSlide = 5 }

        [SerializeField] private Gesture _gesture = Gesture.Tap;
        private Animator _animator;

        public Gesture CurrentGesture => _gesture;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _animator.updateMode = AnimatorUpdateMode.UnscaledTime;
        }

        private void OnEnable() => Play(_gesture);

        public void Play(Gesture gesture)
        {
            _gesture = gesture;
            if (_animator == null) _animator = GetComponent<Animator>();
            if (isActiveAndEnabled && _animator.runtimeAnimatorController != null)
                _animator.Play("Base Layer." + gesture, 0, 0f);
        }
    }
}
