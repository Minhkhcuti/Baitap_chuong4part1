using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bai4
{
   public partial class Form1 : Form
    {
        double soThuNhat;
        double soThuHai;
        string phepToan;
        public Form1()
        {
            InitializeComponent();
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            txthienthi.Text += "0";
        }
        private void btn1_Click(object sender, EventArgs e)
        {
            txthienthi.Text += "1";
        }
        private void btn2_Click(object sender, EventArgs e)
        {
            txthienthi.Text += "2";
        }
        private void btn3_Click(object sender, EventArgs e)
        {
            txthienthi.Text += "3";
        }
        private void btn4_Click(object sender, EventArgs e)
        {
            txthienthi.Text += "4";
        }
        private void btn5_Click(object sender, EventArgs e)
        {
            txthienthi.Text += "5";
        }
        private void btn6_Click(object sender, EventArgs e)
        {
            txthienthi.Text += "6";
        }
        private void btn7_Click(object sender, EventArgs e)
        {
            txthienthi.Text += "7";
        }
        private void btn8_Click(object sender, EventArgs e)
        {
            txthienthi.Text += "8";
        }
        private void btn9_Click(object sender, EventArgs e)
        {
            txthienthi.Text += "9";
        }

        private void btncong_Click(object sender, EventArgs e)
        {
            soThuNhat = double.Parse(txthienthi.Text);
            phepToan = "+";
            txthienthi.Clear();
        }
        private void btntru_Click(object sender, EventArgs e)
        {
            soThuNhat = double.Parse(txthienthi.Text);
            phepToan = "-";
            txthienthi.Clear();
        }
        private void btnnhan_Click(object sender, EventArgs e)
        {
            soThuNhat = double.Parse(txthienthi.Text);
            phepToan = "*";
            txthienthi.Clear();
        }
        private void btnchia_Click(object sender, EventArgs e)
        {
            soThuNhat = double.Parse(txthienthi.Text);
            phepToan = "/";
            txthienthi.Clear();
        }
        private void btnC_Click(object sender, EventArgs e)
        {
            txthienthi.Clear();
        }
        private void btnvip_Click(object sender, EventArgs e)
        {
            soThuHai = double.Parse(txthienthi.Text);
            double ketQua = 0;

            if (phepToan == "+")
                ketQua = soThuNhat + soThuHai;
            else if (phepToan == "-")
                ketQua = soThuNhat - soThuHai;
            else if (phepToan == "*")
                ketQua = soThuNhat * soThuHai;
            else if (phepToan == "/")
            {
                if (soThuHai == 0)
                {
                    MessageBox.Show("Khong the chia cho 0");
                    return;
                }
                ketQua = soThuNhat / soThuHai;
            }

            txthienthi.Text = ketQua.ToString();
        }
    }
}
