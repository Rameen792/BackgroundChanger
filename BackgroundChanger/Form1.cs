using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BackgroundChanger
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnRed_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(220, 53, 69);
        }

        private void btnBlue_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(13, 110, 253);
        }

        private void btnGreen_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(25, 135, 84);
        }
    }
}
