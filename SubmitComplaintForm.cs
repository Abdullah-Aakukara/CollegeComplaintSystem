using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CollegeComplaintsSystem
{
    public partial class SubmitComplaintForm : Form
    {
        // This will hold the ID of the student submitting the complaint.
        private readonly int studentId;

        // The constructor now accepts the student's ID.
        public SubmitComplaintForm(int id)
        {
            InitializeComponent();
            this.studentId = id;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            // 1. Get values from the form controls.
            string complaintType = cmbComplaintType.SelectedItem?.ToString();
            string description = txtDescription.Text;
            DateTime date = dtpDate.Value;

            // 2. Basic validation.
            if (string.IsNullOrEmpty(complaintType) || string.IsNullOrEmpty(description))
            {
                MessageBox.Show("Please select a complaint type and provide a description.", "Validation Error");
                return;
            }

            // 3. Save to database.
            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    string query = "INSERT INTO Complaints (UserID, ComplaintType, Description, DateSubmitted, Status) VALUES (@UserID, @ComplaintType, @Description, @DateSubmitted, @Status)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@UserID", this.studentId);
                    cmd.Parameters.AddWithValue("@ComplaintType", complaintType);
                    cmd.Parameters.AddWithValue("@Description", description);
                    cmd.Parameters.AddWithValue("@DateSubmitted", date);
                    cmd.Parameters.AddWithValue("@Status", "Pending"); // Default status for new complaints.

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Complaint submitted successfully!", "Success");
                    this.Close(); // Close the form after successful submission.
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while submitting the complaint: " + ex.Message, "Error");
            }
        }

   

        private void picBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}