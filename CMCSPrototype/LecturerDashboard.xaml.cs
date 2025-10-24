using System;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows;

namespace CMCSPrototype
{
    public partial class LecturerDashboard : Window
    {
        DatabaseHelper db = new DatabaseHelper();

        public LecturerDashboard()
        {
            InitializeComponent();
        }

        private void SubmitClaim_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                decimal hours = decimal.Parse(txtHours.Text);
                decimal rate = decimal.Parse(txtRate.Text);
                decimal amount = hours * rate;

                using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["CMCS_DB"].ConnectionString))
                {
                    conn.Open();
                    MessageBox.Show("Connected to SQL Server successfully!");
                }

                string query = "INSERT INTO Claims (LecturerID, HoursWorked, Amount, Notes, Status) " +
                               "VALUES (1, @h, @a, @n, 'Pending')";
                db.ExecuteNonQuery(query,
                    ("@h", hours),
                    ("@a", amount),
                    ("@n", txtNotes.Text));

                MessageBox.Show("Claim submitted successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Something went wrong:\n\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        private void BackToMenu_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            this.Close();
        }
    }
}
