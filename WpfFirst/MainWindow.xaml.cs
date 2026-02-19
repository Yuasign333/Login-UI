using System.Windows;

namespace WpfFirst
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
          
      
            DashboardWindow dashboard = new DashboardWindow();

            dashboard.Show();
            this.Close();
        }
    }
}