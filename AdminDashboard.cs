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
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
        }

        private void btnViewAllComplaints_Click(object sender, EventArgs e)
        { 
                 // We will create this form in the very next step.
                ViewAllComplaintsForm viewAllForm = new ViewAllComplaintsForm();
                viewAllForm.Show();
            
        }

        private void picLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void picClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
