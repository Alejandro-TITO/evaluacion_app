using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace evaluacion_app
{
    public partial class PricipalFrm : Form
    {
        public PricipalFrm()
        {
            InitializeComponent();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            AutoresFrm autorF = new AutoresFrm();
            autorF.MdiParent = this;
            autorF.Show();
        }
    }
}
