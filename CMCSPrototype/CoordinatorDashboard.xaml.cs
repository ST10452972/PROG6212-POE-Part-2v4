using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows;

namespace CMCSPrototype
{
    public partial class CoordinatorDashboard : Window
    {
        DatabaseHelper db = new DatabaseHelper();

        public CoordinatorDashboard()
        {
            InitializeComponent();
            LoadClaims();
        }

        private void LoadClaims()
        {
            dgClaims.ItemsSource = db.GetDataTable("SELECT * FROM Claims").DefaultView;
        }

        private void Approve_Click(object sender, RoutedEventArgs e)
        {
            if (dgClaims.SelectedItem is DataRowView row)
            {
                db.ExecuteNonQuery("UPDATE Claims SET Status='Approved' WHERE ClaimID=@id",
                    ("@id", row["ClaimID"]));
                LoadClaims();
            }
        }

        private void Reject_Click(object sender, RoutedEventArgs e)
        {
            if (dgClaims.SelectedItem is DataRowView row)
            {
                db.ExecuteNonQuery("UPDATE Claims SET Status='Rejected' WHERE ClaimID=@id",
                    ("@id", row["ClaimID"]));
                LoadClaims();
            }
        }

        private void BackToMenu_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            this.Close();
        }
    }
}

