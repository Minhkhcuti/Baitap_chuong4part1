using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bai5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            try
            {
             
                double a = Convert.ToDouble(numA.Value);
                double b = Convert.ToDouble(numB.Value);
                double c = Convert.ToDouble(numC.Value);

                
                txt1.Clear();
                txt2.Clear();

                if (a == 0)
                {
                    if (b == 0)
                    {
                        if (c == 0)
                        {
                            txtKetqua.Text = "Phương trình vô số nghiệm";
                        }
                        else
                        {
                            txtKetqua.Text = "Phương trình vô nghiệm";
                        }
                    }
                    else
                    {
                        double x = -c / b;
                        txtKetqua.Text = "Phương trình có 1 nghiệm";
                        txt1.Text = x.ToString("0.##");
                    }
                }
                else
                {
                    double delta = b * b - 4 * a * c;

                  
                    if (delta < 0)
                    {
                        txtKetqua.Text = "Phương trình vô nghiệm";
                    }
                    else if (Math.Abs(delta) < 1e-10)
                    {
                        double x = -b / (2 * a);
                        txtKetqua.Text = "Phương trình có nghiệm kép";
                        txt1.Text = x.ToString("0.##");
                        txt2.Text = x.ToString("0.##");
                    }
                    else
                    {
                        double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                        double x2 = (-b - Math.Sqrt(delta)) / (2 * a);

                        txtKetqua.Text = "Phương trình có 2 nghiệm phân biệt";
                        txt1.Text = x1.ToString("0.##");
                        txt2.Text = x2.ToString("0.##");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Có lỗi xảy ra!\nChi tiết: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void btn2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
