namespace SecurityDetail
{
    partial class frmContract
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
            this.LblContractInst = new System.Windows.Forms.Label();
            this.txtContractName = new System.Windows.Forms.TextBox();
            this.txtContractEmail = new System.Windows.Forms.TextBox();
            this.txtContractNumber = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnFinishContract = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // LblContractInst
            // 
            this.LblContractInst.AutoSize = true;
            this.LblContractInst.BackColor = System.Drawing.Color.CadetBlue;
            this.LblContractInst.Font = new System.Drawing.Font("Yu Gothic Medium", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblContractInst.Location = new System.Drawing.Point(370, 36);
            this.LblContractInst.Name = "LblContractInst";
            this.LblContractInst.Size = new System.Drawing.Size(633, 26);
            this.LblContractInst.TabIndex = 4;
            this.LblContractInst.Text = "Please Fill In All Available Sections For Your Contract Details";
            this.LblContractInst.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // txtContractName
            // 
            this.txtContractName.Location = new System.Drawing.Point(52, 145);
            this.txtContractName.Name = "txtContractName";
            this.txtContractName.Size = new System.Drawing.Size(176, 26);
            this.txtContractName.TabIndex = 5;
            // 
            // txtContractEmail
            // 
            this.txtContractEmail.Location = new System.Drawing.Point(52, 230);
            this.txtContractEmail.Name = "txtContractEmail";
            this.txtContractEmail.Size = new System.Drawing.Size(176, 26);
            this.txtContractEmail.TabIndex = 6;
            // 
            // txtContractNumber
            // 
            this.txtContractNumber.Location = new System.Drawing.Point(52, 317);
            this.txtContractNumber.Name = "txtContractNumber";
            this.txtContractNumber.Size = new System.Drawing.Size(176, 26);
            this.txtContractNumber.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.CadetBlue;
            this.label1.Font = new System.Drawing.Font("Yu Gothic Medium", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(47, 104);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 26);
            this.label1.TabIndex = 8;
            this.label1.Text = "Name:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.CadetBlue;
            this.label2.Font = new System.Drawing.Font("Yu Gothic Medium", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(47, 191);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 26);
            this.label2.TabIndex = 9;
            this.label2.Text = "Email:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.CadetBlue;
            this.label3.Font = new System.Drawing.Font("Yu Gothic Medium", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(47, 278);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(170, 26);
            this.label3.TabIndex = 10;
            this.label3.Text = "Phone Number:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnFinishContract
            // 
            this.btnFinishContract.BackColor = System.Drawing.Color.CadetBlue;
            this.btnFinishContract.Font = new System.Drawing.Font("Yu Gothic Medium", 10F, System.Drawing.FontStyle.Bold);
            this.btnFinishContract.Location = new System.Drawing.Point(1077, 745);
            this.btnFinishContract.Name = "btnFinishContract";
            this.btnFinishContract.Size = new System.Drawing.Size(205, 72);
            this.btnFinishContract.TabIndex = 11;
            this.btnFinishContract.Text = "Finish Contract";
            this.btnFinishContract.UseVisualStyleBackColor = false;
            // 
            // frmContract
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.ClientSize = new System.Drawing.Size(1373, 873);
            this.Controls.Add(this.btnFinishContract);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtContractNumber);
            this.Controls.Add(this.txtContractEmail);
            this.Controls.Add(this.txtContractName);
            this.Controls.Add(this.LblContractInst);
            this.Name = "frmContract";
            this.Text = "Sentry Security - Creating a Contract";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LblContractInst;
        private System.Windows.Forms.TextBox txtContractName;
        private System.Windows.Forms.TextBox txtContractEmail;
        private System.Windows.Forms.TextBox txtContractNumber;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnFinishContract;
    }
}