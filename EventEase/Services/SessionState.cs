using EventEase.Models;
using System;

namespace EventEase.Services
{
    // Scoped service to hold session-specific state (per-circuit in Blazor Server)
    // Now includes change notification so components can re-render when session changes.
    public class SessionState
    {
        private User? _currentUser;

        public User? CurrentUser
        {
            get => _currentUser;
            private set
            {
                _currentUser = value;
                NotifyStateChanged();
            }
        }

        public event Action? OnChange;

        private void NotifyStateChanged() => OnChange?.Invoke();

        public void SetCurrentUser(User user)
        {
            CurrentUser = user;
        }

        public void Clear()
        {
            CurrentUser = null;
        }
    }
}
