using System.Windows;

namespace WpfFirst
{
    public partial class DashboardWindow : Window
    {
        public DashboardWindow()
        {
            InitializeComponent();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
         
            MainWindow loginScreen = new MainWindow();

          
            loginScreen.Show();

  
            this.Close();
        }
    }
}