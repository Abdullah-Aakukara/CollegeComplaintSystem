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
                    // --- 1. THE QUERY IS UPDATED HERE ---
                    // We've added "AdminResponse" to the list of columns to fetch.
                    string query = "SELECT ComplaintType, Description, DateSubmitted, Status, AdminResponse FROM Complaints WHERE UserID = @UserID ORDER BY DateSubmitted DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@UserID", this.studentId);

                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dgvMyComplaints.DataSource = dataTable;

                    // --- 2. WE APPLY FORMATTING TO THE NEW COLUMN ---
                    // This ensures both long descriptions and long responses wrap correctly.
                    dgvMyComplaints.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    dgvMyComplaints.Columns["Description"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;

                    // This line is new!
                    if (dgvMyComplaints.Columns.Contains("AdminResponse"))
                    {
                        dgvMyComplaints.Columns["AdminResponse"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                        dgvMyComplaints.Columns["AdminResponse"].HeaderText = "Admin Response";
                        dgvMyComplaints.Columns["DateSubmitted"].HeaderText = "Date Submitted";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading your complaints: " + ex.Message, "Error");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}