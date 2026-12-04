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
            this.btnToApps = new System.Windows.Forms.Button();
            this.btnToContracts = new System.Windows.Forms.Button();
            this.btnToPersonnelDB = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnToApps
            // 
            this.btnToApps.BackColor = System.Drawing.Color.CadetBlue;
            this.btnToApps.Font = new System.Drawing.Font("Yu Gothic Medium", 10F, System.Drawing.FontStyle.Bold);
            this.btnToApps.Location = new System.Drawing.Point(205, 117);
            this.btnToApps.Name = "btnToApps";
            this.btnToApps.Size = new System.Drawing.Size(242, 72);
            this.btnToApps.TabIndex = 12;
            this.btnToApps.Text = "View Current Applications";
            this.btnToApps.UseVisualStyleBackColor = false;
            this.btnToApps.Click += new System.EventHandler(this.btnToApps_Click);
            // 
            // btnToContracts
            // 
            this.btnToContracts.BackColor = System.Drawing.Color.CadetBlue;
            this.btnToContracts.Font = new System.Drawing.Font("Yu Gothic Medium", 10F, System.Drawing.FontStyle.Bold);
            this.btnToContracts.Location = new System.Drawing.Point(205, 220);
            this.btnToContracts.Name = "btnToContracts";
            this.btnToContracts.Size = new System.Drawing.Size(242, 72);
            this.btnToContracts.TabIndex = 13;
            this.btnToContracts.Text = "View Current Contracts";
            this.btnToContracts.UseVisualStyleBackColor = false;
            this.btnToContracts.Click += new System.EventHandler(this.btnToContracts_Click);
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
            this.Controls.Add(this.btnToContracts);
            this.Controls.Add(this.btnToApps);
            this.Name = "frmAdmin";
            this.Text = "Sentry Security - Admin Panel";
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnToApps;
        private System.Windows.Forms.Button btnToContracts;
        private System.Windows.Forms.Button btnToPersonnelDB;
    }
}