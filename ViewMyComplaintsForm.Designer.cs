
namespace CollegeComplaintsSystem
{
    partial class ViewMyComplaintsForm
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
            this.dgvMyComplaints = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyComplaints)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvMyComplaints
            // 
            this.dgvMyComplaints.AllowUserToAddRows = false;
            this.dgvMyComplaints.AllowUserToDeleteRows = false;
            this.dgvMyComplaints.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMyComplaints.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvMyComplaints.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMyComplaints.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMyComplaints.Location = new System.Drawing.Point(0, 0);
            this.dgvMyComplaints.Name = "dgvMyComplaints";
            this.dgvMyComplaints.ReadOnly = true;
            this.dgvMyComplaints.Size = new System.Drawing.Size(895, 522);
            this.dgvMyComplaints.TabIndex = 0;
            // 
            // ViewMyComplaintsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(895, 522);
            this.Controls.Add(this.dgvMyComplaints);
            this.Name = "ViewMyComplaintsForm";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.ViewMyComplaintsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyComplaints)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvMyComplaints;
    }
}