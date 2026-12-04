using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SecurityDetail
{
    public partial class frmApplication : Form
    {
        private frmMain firstForm;
        public frmApplication()
        {
            InitializeComponent();
        }
        private void frmApplication_Load(object sender, EventArgs e)
        {
            firstForm = (frmMain)this.Owner;
        }

        private void btnSubmitApp_Click(object sender, EventArgs e)
        {
            // 1. Validate required text and combo inputs
            if (string.IsNullOrWhiteSpace(txtAppName.Text) || cboBodyType.SelectedIndex == -1)
            {
                MessageBox.Show("Please enter a Full Name and select a Body Type.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Parse numeric fields safely
            if (!int.TryParse(txtAppAge.Text.Trim(), out int age) ||
                !double.TryParse(txtAppHeight.Text.Trim(), out double heightCm) ||
                !double.TryParse(txtAppWeight.Text.Trim(), out double weightLb) ||
                !int.TryParse(txtYears.Text.Trim(), out int yearsExp))
            {
                MessageBox.Show("Age, Height, Weight, and Years of Experience must be valid numbers.", "Invalid Number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Collect all checked CheckBoxes inside gboAppSkills into a comma-separated string
            var checkedSkills = gboAppSkills.Controls
                .OfType<CheckBox>()
                .Where(cb => cb.Checked)
                .Select(cb => cb.Text);
            string relevantSkills = string.Join(", ", checkedSkills);

            // 4. Handle optional Affiliations (store DBNull.Value if left blank)
            string affiliations = txtAffiliation.Text.Trim();
            object affiliationsParam = string.IsNullOrEmpty(affiliations) ? (object)DBNull.Value : affiliations;

            // 5. Connection string (assumes Applications.accdb is in your bin\Debug or bin\x64\Debug folder)
            string connString = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=Applications.accdb;";

            // Notice [Personnel ID#] is omitted because Access AutoNumber generates it automatically.
            // Brackets are required around column names with spaces or symbols (#, (, )).
            string sql = @"INSERT INTO ApplicantDetails 
                   ([FullName], [Age], [HeightCM], [WeightLB], [BodyType], [RelevantSkills], [YearsOfExperience], [Affiliations]) 
                   VALUES (?, ?, ?, ?, ?, ?, ?, ?)";

            try
            {
                using (OleDbConnection conn = new OleDbConnection(connString))
                using (OleDbCommand cmd = new OleDbCommand(sql, conn))
                {
                    // Parameters MUST match the exact order of the columns above
                    cmd.Parameters.AddWithValue("@FullName", txtAppName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Age", age);
                    cmd.Parameters.AddWithValue("@Height", heightCm);
                    cmd.Parameters.AddWithValue("@Weight", weightLb);
                    cmd.Parameters.AddWithValue("@BodyType", cboBodyType.Text);
                    cmd.Parameters.AddWithValue("@RelevantSkills", relevantSkills);
                    cmd.Parameters.AddWithValue("@YearsExp", yearsExp);
                    cmd.Parameters.AddWithValue("@Affiliations", affiliationsParam);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Personnel record added successfully!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //ClearForm();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving record: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
