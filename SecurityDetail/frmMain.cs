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
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void btnToContract_Click(object sender, EventArgs e)
        {
            frmContract contractForm = new frmContract();
            contractForm.ShowDialog();
        }

        private void btnToApplication_Click(object sender, EventArgs e)
        {
            frmAppplication applicantForm = new frmApplication();
            applicantForm.ShowDialog();
        }

        private void btnToAdmin_Click(object sender, EventArgs e)
        {
            frmAdmin adminView = new frmAdmin();
            adminWindow.ShowDialog();
        }
    }
}
