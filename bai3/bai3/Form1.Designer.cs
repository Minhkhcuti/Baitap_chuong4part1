namespace bai3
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
            this.lblmsv = new System.Windows.Forms.Label();
            this.txtmsv = new System.Windows.Forms.TextBox();
            this.txttsv = new System.Windows.Forms.TextBox();
            this.txtdtb = new System.Windows.Forms.TextBox();
            this.lbltsv = new System.Windows.Forms.Label();
            this.txtns = new System.Windows.Forms.Label();
            this.lblcn = new System.Windows.Forms.Label();
            this.lbldtb = new System.Windows.Forms.Label();
            this.lblkq = new System.Windows.Forms.Label();
            this.btnnhap = new System.Windows.Forms.Button();
            this.dtpns = new System.Windows.Forms.DateTimePicker();
            this.cbBcn = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // lblmsv
            // 
            this.lblmsv.AutoSize = true;
            this.lblmsv.Location = new System.Drawing.Point(106, 67);
            this.lblmsv.Name = "lblmsv";
            this.lblmsv.Size = new System.Drawing.Size(81, 16);
            this.lblmsv.TabIndex = 0;
            this.lblmsv.Text = "Mã sinh viên";
            // 
            // txtmsv
            // 
            this.txtmsv.Location = new System.Drawing.Point(225, 64);
            this.txtmsv.Name = "txtmsv";
            this.txtmsv.Size = new System.Drawing.Size(154, 22);
            this.txtmsv.TabIndex = 1;
            // 
            // txttsv
            // 
            this.txttsv.Location = new System.Drawing.Point(225, 106);
            this.txttsv.Name = "txttsv";
            this.txttsv.Size = new System.Drawing.Size(154, 22);
            this.txttsv.TabIndex = 2;
            // 
            // txtdtb
            // 
            this.txtdtb.Location = new System.Drawing.Point(225, 220);
            this.txtdtb.Name = "txtdtb";
            this.txtdtb.Size = new System.Drawing.Size(154, 22);
            this.txtdtb.TabIndex = 4;
            // 
            // lbltsv
            // 
            this.lbltsv.AutoSize = true;
            this.lbltsv.Location = new System.Drawing.Point(106, 106);
            this.lbltsv.Name = "lbltsv";
            this.lbltsv.Size = new System.Drawing.Size(86, 16);
            this.lbltsv.TabIndex = 7;
            this.lbltsv.Text = "Tên sinh viên";
            // 
            // txtns
            // 
            this.txtns.AutoSize = true;
            this.txtns.Location = new System.Drawing.Point(106, 140);
            this.txtns.Name = "txtns";
            this.txtns.Size = new System.Drawing.Size(67, 16);
            this.txtns.TabIndex = 8;
            this.txtns.Text = "Ngày sinh";
            // 
            // lblcn
            // 
            this.lblcn.AutoSize = true;
            this.lblcn.Location = new System.Drawing.Point(106, 178);
            this.lblcn.Name = "lblcn";
            this.lblcn.Size = new System.Drawing.Size(92, 16);
            this.lblcn.TabIndex = 9;
            this.lblcn.Text = "Chuyên ngành";
            // 
            // lbldtb
            // 
            this.lbldtb.AutoSize = true;
            this.lbldtb.Location = new System.Drawing.Point(106, 223);
            this.lbldtb.Name = "lbldtb";
            this.lbldtb.Size = new System.Drawing.Size(98, 16);
            this.lbldtb.TabIndex = 10;
            this.lbldtb.Text = "Điểm trung bình";
            // 
            // lblkq
            // 
            this.lblkq.AutoSize = true;
            this.lblkq.Location = new System.Drawing.Point(106, 319);
            this.lblkq.Name = "lblkq";
            this.lblkq.Size = new System.Drawing.Size(52, 16);
            this.lblkq.TabIndex = 11;
            this.lblkq.Text = "Kết quả";
            // 
            // btnnhap
            // 
            this.btnnhap.Location = new System.Drawing.Point(225, 272);
            this.btnnhap.Name = "btnnhap";
            this.btnnhap.Size = new System.Drawing.Size(82, 26);
            this.btnnhap.TabIndex = 12;
            this.btnnhap.Text = "Nhập";
            this.btnnhap.UseVisualStyleBackColor = true;
            this.btnnhap.Click += new System.EventHandler(this.btnnhap_Click);
            // 
            // dtpns
            // 
            this.dtpns.Location = new System.Drawing.Point(225, 140);
            this.dtpns.Name = "dtpns";
            this.dtpns.Size = new System.Drawing.Size(200, 22);
            this.dtpns.TabIndex = 13;
            // 
            // cbBcn
            // 
            this.cbBcn.FormattingEnabled = true;
            this.cbBcn.Location = new System.Drawing.Point(225, 175);
            this.cbBcn.Name = "cbBcn";
            this.cbBcn.Size = new System.Drawing.Size(150, 24);
            this.cbBcn.TabIndex = 14;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.cbBcn);
            this.Controls.Add(this.dtpns);
            this.Controls.Add(this.btnnhap);
            this.Controls.Add(this.lblkq);
            this.Controls.Add(this.lbldtb);
            this.Controls.Add(this.lblcn);
            this.Controls.Add(this.txtns);
            this.Controls.Add(this.lbltsv);
            this.Controls.Add(this.txtdtb);
            this.Controls.Add(this.txttsv);
            this.Controls.Add(this.txtmsv);
            this.Controls.Add(this.lblmsv);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblmsv;
        private System.Windows.Forms.TextBox txtmsv;
        private System.Windows.Forms.TextBox txttsv;
        private System.Windows.Forms.TextBox txtdtb;
        private System.Windows.Forms.Label lbltsv;
        private System.Windows.Forms.Label txtns;
        private System.Windows.Forms.Label lblcn;
        private System.Windows.Forms.Label lbldtb;
        private System.Windows.Forms.Label lblkq;
        private System.Windows.Forms.Button btnnhap;
        private System.Windows.Forms.DateTimePicker dtpns;
        private System.Windows.Forms.ComboBox cbBcn;
    }
}

