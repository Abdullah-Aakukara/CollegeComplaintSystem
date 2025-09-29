
namespace CollegeComplaintsSystem
{
    partial class ViewAllComplaintsForm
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
            this.dgvAllComplaints = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllComplaints)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvAllComplaints
            // 
            this.dgvAllComplaints.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAllComplaints.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllComplaints.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAllComplaints.Location = new System.Drawing.Point(0, 0);
            this.dgvAllComplaints.Name = "dgvAllComplaints";
            this.dgvAllComplaints.ReadOnly = true;
            this.dgvAllComplaints.Size = new System.Drawing.Size(800, 450);
            this.dgvAllComplaints.TabIndex = 0;
            this.dgvAllComplaints.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAllComplaints_CellDoubleClick);
            // 
            // ViewAllComplaintsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvAllComplaints);
            this.Name = "ViewAllComplaintsForm";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.ViewAllComplaintsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllComplaints)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvAllComplaints;
    }
}