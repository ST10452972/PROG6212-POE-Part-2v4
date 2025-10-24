using System.Windows;

namespace CMCSPrototype
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void LecturerDashboard_Click(object sender, RoutedEventArgs e)
        {
            new LecturerDashboard().Show();
            this.Close();
        }

        private void CoordinatorDashboard_Click(object sender, RoutedEventArgs e)
        {
            new CoordinatorDashboard().Show();
            this.Close();
        }

        private void ClaimTracking_Click(object sender, RoutedEventArgs e)
        {
            new ClaimTracking().Show();
            this.Close();
        }
    }
}

