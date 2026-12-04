using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SecurityDetail
{
    public partial class frmAppsAdminView : Form
    {
        public frmAppsAdminView()
        {
            InitializeComponent();
        }

        private void frmAppsAdminView_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'applicationsDataSet.ApplicantDetails' table. You can move, or remove it, as needed.
            this.applicantDetailsTableAdapter.Fill(this.applicationsDataSet.ApplicantDetails);

        }
    }
}
