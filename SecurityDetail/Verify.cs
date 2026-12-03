using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SecurityDetail
{
    public partial class Verification : Form
    {
        private const string ExpectedAdmin = "11111";
        private const string ExpectedClient = "22222";
        private const string ExpectedPersonnel = "33333";

        public Verification()
        {
            InitializeComponent();
        }

        private void Authenticize()
        {
            if (txtAuthCode.Text == ExpectedAdmin)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            } else if (txtAuthCode.Text == ExpectedClient)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            } else if (txtAuthCode.Text == ExpectedPersonnel)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }


    }
    internal class Verify
    {
    }
}
