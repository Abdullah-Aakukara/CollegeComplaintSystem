
namespace CollegeComplaintsSystem
{
    partial class StudentDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnViewMyComplaints = new System.Windows.Forms.Button();
            this.btnSubmitComplaint = new System.Windows.Forms.Button();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnViewMyComplaints
            // 
            this.btnViewMyComplaints.Font = new System.Drawing.Font("Cambria", 20.25F, System.Drawing.FontStyle.Bold);
            this.btnViewMyComplaints.Location = new System.Drawing.Point(461, 192);
            this.btnViewMyComplaints.Name = "btnViewMyComplaints";
            this.btnViewMyComplaints.Size = new System.Drawing.Size(191, 89);
            this.btnViewMyComplaints.TabIndex = 0;
            this.btnViewMyComplaints.Text = "View My Complaints";
            this.btnViewMyComplaints.UseVisualStyleBackColor = true;
            this.btnViewMyComplaints.Click += new System.EventHandler(this.btnViewMyComplaints_Click);
            // 
            // btnSubmitComplaint
            // 
            this.btnSubmitComplaint.Font = new System.Drawing.Font("Cambria", 20.25F, System.Drawing.FontStyle.Bold);
            this.btnSubmitComplaint.Location = new System.Drawing.Point(159, 189);
            this.btnSubmitComplaint.Name = "btnSubmitComplaint";
            this.btnSubmitComplaint.Size = new System.Drawing.Size(198, 95);
            this.btnSubmitComplaint.TabIndex = 1;
            this.btnSubmitComplaint.Text = "Submit a New Complaint";
            this.btnSubmitComplaint.UseVisualStyleBackColor = true;
            this.btnSubmitComplaint.Click += new System.EventHandler(this.btnSubmitComplaint_Click);
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Cambria", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.Location = new System.Drawing.Point(287, 115);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(238, 32);
            this.lblWelcome.TabIndex = 2;
            this.lblWelcome.Text = "Welcome Student!";
            // 
            // StudentDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnViewMyComplaints);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.btnSubmitComplaint);
            this.Name = "StudentDashboard";
            this.Text = "Saraswati College - Complaint Management System - Student Dashboard";
            this.Load += new System.EventHandler(this.StudentDashboard_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnViewMyComplaints;
        private System.Windows.Forms.Button btnSubmitComplaint;
        private System.Windows.Forms.Label lblWelcome;
    }
}