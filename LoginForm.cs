using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Windows.Forms;


namespace CollegeComplaintsSystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            string role = cmbRole.SelectedItem?.ToString();

            // 1. Validation: Ensures no fields are empty.
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // 2. Database Connection: Uses your DBConnection class.
                using (SqlConnection conn = DBConnection.GetConnection())
                {
                    // 3. Secure Query: Uses parameters to prevent SQL injection.
                    string query = "SELECT UserID FROM Users WHERE Username = @Username AND Password = @Password AND Role = @Role";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);
                    cmd.Parameters.AddWithValue("@Role", role);

                    object result = cmd.ExecuteScalar();

                    // 4. Handle Login Result: Checks if the database found a user.
                    if (result != null)
                    {
                        int userId = Convert.ToInt32(result);
                        this.Hide(); // Hide login form on success

                        if (role == "Admin")
                        {
                            AdminDashboard adminDashboard = new AdminDashboard();
                            adminDashboard.FormClosed += (s, args) => this.Close(); // Closes the whole app
                            adminDashboard.Show();
                        }
                        else if (role == "Student")
                        {
                            StudentDashboard studentDashboard = new StudentDashboard(userId); // Passes the ID
                            studentDashboard.FormClosed += (s, args) => this.Close(); // Closes the whole app
                            studentDashboard.Show();
                        }
                    }
                    else
                    {
                        // If result is null, no matching user was found.
                        MessageBox.Show("Invalid credentials. Please check your username, password, and role.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoginForm_Paint(object sender, PaintEventArgs e)
        {
            
                // Define the two colors for our gradient
                Color color1 = Color.WhiteSmoke; // Our light background color
                Color color2 = Color.LightSteelBlue;   // A very light, professional blue

                // Create the brush that will draw the gradient
                LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle, color1, color2, 90F);

                // Fill the form's background with the gradient brush
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            
        }
    }
}
