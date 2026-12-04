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
    public partial class frmVerification : Form
    {
        private frmLogIn logOn;

        public frmVerification()
        {
            InitializeComponent();
        }

        private void frmVerification_Load(object sender, EventArgs e)
        {
            logOn = (frmLogIn)this.Owner;
        }
    }
}
