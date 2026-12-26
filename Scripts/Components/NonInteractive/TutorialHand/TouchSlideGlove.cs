using System;
using UnityEngine;
using UnityEngine.UI;

namespace TwoOneTwoGames.UIManager.Components.NonInteractive
{
    [Serializable]
    public class TouchSlideGlove
    {
        public struct Pose
        {
            public Sprite Frame;
            public float Slide;
            public float GloveAlpha;
            public float LineAlpha;
            public float Scale;
        }

        [Header("Touch-slide frames")]
        [SerializeField]
        [Tooltip("The finger just above the screen, before the touch.")]
        private Sprite _hoverFrame;

        [SerializeField]
        [Tooltip("The finger on the screen, with the contact ring; held while sliding.")]
        private Sprite _pressFrame;

        [SerializeField]
        [Tooltip("The finger lifted off the screen, after the release.")]
        private Sprite _liftFrame;

        [SerializeField]
        [Tooltip("Where the fingertip is in these frames, as a share of the hand's size from its middle.")]
        private Vector2 _fingerTip = new Vector2(-0.395f, 0.235f);

        [Header("Timing")]
        [SerializeField]
        private float _fadeInSeconds = 0.2f;

        [SerializeField]
        [Tooltip("Time the finger rests on the screen before sliding.")]
        private float _touchSeconds = 0.2f;

        [SerializeField]
        private float _slideSeconds = 0.9f;

        [SerializeField]
        [Tooltip("Time the lifted finger stays before it fades.")]
        private float _releaseSeconds = 0.15f;

        [SerializeField]
        [Tooltip("Time the glove and lines take to fade out after the release.")]
        private float _fadeOutSeconds = 0.3f;

        [SerializeField]
        [Tooltip("Time with nothing shown before the next touch.")]
        private float _waitSeconds = 0.3f;

        [SerializeField]
        [Tooltip("How much bigger the glove grows as its finger lifts.")]
        private float _liftScale = 1.06f;

        public Pose Evaluate(float time)
        {
            float touchAt = _fadeInSeconds;
            float slideAt = touchAt + _touchSeconds;
            float releaseAt = slideAt + _slideSeconds;
            float fadeAt = releaseAt + _releaseSeconds;
            float goneAt = fadeAt + _fadeOutSeconds;
            float t = Mathf.Repeat(time, goneAt + _waitSeconds);

            float gloveAlpha = t < touchAt ? Mathf.InverseLerp(0f, touchAt, t) : 1f - Mathf.InverseLerp(fadeAt, goneAt, t);
            return new Pose
            {
                Frame = t < touchAt ? _hoverFrame : t < releaseAt ? _pressFrame : _liftFrame,
                Slide = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(slideAt, releaseAt, t)),
                GloveAlpha = gloveAlpha,
                LineAlpha = t < touchAt ? 0f : gloveAlpha,
                Scale = Mathf.Lerp(1f, _liftScale, Mathf.InverseLerp(releaseAt, fadeAt, t))
            };
        }

        public static Image Prepare(RectTransform glove)
        {
            Animator animator = glove.GetComponent<Animator>();
            if (animator != null)
            {
                animator.enabled = false;
            }

            return glove.GetComponentInChildren<Image>(true);
        }

        public void Place(RectTransform glove, Image image, Vector2 fingerPoint, Pose pose, bool isMirrored)
        {
            Vector2 tip = Vector2.Scale(_fingerTip, glove.rect.size) * pose.Scale;
            if (isMirrored)
            {
                tip.x = -tip.x;
            }

            glove.anchoredPosition = fingerPoint - tip;
            glove.localScale = new Vector3(isMirrored ? -pose.Scale : pose.Scale, pose.Scale, 1f);
            image.sprite = pose.Frame;
            Color colour = image.color;
            colour.a = pose.GloveAlpha;
            image.color = colour;
        }
    }
}
