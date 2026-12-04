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
    public partial class frmAdmin : Form
    {
        private frmMain firstForm; 
        public frmAdmin()
        {
            InitializeComponent();
        }

        private void frmAdmin_Load(object sender, EventArgs e)
        {
            firstForm = (frmMain)this.Owner;
        }

        private void btnToAppsAV_Click(object sender, EventArgs e)
        {
            frmAppsAdminView appsAdminView = new frmAppsAdminView();
            appsAdminView.ShowDialog();
        }

        private void btnToContractsAV_Click(object sender, EventArgs e)
        {
            frmContractAdminView contractsAdminView = new frmContractAdminView();
            contractsAdminView.ShowDialog();
        }

        private void btnToPersonnelDB_Click(object sender, EventArgs e)
        {
            frmPersonnelAdminView personnelAdminView = new frmPersonnelAdminView();
            personnelAdminView.ShowDialog();
        }
    }
}
