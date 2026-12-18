using System;

namespace TwoOneTwoGames.UIManager.Windows
{
    public interface INotificationsSettingsState
    {
        public event Action NotificationsStateChanged;
        public bool IsNotificationsActive { get; }
        public void UpdateNotificationsState(bool state);
    }
}