using System;
using Microsoft.Maui.Controls;

namespace UserMauiApp.Views
{
    public partial class UserHomePage : ContentPage
    {
        public UserHomePage()
        {
            InitializeComponent();
        }

        async Task AnimatePress(View v)
        {
            await v.ScaleTo(0.92, 80);
            await v.ScaleTo(1, 80);
        }

        async void EditProfile_Clicked(object sender, EventArgs e)
        {
            await AnimatePress(sender as View);
            await DisplayAlertAsync("Edit Profile", "Open profile editor page", "OK");
        }

        async void Profile_Clicked(object sender, EventArgs e)
        {
            await AnimatePress(sender as View);
            await DisplayAlertAsync("Profile", "Navigate to profile page", "OK");
        }

        async void Settings_Clicked(object sender, EventArgs e)
        {
            await AnimatePress(sender as View);
            await DisplayAlertAsync("Settings", "Navigate to settings page", "OK");
        }

        async void Stats_Clicked(object sender, EventArgs e)
        {
            await AnimatePress(sender as View);
            await DisplayAlertAsync("Stats", "Navigate to statistics page", "OK");
        }

        async void Logout_Clicked(object sender, EventArgs e)
        {
            await AnimatePress(sender as View);

            bool answer = await DisplayAlertAsync("Logout", "Do you want to logout?", "Yes", "No");

            if (answer)
                await Navigation.PopToRootAsync();
        }
    }
}
