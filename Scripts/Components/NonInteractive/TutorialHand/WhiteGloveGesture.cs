using UnityEngine;

namespace TwoOneTwoGames.UIManager.Components.NonInteractive
{
    [RequireComponent(typeof(Animator))]
    public class WhiteGloveGesture : MonoBehaviour
    {
        public enum Gesture
        {
            Tap = 1,
            TouchSlide = 5
        }

        private const string BaseLayer = "Base Layer.";

        [SerializeField]
        private Gesture _gesture = Gesture.Tap;

        private Animator _animator;

        public Gesture CurrentGesture => _gesture;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _animator.updateMode = AnimatorUpdateMode.UnscaledTime;
        }

        private void OnEnable()
        {
            Play(_gesture);
        }

        public void Play(Gesture gesture)
        {
            _gesture = gesture;

            if (_animator == null)
            {
                _animator = GetComponent<Animator>();
            }

            if (isActiveAndEnabled && _animator.runtimeAnimatorController != null)
            {
                _animator.Play(BaseLayer + gesture, 0, 0f);
            }
        }
    }
}
