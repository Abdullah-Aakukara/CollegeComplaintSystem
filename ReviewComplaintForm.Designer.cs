
namespace CollegeComplaintsSystem
{
    partial class ReviewComplaintForm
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
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtAdminResponse = new System.Windows.Forms.TextBox();
            this.btnInReview = new System.Windows.Forms.Button();
            this.btnResolve = new System.Windows.Forms.Button();
            this.btnReject = new System.Windows.Forms.Button();
            this.lblUserID = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(202, 21);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ReadOnly = true;
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(567, 66);
            this.txtDescription.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("SimSun", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(8, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(188, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Student\'s Complaint:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("SimSun", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(8, 144);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(161, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Admin\'s Response:";
            // 
            // txtAdminResponse
            // 
            this.txtAdminResponse.Location = new System.Drawing.Point(202, 144);
            this.txtAdminResponse.Multiline = true;
            this.txtAdminResponse.Name = "txtAdminResponse";
            this.txtAdminResponse.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAdminResponse.Size = new System.Drawing.Size(422, 143);
            this.txtAdminResponse.TabIndex = 3;
            // 
            // btnInReview
            // 
            this.btnInReview.Location = new System.Drawing.Point(164, 381);
            this.btnInReview.Name = "btnInReview";
            this.btnInReview.Size = new System.Drawing.Size(107, 37);
            this.btnInReview.TabIndex = 4;
            this.btnInReview.Text = "Mark as \'In Review\'";
            this.btnInReview.UseVisualStyleBackColor = true;
            this.btnInReview.Click += new System.EventHandler(this.btnInReview_Click);
            // 
            // btnResolve
            // 
            this.btnResolve.Location = new System.Drawing.Point(375, 381);
            this.btnResolve.Name = "btnResolve";
            this.btnResolve.Size = new System.Drawing.Size(90, 37);
            this.btnResolve.TabIndex = 5;
            this.btnResolve.Text = "Mark as \'Resolved\'";
            this.btnResolve.UseVisualStyleBackColor = true;
            this.btnResolve.Click += new System.EventHandler(this.btnResolve_Click);
            // 
            // btnReject
            // 
            this.btnReject.Location = new System.Drawing.Point(563, 381);
            this.btnReject.Name = "btnReject";
            this.btnReject.Size = new System.Drawing.Size(83, 37);
            this.btnReject.TabIndex = 6;
            this.btnReject.Text = "Reject Complaint";
            this.btnReject.UseVisualStyleBackColor = true;
            this.btnReject.Click += new System.EventHandler(this.btnReject_Click);
            // 
            // lblUserID
            // 
            this.lblUserID.AutoSize = true;
            this.lblUserID.Font = new System.Drawing.Font("SimSun", 12F, System.Drawing.FontStyle.Bold);
            this.lblUserID.Location = new System.Drawing.Point(12, 49);
            this.lblUserID.Name = "lblUserID";
            this.lblUserID.Size = new System.Drawing.Size(107, 16);
            this.lblUserID.TabIndex = 7;
            this.lblUserID.Text = "Loading....";
            // 
            // ReviewComplaintForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblUserID);
            this.Controls.Add(this.btnReject);
            this.Controls.Add(this.btnResolve);
            this.Controls.Add(this.btnInReview);
            this.Controls.Add(this.txtAdminResponse);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtDescription);
            this.Name = "ReviewComplaintForm";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.ReviewComplaintForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtAdminResponse;
        private System.Windows.Forms.Button btnInReview;
        private System.Windows.Forms.Button btnResolve;
        private System.Windows.Forms.Button btnReject;
        private System.Windows.Forms.Label lblUserID;
    }
}