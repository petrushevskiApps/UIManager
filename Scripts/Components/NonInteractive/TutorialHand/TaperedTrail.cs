using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TwoOneTwoGames.UIManager.Components.NonInteractive
{
    public class TaperedTrail : MonoBehaviour
    {
        [SerializeField, Tooltip("Plain images laid end to end along the trail, from the tail. Give them a material that draws each pixel once, so the overlaps do not show.")]
        private Image[] _segments = new Image[0];

        [SerializeField, Tooltip("The round head at the last point.")]
        private Image _head;

        [SerializeField, Range(0f, 1f), Tooltip("Share of the colour's alpha left at the tail, the first point.")]
        private float _tailAlpha = 0.15f;

        [SerializeField, Range(0f, 1f), Tooltip("How far each piece runs past its ends, as a share of its thickness. Closes the gaps on bends.")]
        private float _jointOverlap = 0.5f;

        public RectTransform Space => (RectTransform) transform;

        public void Draw(IReadOnlyList<Vector2> points, float width, Color colour)
        {
            int count = Mathf.Min(points.Count - 1, _segments.Length);
            float length = 0f;
            for (int i = 0; i < count; i++)
            {
                length += Vector2.Distance(points[i], points[i + 1]);
            }

            float along = 0f;
            for (int i = 0; i < _segments.Length; i++)
            {
                Image segment = _segments[i];
                bool isUsed = i < count && length > Mathf.Epsilon;
                segment.enabled = isUsed;
                if (!isUsed)
                {
                    continue;
                }

                Vector2 from = points[i];
                Vector2 to = points[i + 1];
                float span = Vector2.Distance(from, to);
                float t = (along + span * 0.5f) / length;
                along += span;
                float thickness = Mathf.Max(width * Mathf.Sqrt(t), 1f);
                RectTransform rect = segment.rectTransform;
                rect.anchoredPosition = (from + to) * 0.5f;
                rect.sizeDelta = new Vector2(span + thickness * _jointOverlap, thickness);
                rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(to.y - from.y, to.x - from.x) * Mathf.Rad2Deg);
                segment.color = Fade(colour, t);
            }

            _head.enabled = count > 0;
            if (count > 0)
            {
                _head.rectTransform.anchoredPosition = points[count];
                _head.rectTransform.sizeDelta = Vector2.one * width;
                _head.color = colour;
            }
        }

        private Color Fade(Color colour, float t)
        {
            colour.a *= Mathf.Lerp(_tailAlpha, 1f, t);
            return colour;
        }
    }
}
