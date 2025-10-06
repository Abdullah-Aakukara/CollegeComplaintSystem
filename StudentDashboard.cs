using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CollegeComplaintsSystem
{
    public partial class StudentDashboard : Form
    {
        private readonly int loggedInStudentId;
        //Special constructor
        public StudentDashboard(int studentID)
        {
            InitializeComponent();
            this.loggedInStudentId = studentID;
        }

        private void StudentDashboard_Load(object sender, EventArgs e)
        {
            lblTitle.Text = "Student Dashboard (User ID: " + loggedInStudentId + ")";
        }

        private void btnSubmitComplaint_Click(object sender, EventArgs e)
        {
            // We will create this form in the next step.
            SubmitComplaintForm submitForm = new SubmitComplaintForm(loggedInStudentId);
            submitForm.ShowDialog(); // ShowDialog opens the form as a modal dialog.
        }

        private void btnViewMyComplaints_Click(object sender, EventArgs e)
        {
            // We will also create this form later.
            ViewMyComplaintsForm viewForm = new ViewMyComplaintsForm(loggedInStudentId);
            viewForm.ShowDialog();
        }

        private void picClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Close the current Student Dashboard form
            this.Close();

        }
    }
}
