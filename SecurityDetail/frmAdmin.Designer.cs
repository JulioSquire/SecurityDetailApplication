namespace SecurityDetail
{
    partial class frmAdmin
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
            this.btnToAppsAV = new System.Windows.Forms.Button();
            this.btnToContractsAV = new System.Windows.Forms.Button();
            this.btnToPersonnelDB = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnToAppsAV
            // 
            this.btnToAppsAV.BackColor = System.Drawing.Color.CadetBlue;
            this.btnToAppsAV.Font = new System.Drawing.Font("Yu Gothic Medium", 10F, System.Drawing.FontStyle.Bold);
            this.btnToAppsAV.Location = new System.Drawing.Point(205, 117);
            this.btnToAppsAV.Name = "btnToAppsAV";
            this.btnToAppsAV.Size = new System.Drawing.Size(242, 72);
            this.btnToAppsAV.TabIndex = 12;
            this.btnToAppsAV.Text = "View Current Applications";
            this.btnToAppsAV.UseVisualStyleBackColor = false;
            this.btnToAppsAV.Click += new System.EventHandler(this.btnToAppsAV_Click);
            // 
            // btnToContractsAV
            // 
            this.btnToContractsAV.BackColor = System.Drawing.Color.CadetBlue;
            this.btnToContractsAV.Font = new System.Drawing.Font("Yu Gothic Medium", 10F, System.Drawing.FontStyle.Bold);
            this.btnToContractsAV.Location = new System.Drawing.Point(205, 220);
            this.btnToContractsAV.Name = "btnToContractsAV";
            this.btnToContractsAV.Size = new System.Drawing.Size(242, 72);
            this.btnToContractsAV.TabIndex = 13;
            this.btnToContractsAV.Text = "View Current Contracts";
            this.btnToContractsAV.UseVisualStyleBackColor = false;
            this.btnToContractsAV.Click += new System.EventHandler(this.btnToContractsAV_Click);
            // 
            // btnToPersonnelDB
            // 
            this.btnToPersonnelDB.BackColor = System.Drawing.Color.CadetBlue;
            this.btnToPersonnelDB.Font = new System.Drawing.Font("Yu Gothic Medium", 10F, System.Drawing.FontStyle.Bold);
            this.btnToPersonnelDB.Location = new System.Drawing.Point(205, 323);
            this.btnToPersonnelDB.Name = "btnToPersonnelDB";
            this.btnToPersonnelDB.Size = new System.Drawing.Size(242, 72);
            this.btnToPersonnelDB.TabIndex = 14;
            this.btnToPersonnelDB.Text = "View Current Personnel";
            this.btnToPersonnelDB.UseVisualStyleBackColor = false;
            this.btnToPersonnelDB.Click += new System.EventHandler(this.btnToPersonnelDB_Click);
            // 
            // frmAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.ClientSize = new System.Drawing.Size(652, 547);
            this.Controls.Add(this.btnToPersonnelDB);
            this.Controls.Add(this.btnToContractsAV);
            this.Controls.Add(this.btnToAppsAV);
            this.Name = "frmAdmin";
            this.Text = "Sentry Security - Admin Panel";
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnToAppsAV;
        private System.Windows.Forms.Button btnToContractsAV;
        private System.Windows.Forms.Button btnToPersonnelDB;
    }
}