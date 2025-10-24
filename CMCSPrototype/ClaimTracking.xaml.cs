using Microsoft.Data.SqlClient;
using System.Windows;

namespace CMCSPrototype
{
    public partial class ClaimTracking : Window
    {
        DatabaseHelper db = new DatabaseHelper();

        public ClaimTracking()
        {
            InitializeComponent();
            LoadClaims();
        }

        private void LoadClaims()
        {
            var dt = db.GetDataTable("SELECT ClaimID, Amount, Status, DateSubmitted FROM Claims WHERE LecturerID=1");
            foreach (System.Data.DataRow row in dt.Rows)
            {
                lvClaims.Items.Add($"Claim #{row["ClaimID"]} - {row["Status"]} - R{row["Amount"]}");
            }
        }

        private void BackToMenu_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            this.Close();
        }
    }
}

