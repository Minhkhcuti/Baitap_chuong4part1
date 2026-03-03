namespace bai1
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.txtNhapa = new System.Windows.Forms.Label();
            this.txtNhapb = new System.Windows.Forms.Label();
            this.lblKetQua = new System.Windows.Forms.Label();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.txta = new System.Windows.Forms.TextBox();
            this.txtb = new System.Windows.Forms.TextBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.SuspendLayout();
            // 
            // txtNhapa
            // 
            this.txtNhapa.AutoSize = true;
            this.txtNhapa.Location = new System.Drawing.Point(73, 60);
            this.txtNhapa.Name = "txtNhapa";
            this.txtNhapa.Size = new System.Drawing.Size(61, 16);
            this.txtNhapa.TabIndex = 0;
            this.txtNhapa.Text = "Nhập a =";
            // 
            // txtNhapb
            // 
            this.txtNhapb.AutoSize = true;
            this.txtNhapb.Location = new System.Drawing.Point(73, 93);
            this.txtNhapb.Name = "txtNhapb";
            this.txtNhapb.Size = new System.Drawing.Size(61, 16);
            this.txtNhapb.TabIndex = 1;
            this.txtNhapb.Text = "Nhập b =";
            // 
            // lblKetQua
            // 
            this.lblKetQua.AutoSize = true;
            this.lblKetQua.Location = new System.Drawing.Point(73, 145);
            this.lblKetQua.Name = "lblKetQua";
            this.lblKetQua.Size = new System.Drawing.Size(159, 16);
            this.lblKetQua.TabIndex = 4;
            this.lblKetQua.Text = " Tổng các số từ a đến b = ";
            
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(166, 195);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(84, 24);
            this.button3.TabIndex = 5;
            this.button3.Text = "Làm lại";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.btnLamLai_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(256, 195);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(84, 24);
            this.button4.TabIndex = 6;
            this.button4.Text = "Thoát";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(76, 195);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(84, 24);
            this.button5.TabIndex = 7;
            this.button5.Text = "Tổng";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.btnTong_Click);
            // 
            // txta
            // 
            this.txta.Location = new System.Drawing.Point(150, 60);
            this.txta.Name = "txta";
            this.txta.Size = new System.Drawing.Size(111, 22);
            this.txta.TabIndex = 8;
            this.toolTip1.SetToolTip(this.txta, "Nhập số nguyên");
            // 
            // txtb
            // 
            this.txtb.Location = new System.Drawing.Point(150, 90);
            this.txtb.Name = "txtb";
            this.txtb.Size = new System.Drawing.Size(111, 22);
            this.txtb.TabIndex = 9;
            this.toolTip1.SetToolTip(this.txtb, "Nhập số nguyên");
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtb);
            this.Controls.Add(this.txta);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.lblKetQua);
            this.Controls.Add(this.txtNhapb);
            this.Controls.Add(this.txtNhapa);
            this.Name = "Form1";
            this.Text = "Chương tình tính tổng";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label txtNhapa;
        private System.Windows.Forms.Label txtNhapb;
        private System.Windows.Forms.Label lblKetQua;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.TextBox txta;
        private System.Windows.Forms.TextBox txtb;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}

