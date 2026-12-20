using System;
using System.Collections;
using System.Collections.Generic;
using TwoOneTwoGames.UIManager.Data;
using TwoOneTwoGames.UIManager.Interfaces;
using UnityEngine;
using Zenject;

namespace TwoOneTwoGames.UIManager.Components.NonInteractive
{
    public class UIStars : MonoBehaviour
    {
        [SerializeField]
        private List<GameObject> _stars;

        [SerializeField]
        [Tooltip("Delay the start of the Stars fill up in seconds.")]
        private float _delayPresentationStart = 1f;

        [SerializeField]
        [Tooltip("Should SFX be played when the star is filled.")]
        private bool _playSfx = true;

        [SerializeField]
        private float _delayBetweenStars = 0.4f;
        
        // Injected
        private IUiAudioPalette _uiAudioPalette;
        private IUiSoundSystem _uiSoundSystem;

        [Inject]
        public void Setup(
            IUiSoundSystem uiSoundSystem,
            IUiAudioPalette uiAudioPalette)
        {
            _uiSoundSystem = uiSoundSystem;
            _uiAudioPalette = uiAudioPalette;
        }

        private void Awake()
        {
            ClearStars();
        }

        private void OnDisable()
        {
            ClearStars();
        }

        public void SetData(int starsCount)
        {
            gameObject.SetActive(true);

            // A reused view may still show stars from its last use.
            for (var i = Mathf.Max(0, starsCount); i < _stars.Count; i++)
            {
                _stars[i].SetActive(false);
            }

            if (_delayPresentationStart == 0 || !gameObject.activeInHierarchy)
            {
                ToggleStars(starsCount);
            }
            else
            {
                StartCoroutine(DelayInvoke(() =>
                {
                    ToggleStars(starsCount);
                }, _delayPresentationStart));
            }
        }

        private void ToggleStars(int starsCount)
        {
            for (var i = 0; i < Mathf.Min(starsCount, _stars.Count); i++)
            {
                var index = i;
                if (_delayBetweenStars == 0 || !gameObject.activeInHierarchy)
                {
                    ToggleStar(_stars[index]);
                }
                else
                {
                    StartCoroutine(DelayInvoke(() =>
                    {
                        ToggleStar(_stars[index]);
                    },  _delayBetweenStars * index));
                }
            }
        }

        private void ToggleStar(GameObject star)
        {
            star.SetActive(true);
            if (_playSfx)
            {
                _uiSoundSystem?.PlayUiSoundEffect(_uiAudioPalette.StarShown);
            }
        }
        
        private IEnumerator DelayInvoke(Action action, float delaySeconds)
        {
            yield return new WaitForSeconds(delaySeconds);
            action?.Invoke();
        }

        private void ClearStars()
        {
            _stars.ForEach(star => star.SetActive(false));
        }
    }
}