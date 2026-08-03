
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
namespace project_Solo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_start_MouseEnter(object sender, EventArgs e)
        {

            btn_start.Cursor = Cursors.Hand;

        }

        private void btn_start_MouseLeave(object sender, EventArgs e)
        {
            btn_start.Cursor = Cursors.Default;
        }

        private void btn_start_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            this.Hide();
            form2.Show();
        }

        private void btn_setting_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            this.Hide();
            form3.Show();
        }

        private void btn_setting_MouseEnter(object sender, EventArgs e)
        {
            btn_setting.Cursor = Cursors.Hand;
        }

        private void btn_setting_MouseLeave(object sender, EventArgs e)
        {
            btn_setting.Cursor = Cursors.Default;
        }

        private void btn_shop_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            this.Hide();
            form4.Show();
        }

        private void btn_shop_MouseEnter(object sender, EventArgs e)
        {
            btn_shop.Cursor = Cursors.Hand;
        }

        private void btn_shop_MouseLeave(object sender, EventArgs e)
        {
            btn_shop.Cursor = Cursors.Default;
        }
    }
}
