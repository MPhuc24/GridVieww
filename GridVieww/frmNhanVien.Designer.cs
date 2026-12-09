namespace GridVieww
{
    partial class frmNhanVien
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtMSNV = new TextBox();
            txtTenNV = new TextBox();
            txtLuongCB = new TextBox();
            btnDongY = new Button();
            btnBoQua = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 28);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 0;
            label1.Text = "MSNV";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 90);
            label2.Name = "label2";
            label2.Size = new Size(104, 20);
            label2.TabIndex = 1;
            label2.Text = "Ten Nhan Vien";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 172);
            label3.Name = "label3";
            label3.Size = new Size(106, 20);
            label3.TabIndex = 2;
            label3.Text = "Luong can ban";
            // 
            // txtMSNV
            // 
            txtMSNV.Location = new Point(148, 28);
            txtMSNV.Name = "txtMSNV";
            txtMSNV.Size = new Size(234, 27);
            txtMSNV.TabIndex = 3;
            // 
            // txtTenNV
            // 
            txtTenNV.Location = new Point(148, 90);
            txtTenNV.Name = "txtTenNV";
            txtTenNV.Size = new Size(234, 27);
            txtTenNV.TabIndex = 4;
            // 
            // txtLuongCB
            // 
            txtLuongCB.Location = new Point(148, 165);
            txtLuongCB.Name = "txtLuongCB";
            txtLuongCB.Size = new Size(234, 27);
            txtLuongCB.TabIndex = 6;
            // 
            // btnDongY
            // 
            btnDongY.Location = new Point(48, 232);
            btnDongY.Name = "btnDongY";
            btnDongY.Size = new Size(114, 64);
            btnDongY.TabIndex = 7;
            btnDongY.Text = "Dong Y";
            btnDongY.UseVisualStyleBackColor = true;
            btnDongY.Click += btnDongY_Click;
            // 
            // btnBoQua
            // 
            btnBoQua.Location = new Point(281, 232);
            btnBoQua.Name = "btnBoQua";
            btnBoQua.Size = new Size(117, 64);
            btnBoQua.TabIndex = 8;
            btnBoQua.Text = "Bo Qua";
            btnBoQua.UseVisualStyleBackColor = true;
            btnBoQua.Click += btnBoQua_Click;
            // 
            // frmNhanVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBoQua);
            Controls.Add(btnDongY);
            Controls.Add(txtLuongCB);
            Controls.Add(txtTenNV);
            Controls.Add(txtMSNV);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmNhanVien";
            Text = "Nhân viên";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtMSNV;
        private TextBox txtTenNV;
        private TextBox txtLuongCB;
        private Button btnDongY;
        private Button btnBoQua;
    }
}