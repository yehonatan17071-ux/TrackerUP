using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfAppAdmin.AdminServiceReference;
using static System.Net.Mime.MediaTypeNames;

namespace WpfAppAdmin
{
    public partial class LoginWindow : Window
    {
        AdminServiceClient adminService;

        public LoginWindow()
        {
            InitializeComponent();
            adminService = new AdminServiceClient();
        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            var tb = sender as TextBox;
            if (tb.Text == "Username")
            {
                tb.Text = "";
                tb.Foreground = Brushes.Black;
            }
        }

        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            var tb = sender as TextBox;
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                tb.Text = "Username";
                tb.Foreground = Brushes.Gray;
            }
        }

        private void PasswordTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            var tb = sender as TextBox;
            if (tb.Text == "Password")
            {
                tb.Text = "";
                tb.Foreground = Brushes.Black;
            }
        }

        private void PasswordTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            var tb = sender as TextBox;
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                tb.Text = "Password";
                tb.Foreground = Brushes.Gray;
            }
        }

        private void Login_Button_Click(object sender, RoutedEventArgs e)
        {

            MenuWindow x = new MenuWindow();
            x.Show();
            this.Close();

            if (UserTextBox.Text == "Username" || string.IsNullOrWhiteSpace(UserTextBox.Text))
            {
                MessageBox.Show("Please enter a username.");
                return;
            }

            if (PasswordTextBox.Text == "Password" || string.IsNullOrWhiteSpace(PasswordTextBox.Text))
            {
                MessageBox.Show("Please enter a password.");
                return;
            }

            if (UserTextBox.Text.Length < 2 || UserTextBox.Text.Length > 15)
            {
                MessageBox.Show("Username must be between 2 and 15 characters.");
                return;
            }

            string password = PasswordTextBox.Text;

            if (password.Length < 5 || password.Length > 15)
            {
                MessageBox.Show("Password must be between 5 and 15 characters.");
                return;
            }

            if (!char.IsUpper(password[0]))
            {
                MessageBox.Show("Password must start with an uppercase letter.");
                return;
            }

            bool hasNumber = false;
            bool hasSpecialChar = false;
            char[] specialChars = { '!', '@', '#', '$', '%', '^', '&', '*' };

            foreach (char c in password)
            {
                if (char.IsDigit(c))
                    hasNumber = true;

                if (Array.Exists(specialChars, s => s == c))
                    hasSpecialChar = true;
            }

            if (!hasNumber || !hasSpecialChar)
            {
                MessageBox.Show("Password must contain at least one number and one special character.");
                return;
            }

            User user = adminService.Login(UserTextBox.Text, password);

            if (user == null)
            {
                MessageBox.Show("Invalid username or password.");
                return;
            }

            UserWindow userWindow = new UserWindow();
            userWindow.Show();
            this.Close();
        }
    }
}

