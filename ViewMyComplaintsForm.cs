using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CollegeComplaintsSystem
{
    public partial class ViewMyComplaintsForm : Form
    {
        private readonly int studentId;

        public ViewMyComplaintsForm(int id)
        {
            InitializeComponent();
            this.studentId = id;
        }

        // This event runs automatically when the form is loaded.
        private void ViewMyComplaintsForm_Load(object sender, EventArgs e)
        {
            LoadMyComplaints();
        }

        private void LoadMyComplaints()
        {
            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    // This query selects complaints only for the logged-in user.
                    string query = "SELECT ComplaintType, Description, DateSubmitted, Status FROM Complaints WHERE UserID = @UserID ORDER BY DateSubmitted DESC";

                    // SqlDataAdapter is perfect for filling a DataGridView.
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@UserID", this.studentId);

                    // A DataTable will hold the data from our query.
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    // We set the DataGridView's data source to our table.
                    dgvMyComplaints.DataSource = dataTable;
                    // 1. Allow rows to automatically resize their height.
                    dgvMyComplaints.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    // 2. Tell the "Description" column to wrap its text.
                    dgvMyComplaints.Columns["Description"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading your complaints: " + ex.Message, "Error");
            }
        }
    }
}