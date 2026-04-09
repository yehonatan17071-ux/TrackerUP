using Microsoft.Maui.Controls;
using System;
using UserMauiApp.Services;
using UserServiceReference;

namespace UserMauiApp.Views
{
    public partial class SignUpPage : ContentPage
    {
        private DateTime SelectedBirthDate;

        public SignUpPage()
        {
            InitializeComponent();

            BirthDatePicker.MaximumDate = DateTime.Today.AddYears(-13);
            BirthDatePicker.MinimumDate = DateTime.Today.AddYears(-150);
            BirthDatePicker.DateSelected += BirthDatePicker_DateSelected;

            SelectedBirthDate = (DateTime)BirthDatePicker.Date;
        }

        private void BirthDatePicker_DateSelected(object sender, DateChangedEventArgs e)
        {
            SelectedBirthDate = (DateTime)e.NewDate;
        }

        private async void OnSignUpClicked(object sender, EventArgs e)
        {
            if (await IsValidData())
            {
                try
                {
                    SetLoadingState(true);
                    User user = new User
                    {
                        Username = UsernameEntry.Text,
                        Email = EmailEntry.Text,
                        Password = PasswordEntry.Text,
                        Birthdate = SelectedBirthDate
                    };

                    if (await ServiceHelper.Instance.UserService.IsUsernameFreeAsync(user.Username)==false)
                    {
                        await DisplayAlertAsync("Error", "Username...", "OK");
                        return;
                    }
                        user = await ServiceHelper.Instance.UserService.AddUserAsync(user);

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
        }
        private async Task<bool> IsValidData()
        {
            string username = UsernameEntry.Text;
            string email = EmailEntry.Text;
            string password = PasswordEntry.Text;
            DateTime birth = SelectedBirthDate;

            if (string.IsNullOrWhiteSpace(username))
            {
                await DisplayAlertAsync("Error", "Enter username", "OK");
                return false;
            }

            if (username.Length < 3)
            {
                await DisplayAlertAsync("Error", "Username must be at least 3 characters", "OK");
                return false;
            }

            foreach (char c in username)
            {
                if (!(char.IsLetterOrDigit(c) || c == '_' || c == '.' || c == '-'))
                {
                    await DisplayAlertAsync("Error", "Username can only contain letters, numbers, underscore, dot or dash.", "OK");
                    return false;
                }
            }

            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@") || !email.Contains("."))
            {
                await DisplayAlertAsync("Error", "Invalid email", "OK");
                return false;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlertAsync("Error", "Enter password", "OK");
                return false;
            }

            if (password.Length < 6)
            {
                await DisplayAlertAsync("Error", "Password must be at least 6 characters", "OK");
                return false;
            }

            int age = DateTime.Today.Year - birth.Year;
            if (birth.Date > DateTime.Today.AddYears(-age)) age--;
            if (age < 13)
            {
                await DisplayAlertAsync("Error", "You must be at least 13 years old", "OK");
                return false;
            }
            return true;
        }

        private void SetLoadingState(bool isbuzy)
        {
            SignUpButton.IsEnabled = !isbuzy;
            UsernameEntry.IsEnabled = !isbuzy;
            PasswordEntry.IsEnabled = !isbuzy;
            EmailEntry.IsEnabled = !isbuzy;
            BirthDatePicker.IsEnabled = !isbuzy;
        }
    }
}
