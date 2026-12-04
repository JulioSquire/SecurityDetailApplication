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
            // 1. Validate required fields
            if (!int.TryParse(txtAppAge.Text.Trim(), out int age) ||
          !double.TryParse(txtAppHeight.Text.Trim(), out double heightCm) ||
          !double.TryParse(txtAppWeight.Text.Trim(), out double weightLb) ||
          !int.TryParse(txtYears.Text.Trim(), out int yearsExp))
            {
                MessageBox.Show("Age, Height, Weight, and Years of Experience must be valid numbers.", "Invalid Number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Collect all checked CheckBoxes inside gboAppSkills into a string
            var checkedSkills = gboAppSkills.Controls
          .OfType<CheckBox>()
          .Where(cb => cb.Checked)
          .Select(cb => cb.Text);
            string relevantSkills = string.Join(", ", checkedSkills);

            Applicant newApplicant = new Applicant(
              txtAppName.Text.Trim(),
              age,
              heightCm,
              weightLb,
              cboBodyType.Text,
              relevantSkills,
              yearsExp,
              txtAffiliation.Text.Trim()
            );

            if (firstForm.AppSystem.AddApplicant(newApplicant, out string errorMessage))
            {
                MessageBox.Show("Personnel record added successfully!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
            }
            else
            {
                MessageBox.Show(errorMessage, "Error Saving Record", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void ClearForm()
        {
            txtAppName.Clear();
            txtAppAge.Clear();
            txtAppHeight.Clear();
            txtAppWeight.Clear();
            cboBodyType.SelectedIndex = -1;
            txtYears.Clear();
            txtAffiliation.Clear();

            foreach (CheckBox cb in gboAppSkills.Controls.OfType<CheckBox>())
            {
                cb.Checked = false;
            }

            txtAppName.Focus();
        }
    }
}
