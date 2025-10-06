using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CollegeComplaintsSystem
{
    public partial class ReviewComplaintForm : Form
    {
        private readonly int complaintId;

        public ReviewComplaintForm(int id)
        {
            InitializeComponent();
            this.complaintId = id;
        }

        private void ReviewComplaintForm_Load(object sender, EventArgs e)
        {
            // This method is connected to the form's Load event.
            LoadComplaintDetails();
        }

        private void LoadComplaintDetails()
        {
            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    // The query now also fetches the UserID.
                    string query = "SELECT UserID, Description, AdminResponse FROM Complaints WHERE ComplaintID = @ComplaintID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ComplaintID", this.complaintId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // We now populate the UserID label along with the textboxes.
                            lblUserID.Text = "Student's UserID: " + reader["UserID"].ToString();
                            txtDescription.Text = reader["Description"].ToString();
                            txtAdminResponse.Text = reader["AdminResponse"].ToString();
                        }
                        else
                        {
                            MessageBox.Show("Could not find the details for the selected complaint.", "Error");
                            this.Close();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading the complaint: " + ex.Message, "Load Error");
                this.Close();
            }
        }

        // --- BUTTON CLICK EVENT HANDLERS ---

        private void btnInReview_Click(object sender, EventArgs e)
        {
            UpdateComplaintStatus("In Review");
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAdminResponse.Text))
            {
                MessageBox.Show("A reason is required when rejecting a complaint.", "Reason Required");
                return;
            }
            UpdateComplaintStatus("Rejected");
        }

        private void btnResolve_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAdminResponse.Text))
            {
                MessageBox.Show("Please provide a final resolution message.", "Message Required");
                return;
            }
            UpdateComplaintStatus("Resolved");
        }

        // --- A SINGLE, REUSABLE METHOD TO UPDATE THE DATABASE ---

        private void UpdateComplaintStatus(string newStatus)
        {
            try
            {
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    string query = "UPDATE Complaints SET Status = @Status, AdminResponse = @AdminResponse WHERE ComplaintID = @ComplaintID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Status", newStatus);
                    cmd.Parameters.AddWithValue("@AdminResponse", txtAdminResponse.Text);
                    cmd.Parameters.AddWithValue("@ComplaintID", this.complaintId);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show($"Complaint has been marked as '{newStatus}'!");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating complaint: " + ex.Message);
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