using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace fms
{
    public partial class LP_GANMA_FORM : Form
    {
        public LP_GANMA_FORM()
        {
            InitializeComponent();
        }

        private void OKbutton_Click(object sender, EventArgs e)
        {
            BASE.LP_GAMMA = double.Parse(LpComboBox.Text);
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BASE_ROLLING.LP_GAMMA = double.Parse(LpComboBox.Text);
            Close();
        }
    }
}
