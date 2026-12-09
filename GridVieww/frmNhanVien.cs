using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace GridVieww
{
    public partial class frmNhanVien : Form
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public NhanVien ThongTinNV { get; set; }

        public frmNhanVien()
        {
            InitializeComponent();
            ThongTinNV = new NhanVien();
        }

        public frmNhanVien(NhanVien nvSua) : this()
        {
            ThongTinNV = new NhanVien
            {
                MSNV = nvSua.MSNV,
                TenNV = nvSua.TenNV,
                LuongCB = nvSua.LuongCB
            };
            txtMSNV.Text = ThongTinNV.MSNV;
            txtTenNV.Text = ThongTinNV.TenNV;
            txtLuongCB.Text = ThongTinNV.LuongCB.ToString();
        }

        private void btnDongY_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMSNV.Text) || string.IsNullOrWhiteSpace(txtTenNV.Text))
            {
                MessageBox.Show("Nhập đủ MSNV và Tên nhân viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtLuongCB.Text, out double luong) || luong < 0)
            {
                MessageBox.Show("Lương căn bản phải là số không âm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ThongTinNV.MSNV = txtMSNV.Text.Trim();
            ThongTinNV.TenNV = txtTenNV.Text.Trim();
            ThongTinNV.LuongCB = luong;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}