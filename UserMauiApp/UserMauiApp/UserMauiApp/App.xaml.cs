using Microsoft.Extensions.DependencyInjection;
using UserMauiApp.Services;

namespace UserMauiApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
        public void OnLogInSuccess()
        {
            if(MainPage is AppShell shell)
            {
                shell.ShowUserPages();
            }
        }

        public void OnLogOut()
        {
            SharedData.Instance.Logout();

            if(MainPage is AppShell shell)
            {
                shell.ShowLogInPages();
            }
        }
        protected override void CleanUp()
        {
            ServiceHelper.Instance.CloseConnections();
            base.CleanUp();
        }
    }
}