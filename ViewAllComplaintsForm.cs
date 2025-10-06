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
                    

                    // Set the mode to Fill.
                    dgvAllComplaints.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    // Give the most space to the Description column.
                    dgvAllComplaints.Columns["Description"].FillWeight = 30; // 50% of 
                    dgvAllComplaints.Columns["Description"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

                    // Give a medium amount of space to other text columns.
                    dgvAllComplaints.Columns["ComplaintType"].FillWeight = 17;
                    dgvAllComplaints.Columns["DateSubmitted"].FillWeight = 18;
                    dgvAllComplaints.Columns["Status"].FillWeight = 10;

                    // Give the least amount of space to the ID columns.
                    dgvAllComplaints.Columns["ComplaintID"].FillWeight = 15;
                    dgvAllComplaints.Columns["UserID"].FillWeight = 10;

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

        private void picBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void picClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}