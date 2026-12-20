using System.Collections.Generic;
using System.Linq;
using TwoOneTwoGames.UIManager.Components.Interactive;
using TwoOneTwoGames.UIManager.Components.NonInteractive;
using TwoOneTwoGames.UIManager.ScreenNavigation;
using TwoOneTwoGames.UIManager.Windows;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace TwoOneTwoGames.ZenRings.UserInterface.Windows
{
    public class IconMessagePopup : UIPopup, IBackHandler
    {
        [SerializeField]
        private Image _icon;
        [SerializeField]
        private Transform _buttonsParent;
        [SerializeField]
        private UIButton _buttonPrefab;
        
        public override string ScreenTitle => gameObject.name + "_" + _viewModel.Title.Value;
        
        private readonly List<UIButton> _buttons = new();
        private IIconMessagePopupViewModel _viewModel;
        
        private IFactory<IIconMessagePopupViewModel> _viewModelFactory;

        protected override IPopupViewModel GetPopupViewModel()
        {
            return _viewModel;
        }

        [Inject]
        private void Initialize(IFactory<IIconMessagePopupViewModel> viewModelFactory)
        {
            _viewModelFactory = viewModelFactory;
        }
        
        public override void Show<TArguments>(TArguments navArguments)
        {
            _viewModel = _viewModelFactory.Create();
            if (navArguments is IconMessagePopupArguments arguments)
            {
                _viewModel.Setup(
                    arguments.Title,
                    arguments.Message,
                    arguments.Icon,
                    arguments.DiscardAction,
                    arguments.ButtonsViewData);
                SetupButtons(arguments.ButtonsViewData);
            }
            base.Show(navArguments);
        }

        private void SetupButtons(UIButtonViewData[] buttonsData)
        {
            while (_buttons.Count < buttonsData.Length)
            {
                UIButton uiButton = Instantiate(_buttonPrefab, _buttonsParent);
                uiButton.gameObject.AddComponent<ZenAutoInjecter>();
                _buttons.Add(uiButton);
            }
        }

        public override void Resume()
        {
            base.Resume();
            
            _viewModel.PopupResumed();
            _viewModel.Icon.Subscribe(_icon.SetData);
            
            _viewModel.ButtonViews.Zip(_buttons, (property, button) => (property, button))
                .ToList()
                .ForEach(pair =>
                {
                    pair.property.Subscribe(pair.button.SetData);
                });
        }

        public override void Hide()
        {
            base.Hide();
            
            _viewModel.Icon.Unsubscribe(_icon.SetData);
            _viewModel.ButtonViews.Zip(_buttons, (property, button) => (property, button))
                .ToList()
                .ForEach(pair =>
                {
                    pair.property.Unsubscribe(pair.button.SetData);
                });
        }

        void IBackHandler.OnBackTriggered()
        {
            _viewModel.BackTriggered(base.OnBackTriggered);
        }

        public override void Close()
        {
            base.Close();
            _buttons.ForEach(button => Destroy(button.gameObject));
            _buttons.Clear();
            _viewModel.Clear();
            _viewModel.PopupClosed();
        }
    }
}