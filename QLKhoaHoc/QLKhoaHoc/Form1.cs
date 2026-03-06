using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLKhoaHoc
{
    public partial class Formload : Form
    {
        public Formload()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            panel2.Width += 7;

            int maxPicLeft = this.Width - pictureBox1.Width;
            pictureBox1.Left = Math.Min(panel2.Left + panel2.Width - pictureBox1.Width - 10, maxPicLeft);

            if (panel2.Width >= 825)
            {
                timer1.Stop();
                DangNhap dangNhap = new DangNhap();
                dangNhap.Show();
                this.Hide();
            }
        }
    }
}
