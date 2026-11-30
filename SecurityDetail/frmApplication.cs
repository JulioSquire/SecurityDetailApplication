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
    }
}
