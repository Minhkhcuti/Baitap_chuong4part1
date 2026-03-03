using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bai3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            cbBcn.Items.Add("CNTT");
            cbBcn.Items.Add("HTTTQL");
            cbBcn.Items.Add("Ngân hàng");
            cbBcn.Items.Add("Tài chính");

            cbBcn.DropDownStyle = ComboBoxStyle.DropDownList;
        }
        private void btnnhap_Click(object sender, EventArgs e)
        {
            string maSV = txtmsv.Text;
            string hoTen = txttsv.Text;
            DateTime ngaySinh = dtpns.Value;
            string chuyenNganh = cbBcn.Text;
            double diem;

            if (!double.TryParse(txtdtb.Text, out diem))
            {
                MessageBox.Show("Điểm phải là số!");
                return;
            }

            SinhVienChuyenNganh sv = new SinhVienChuyenNganh(
                maSV, hoTen, ngaySinh, chuyenNganh, diem);

            lblkq.Text = sv.GetInfor();
        }
        private void txtdtb_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) &&
                e.KeyChar != '.' &&
                e.KeyChar != (char)8)
            {
                e.Handled = true;
            }
        }
    }
}
