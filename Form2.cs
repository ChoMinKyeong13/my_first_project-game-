using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Imaging;

namespace project_Solo
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void btn_person1_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            this.Hide();
            form3.Show();
        }



        private void btn_person2_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            this.Hide();
            form4.Show();
        }

        private void btn_person1_MouseEnter(object sender, EventArgs e)
        {
            btn_person1.Cursor = Cursors.Hand;
        }

        private void btn_person1_MouseLeave(object sender, EventArgs e)
        {
            btn_person1.Cursor = Cursors.Default;
        }

        private void btn_person2_MouseEnter(object sender, EventArgs e)
        {
            btn_person2.Cursor = Cursors.Hand;
        }

        private void btn_person2_MouseLeave(object sender, EventArgs e)
        {
            btn_person2.Cursor = Cursors.Default;
        }
    }
}
