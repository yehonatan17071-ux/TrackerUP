using System;
using System.Collections.Generic;
using System.Text;
using UserServiceReference;

namespace UserMauiApp.Services
{
    public class SharedData
    {
        private static readonly Lazy<SharedData> _instance = new Lazy<SharedData>(() => new SharedData());
        public static SharedData Instance => _instance.Value;

        private User? _currentUser;

        public User? CurrentUser
        {
            get => _currentUser;
            set => _currentUser = value;
        }
        public bool IsLoggedIn => CurrentUser != null;
        private SharedData() { }
        public void Clear() { CurrentUser = null; }
        public void SetCurrentUser(User user) { CurrentUser = user; }

        public void Logout()
        {
            Clear();
            ServiceHelper.Instance.CloseConnections();
        }
    }

}
