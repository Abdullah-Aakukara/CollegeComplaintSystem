using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CollegeComplaintsSystem
{
    public partial class ViewAllComplaintsForm : Form
    {
        public ViewAllComplaintsForm()
        {
            InitializeComponent();
        }

        private void ViewAllComplaintsForm_Load(object sender, EventArgs e)
        {
            LoadAllComplaints();
        }

        private void LoadAllComplaints()
        {
            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    // This query selects ALL complaints from everyone. No WHERE clause needed.
                    string query = "SELECT ComplaintID, UserID, ComplaintType, Description, DateSubmitted, Status FROM Complaints ORDER BY DateSubmitted DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dgvAllComplaints.DataSource = dataTable;

                    // Apply the same formatting improvements as the student form
                    dgvAllComplaints.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    if (dgvAllComplaints.Columns.Contains("Description"))
                    {
                        dgvAllComplaints.Columns["Description"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading complaints: " + ex.Message, "Error");
            }
        }

        private void dgvAllComplaints_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int complaintId = Convert.ToInt32(dgvAllComplaints.Rows[e.RowIndex].Cells["ComplaintID"].Value);

                ReviewComplaintForm reviewForm = new ReviewComplaintForm(complaintId);
                reviewForm.ShowDialog();

                // Refresh the grid after the form is closed to show the new status.
                LoadAllComplaints();
            }
        }
    }
}