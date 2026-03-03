using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bai1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            toolTip1.SetToolTip(txta, "Nhập số nguyên");
            toolTip1.SetToolTip(txtb, "Nhập số nguyên");
        }
 
        private void txta_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) &&
                !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtb_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) &&
                !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnTong_Click(object sender, EventArgs e)
        {
            if (txta.Text == "" || txtb.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đủ a và b!");
                return;
            }

            int a = int.Parse(txta.Text);
            int b = int.Parse(txtb.Text);

            int min = Math.Min(a, b);
            int max = Math.Max(a, b);

            int tong = 0;

            for (int i = min; i <= max; i++)
            {
                tong += i;
            }

            lblKetQua.Text =
                $"Tổng các số từ {min} đến {max} = {tong}";
        }

        private void btnLamLai_Click(object sender, EventArgs e)
        {
            txta.Clear();
            txtb.Clear();
            lblKetQua.Text = "";

            txtNhapa.Focus();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}