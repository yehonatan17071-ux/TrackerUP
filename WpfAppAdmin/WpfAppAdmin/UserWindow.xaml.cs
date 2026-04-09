using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfAppAdmin.AdminServiceReference;


namespace WpfAppAdmin
{
    public partial class UserWindow : Window
    {
        private AdminServiceClient AdminService;
        private UserList users;
        private bool isCreatingNewUser = false;

        public UserWindow()
        {
            InitializeComponent();

            AdminService = new AdminServiceClient();
            users = AdminService.GetUsers();
            UsersDataGrid.ItemsSource = users;
        }

        private void UsersDataGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (isCreatingNewUser) return;

            User user = UsersDataGrid.SelectedItem as User;
            if (user == null) return;

            UserViewStackPanel.DataContext = user;
        }

        private void NewButton_Click(object sender, RoutedEventArgs e)
        {
            isCreatingNewUser = true;

            UserViewStackPanel.DataContext = new User();

            EditButtonsStackPanel.Visibility = Visibility.Collapsed;
            NewButtonsStackPanel.Visibility = Visibility.Visible;
        }

        private bool ValidateUser(User user)
        {
            // Username
            if (string.IsNullOrWhiteSpace(user.Username))
            {
                MessageBox.Show("Please enter a username.");
                return false;
            }

            if (user.Username.Length < 2 || user.Username.Length > 15)
            {
                MessageBox.Show("Username must be between 2 and 15 characters.");
                return false;
            }

            // Password
            string password = user.Password;

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter a password.");
                return false;
            }

            if (password.Length < 5 || password.Length > 15)
            {
                MessageBox.Show("Password must be between 5 and 15 characters.");
                return false;
            }

            if (!char.IsUpper(password[0]))
            {
                MessageBox.Show("Password must start with an uppercase letter.");
                return false;
            }

            bool hasNumber = password.Any(char.IsDigit);
            char[] specialChars = { '!', '@', '#', '$', '%', '^', '&', '*' };
            bool hasSpecialChar = password.Any(c => specialChars.Contains(c));

            if (!hasNumber || !hasSpecialChar)
            {
                MessageBox.Show("Password must contain at least one number and one special character.");
                return false;
            }

            // Email
            if (string.IsNullOrWhiteSpace(user.Email))
            {
                MessageBox.Show("Please enter an email.");
                return false;
            }

            // Birthdate
            if (user.Birthdate == null)
            {
                MessageBox.Show("Please select a birth date.");
                return false;
            }

            return true;
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            User newUser = UserViewStackPanel.DataContext as User;
            if (newUser == null) return;

            // בדיקות כמו בלוגין
            if (!ValidateUser(newUser)) return;

            // בדיקה אם משתמש כבר קיים
            if (users.Any(u => u.Username.Equals(newUser.Username, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("A user with this username already exists.");
                return;
            }

            if (AdminService.AddUser(newUser) != 1)
            {
                MessageBox.Show("Service error. Try again later.");
                return;
            }

            users.Add(newUser);
            UsersDataGrid.Items.Refresh();

            MessageBox.Show($"User {newUser.Username} has been added successfully.");

            isCreatingNewUser = false;
            EditButtonsStackPanel.Visibility = Visibility.Visible;
            NewButtonsStackPanel.Visibility = Visibility.Collapsed;
        }

        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            User selectedUser = UserViewStackPanel.DataContext as User;
            if (selectedUser == null) return;

            // בדיקות כמו בלוגין
            if (!ValidateUser(selectedUser)) return;

            AdminService.UpdateUser(selectedUser);
            UsersDataGrid.Items.Refresh();

            MessageBox.Show($"User {selectedUser.Username} has been updated successfully.");
        }

        private void XButton_Click(object sender, RoutedEventArgs e)
        {
            isCreatingNewUser = false;

            EditButtonsStackPanel.Visibility = Visibility.Visible;
            NewButtonsStackPanel.Visibility = Visibility.Collapsed;

            UsersDataGrid_SelectionChanged(null, null);
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            User selectedUser = UsersDataGrid.SelectedItem as User;
            if (selectedUser == null) return;

            MessageBoxResult result = MessageBox.Show(
                $"Are you sure you want to delete {selectedUser.Username}?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            AdminService.DeleteUser(selectedUser);
            users.Remove(selectedUser);
            UsersDataGrid.Items.Refresh();

            if (UsersDataGrid.Items.Count > 0)
            {
                UsersDataGrid.SelectedIndex = 0;
            }
            else
            {
                UserViewStackPanel.DataContext = new User();
            }
        }
    }
}
