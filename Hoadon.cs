using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BAITAPLON
{
    public partial class Hoadon : Form
    {
        public Hoadon()
        {
            InitializeComponent();
            this.FormClosed += (s, e) => Application.Exit();

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }



        private void btnBack_Click_1(object sender, EventArgs e)
        {
            mainmenu f = new mainmenu();
            f.Show();
            f.StartPosition = FormStartPosition.CenterScreen;
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
