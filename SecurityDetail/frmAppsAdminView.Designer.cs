namespace SecurityDetail
{
    partial class frmAppsAdminView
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
            this.components = new System.ComponentModel.Container();
            this.dgvApplicants = new System.Windows.Forms.DataGridView();
            this.applicationsDataSet = new SecurityDetail.ApplicationsDataSet();
            this.applicantDetailsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.applicantDetailsTableAdapter = new SecurityDetail.ApplicationsDataSetTableAdapters.ApplicantDetailsTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.dgvApplicants)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.applicationsDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.applicantDetailsBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvApplicants
            // 
            this.dgvApplicants.AutoGenerateColumns = false;
            this.dgvApplicants.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dgvApplicants.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvApplicants.DataSource = this.applicantDetailsBindingSource;
            this.dgvApplicants.Location = new System.Drawing.Point(138, 66);
            this.dgvApplicants.Name = "dgvApplicants";
            this.dgvApplicants.ReadOnly = true;
            this.dgvApplicants.RowHeadersWidth = 62;
            this.dgvApplicants.RowTemplate.Height = 28;
            this.dgvApplicants.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvApplicants.Size = new System.Drawing.Size(581, 328);
            this.dgvApplicants.TabIndex = 0;
            // 
            // applicationsDataSet
            // 
            this.applicationsDataSet.DataSetName = "ApplicationsDataSet";
            this.applicationsDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // applicantDetailsBindingSource
            // 
            this.applicantDetailsBindingSource.DataMember = "ApplicantDetails";
            this.applicantDetailsBindingSource.DataSource = this.applicationsDataSet;
            // 
            // applicantDetailsTableAdapter
            // 
            this.applicantDetailsTableAdapter.ClearBeforeFill = true;
            // 
            // frmAppsAdminView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.ClientSize = new System.Drawing.Size(881, 661);
            this.Controls.Add(this.dgvApplicants);
            this.Name = "frmAppsAdminView";
            this.Text = "Admin Panel - Personnel Applications";
            this.Load += new System.EventHandler(this.frmAppsAdminView_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvApplicants)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.applicationsDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.applicantDetailsBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvApplicants;
        private ApplicationsDataSet applicationsDataSet;
        private System.Windows.Forms.BindingSource applicantDetailsBindingSource;
        private ApplicationsDataSetTableAdapters.ApplicantDetailsTableAdapter applicantDetailsTableAdapter;
    }
}