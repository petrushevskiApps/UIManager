using System;
using System.Globalization;
using TMPro;
using TwoOneTwoGames.UIManager.Data.IconPalette;
using TwoOneTwoGames.UIManager.Interfaces;
using TwoOneTwoGames.UIManager.Utilities;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace TwoOneTwoGames.UIManager.Components.NonInteractive.GameEconomy
{
    /// <summary>
    /// Shows how much of one economy resource the player owns. It refreshes when the
    /// resource is earned and when it is used. A part of the value can be held back, for
    /// example a reward still flying to this view; the view shows it once it is released.
    /// </summary>
    public class ResourceDisplayView: MonoBehaviour
    {
        /// <summary>The shown value changed, after the view was enabled. Carries the new shown value.</summary>
        public event Action<long> ShownValueChangedEvent;

        [SerializeField]
        private int _resourceId;
        [SerializeField]
        private Image _resourceIcon;
        [SerializeField]
        private TextMeshProUGUI _resourceValueText;

        // Injected
        private IUiGameEconomyPresenter _gameEconomyPresenter;
        private IUiGameEconomyIconPalette _uiGameEconomyIconPalette;

        // Internal
        private long _heldValue;
        private long _shownValue = -1;

        [Inject]
        public void Initialize(
            IUiGameEconomyIconPalette uiGameEconomyIconPalette,
            IUiGameEconomyPresenter gameEconomyPresenter)
        {
            _uiGameEconomyIconPalette = uiGameEconomyIconPalette;
            _gameEconomyPresenter = gameEconomyPresenter;
        }

        /// <summary>The value the view shows now: the owned value less the held value.</summary>
        public long ShownValue => _shownValue;

        /// <summary>
        /// Leaves this much of the resource out of the shown value, for example coins that are
        /// paid but still flying in. Set it back to 0 to show the whole value.
        /// </summary>
        public void SetHeldValue(long heldValue)
        {
            _heldValue = Math.Max(0, heldValue);
            if (_gameEconomyPresenter != null && isActiveAndEnabled)
            {
                SetResource(_gameEconomyPresenter.GetResourceValueWithId(_resourceId), true);
            }
        }

        private void OnEnable()
        {
            _gameEconomyPresenter.EarnedResourceEvent += OnResourceChanged;
            _gameEconomyPresenter.UsedResourceEvent += OnResourceChanged;
            SetResource(_gameEconomyPresenter.GetResourceValueWithId(_resourceId), false);
        }

        private void OnDisable()
        {
            _gameEconomyPresenter.EarnedResourceEvent -= OnResourceChanged;
            _gameEconomyPresenter.UsedResourceEvent -= OnResourceChanged;
        }

        private void OnResourceChanged(int resourceId, long resourceValue)
        {
            if (_resourceId == resourceId)
            {
                SetResource(resourceValue, true);
            }
        }

        private void SetResource(long resourceValue, bool notify)
        {
            long shownValue = Math.Max(0, resourceValue - _heldValue);
            bool changed = shownValue != _shownValue;
            _shownValue = shownValue;
            SetValue(shownValue);
            SetIcon(_resourceId);
            if (notify && changed)
            {
                ShownValueChangedEvent?.Invoke(shownValue);
            }
        }

        private void SetValue(float value)
        {
            _resourceValueText.text = NumberFormatter.FormatWithSuffix(value, true, SuffixThreshold.Million);
        }

        private void SetIcon(int rewardId)
        {
            _resourceIcon.sprite = _uiGameEconomyIconPalette.EconomyResourceIcons[rewardId];
        }
    }
}
