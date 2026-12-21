using System;
using TMPro;
using TwoOneTwoGames.UIManager.Components.NonInteractive;
using TwoOneTwoGames.UIManager.Interfaces;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace TwoOneTwoGames.UIManager.Components.Interactive
{
    [RequireComponent(typeof(Button))]
    public class UIButton : MonoBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI _label;
        [SerializeField]
        private Image _firstIcon;
        [SerializeField]
        private Image _secondIcon;
        
        [SerializeField]
        private bool _ignoreHaptics;

        public Action OnClick;

        private Button _button;

        // Injected
        private IUiHapticsController _uiHapticsController;

        protected void Awake()
        {
            _button ??= GetComponent<Button>();
            _button.onClick.AddListener(ButtonClicked);
        }

        private void OnDestroy()
        {
            _button.onClick.RemoveListener(ButtonClicked);
        }

        [Inject]
        public void Initialize(IUiHapticsController uiHapticsController)
        {
            _uiHapticsController = uiHapticsController;
        }

        public void SetHaptics(IUiHapticsController hapticsController)
        {
            _uiHapticsController = hapticsController;
        }

        public void SetData(UIButtonViewData viewData)
        {
            _button ??= GetComponent<Button>();
            gameObject.SetActive(viewData.IsVisible);
            
            _label.SetData(viewData.Label);
            ApplyStyle(viewData.Style);

            if (_firstIcon != null && viewData.FirstIcon.HasValue)
            {
                _firstIcon.SetData(viewData.FirstIcon.Value);
            }
            
            if (_secondIcon != null && viewData.SecondIcon.HasValue)
            {
                _secondIcon.SetData(viewData.SecondIcon.Value);
            }
            
            OnClick = viewData.ClickAction;
            
            _button.interactable = viewData.IsInteractive;
        }

        private void ApplyStyle(UIButtonStyle style)
        {
            if (style == null)
            {
                return;
            }

            if (_button.image != null)
            {
                _button.image.sprite = style.BackgroundSprite;
                _button.image.color = style.BackgroundColor;
            }

            if (_label != null && style.Font != null)
            {
                _label.font = style.Font;
                _label.fontSharedMaterial = style.FontMaterial != null ? style.FontMaterial : style.Font.material;
                _label.fontSize = style.FontSize;
                _label.fontStyle = style.FontStyle;
            }
        }

        private void ButtonClicked()
        {
            OnClick?.Invoke();
            if (_ignoreHaptics)
            {
                return;
            }

            _uiHapticsController?.ButtonClick();
        }
    }
}