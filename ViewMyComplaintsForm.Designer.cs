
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ViewMyComplaintsForm));
            this.dgvMyComplaints = new System.Windows.Forms.DataGridView();
            this.btnBack = new System.Windows.Forms.Button();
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
            // btnBack
            // 
            this.btnBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.Image = ((System.Drawing.Image)(resources.GetObject("btnBack.Image")));
            this.btnBack.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBack.Location = new System.Drawing.Point(40, 433);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(109, 49);
            this.btnBack.TabIndex = 1;
            this.btnBack.Text = "    BACK";
            this.btnBack.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // ViewMyComplaintsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(895, 522);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.dgvMyComplaints);
            this.Name = "ViewMyComplaintsForm";
            this.Text = "My Complaints";
            this.Load += new System.EventHandler(this.ViewMyComplaintsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyComplaints)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvMyComplaints;
        private System.Windows.Forms.Button btnBack;
    }
}