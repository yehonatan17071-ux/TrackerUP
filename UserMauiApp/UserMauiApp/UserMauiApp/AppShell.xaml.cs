namespace UserMauiApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
        }
        public void ShowLogInPages()
        {
            GuestTabBar.IsVisible = true;
            UserTabBar.IsVisible = false;

            Shell.Current.GoToAsync("//guest");
        }
        public void ShowUserPages()
        {
            GuestTabBar.IsVisible = false;
            UserTabBar.IsVisible = true;

            Shell.Current.GoToAsync("//home");
        }
    }
}
