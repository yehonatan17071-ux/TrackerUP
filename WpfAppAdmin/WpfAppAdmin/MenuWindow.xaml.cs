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
using System.Windows.Shapes;

namespace WpfAppAdmin
{
    public partial class MenuWindow : Window
    {
        private Window currentWindow;

        public MenuWindow()
        {
            InitializeComponent();
            Left = 350;
            Topmost = true;
        }

        private void UsersButton_Click(object sender, RoutedEventArgs e)
        {
            OpenWindow(new UserWindow());
        }

        private void TypesButton_Click(object sender, RoutedEventArgs e)
        {
        }

        private void HabitsButton_Click(object sender, RoutedEventArgs e)
        {
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void OpenWindow(Window window)
        {
            currentWindow?.Close();

            currentWindow = window;
            window.Owner = this;
            window.WindowStartupLocation = WindowStartupLocation.Manual;
            window.Left = Left;
            window.Top = Top + Height;
            window.Width = Width;
            window.Show();
        }
    }
}