using System.ServiceModel;
using System.Windows;
using WcfService;

namespace WpfHost
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        
        public MainWindow()
        {
            InitializeComponent();
            ServiceHost serviceUser = new ServiceHost(typeof(WcfService.UserService));
            serviceUser.Open();
            ServiceHost serviceAdmin = new ServiceHost(typeof(WcfService.AdminService));
            serviceAdmin.Open();
            GetData();
        }

        private void GetData()
        {
           // GetDataUsingAI1.AddHundredUsers();
        }
        
    }
}