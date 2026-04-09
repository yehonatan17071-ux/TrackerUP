using Microsoft.Maui.Controls;
using System;
using UserMauiApp.Services;

namespace UserMauiApp.Views
{
    public partial class LogInPage : ContentPage
    {
        public LogInPage()
        {
            InitializeComponent();
        }

        private async void Login_Clicked(object sender, EventArgs e)
        {
            string username = UsernameEntry.Text;
            string password = PasswordEntry.Text;

            if (string.IsNullOrWhiteSpace(username))
            {
                await DisplayAlertAsync("Error", "Please enter your username.", "OK");
                return;
            }

            if (username.Length < 3)
            {
                await DisplayAlertAsync("Error", "Username must be at least 3 characters.", "OK");
                return;
            }

            foreach (char c in username)
            {
                if (!(char.IsLetterOrDigit(c) || c == '_' || c == '.' || c == '-'))
                {
                    await DisplayAlertAsync("Error", "Username can only contain letters, numbers, underscore, dot or dash.", "OK");
                    return;
                }
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlertAsync("Error", "Please enter your password.", "OK");
                return;
            }

            if (password.Length < 6)
            {
                await DisplayAlertAsync("Error", "Password must be at least 6 characters.", "OK");
                return;
            }

            try
            {
                SetLoadingState(true);

                var user = await ServiceHelper.Instance.UserService.LoginAsync(username, password);

                if (user != null)
                {
                    SharedData.Instance.SetCurrentUser(user);

                    if (Application.Current is App app)
                    {
                        app.OnLogInSuccess();
                    }

                    await DisplayAlertAsync("Success", "You have successfully logged in!", "OK");
                }
                else
                {
                    await DisplayAlertAsync("Error", "Wrong username or password.", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", $"Connection failed: {ex.Message}", "OK");
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private void SetLoadingState(bool isLoading)
        {
            LoginButton.IsEnabled = !isLoading;
            UsernameEntry.IsEnabled = !isLoading;
            PasswordEntry.IsEnabled = !isLoading;
        }
    }
}
