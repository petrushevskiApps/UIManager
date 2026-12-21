using System;
using System.Collections.Generic;
using TwoOneTwoGames.UIManager.Components.Interactive;
using TwoOneTwoGames.UIManager.Components.NonInteractive.NonInteractive.ViewData;
using TwoOneTwoGames.UIManager.Data;
using TwoOneTwoGames.UIManager.Interfaces;
using TwoOneTwoGames.UIManager.ScreenNavigation;
using TwoOneTwoGames.UIManager.Utilities.ReactiveProperty;
using UnityEngine;

namespace TwoOneTwoGames.ZenRings.UserInterface.Windows
{
    public class IconMessagePopupViewModel: IIconMessagePopupViewModel
    {
        public IReactiveProperty<string> Title { get; }
        public IReactiveProperty<string> Message { get; }
        public IReactiveProperty<ImageViewData> Icon { get; }
        public List<IReactiveProperty<UIButtonViewData>> ButtonViews { get; }

        private Action _discardAction;
        private Action _clickedAction;
        private bool _isButtonClicked;
        private bool _isClosed;
        private float _popupShownTime;

        private readonly INavigationController _navigationController;
        private readonly IUiAnalyticsEventsHandler _analyticsEventsHandler;

        public IconMessagePopupViewModel(
            INavigationController navigationController,
            IUiAnalyticsEventsHandler analyticsEventsHandler)
        {
            _navigationController = navigationController;
            _analyticsEventsHandler = analyticsEventsHandler;

            Title = new ReactiveProperty<string>();
            Message = new ReactiveProperty<string>();
            Icon = new ReactiveProperty<ImageViewData>();
            ButtonViews = new List<IReactiveProperty<UIButtonViewData>>();
        }

        public void Setup(
            string title, 
            string message, 
            Sprite icon, 
            Action discardAction,
            UIButtonViewData[] buttonsViewData)
        {
            Title.Value = title;
            Message.Value = message;
            Icon.Value = new ImageViewData(Color.white, true, icon);
            _discardAction = discardAction;
            _clickedAction = null;
            _isButtonClicked = false;
            _isClosed = false;
            foreach (var viewData in buttonsViewData)
            {
                ButtonViews.Add(new ReactiveProperty<UIButtonViewData>(ClosingOnClick(viewData)));
            }
        }

        public void PopupResumed()
        {
            _popupShownTime = Time.realtimeSinceStartup;
        }
        
        public void BackgroundClicked()
        {
            _analyticsEventsHandler.SendUiEvent(
                UiAnalyticsKeys.PlayerActions.Click, 
                "BackgroundButton", 
                GetPopupActiveTime());
            CloseThenRunAction(_navigationController.GoBack);
        }

        public void CloseClicked()
        {
            _analyticsEventsHandler.SendUiEvent(
                UiAnalyticsKeys.PlayerActions.Click, 
                "CloseButton", 
                GetPopupActiveTime());
            CloseThenRunAction(_navigationController.GoBack);
        }

        public void Clear()
        {
            ButtonViews.Clear();
        }

        public void BackTriggered(Action goBack)
        {
            CloseThenRunAction(goBack);
        }

        public void PopupClosed()
        {
            if (_isClosed)
            {
                return;
            }

            _isClosed = true;
            RunAction();
        }

        private UIButtonViewData ClosingOnClick(UIButtonViewData viewData)
        {
            Action clickAction = viewData.ClickAction;
            return new UIButtonViewData(
                viewData.Label,
                () => ButtonClicked(clickAction),
                viewData.FirstIcon,
                viewData.SecondIcon,
                viewData.IsInteractive,
                viewData.IsVisible,
                viewData.Style);
        }

        private void ButtonClicked(Action clickAction)
        {
            if (_isClosed)
            {
                return;
            }

            _isButtonClicked = true;
            _clickedAction = clickAction;
            CloseThenRunAction(_navigationController.GoBack);
        }

        private void CloseThenRunAction(Action close)
        {
            if (_isClosed)
            {
                return;
            }

            _isClosed = true;
            close();
            RunAction();
        }

        private void RunAction()
        {
            Action action = _isButtonClicked ? _clickedAction : _discardAction;
            _discardAction = null;
            _clickedAction = null;
            _isButtonClicked = false;
            action?.Invoke();
        }
        
        private float GetPopupActiveTime()
        {
            return Time.realtimeSinceStartup - _popupShownTime;
        }
    }
}