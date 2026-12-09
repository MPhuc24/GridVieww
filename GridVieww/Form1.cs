using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace GridVieww
{
    public partial class Form1 : Form
    {
        private BindingList<NhanVien> dsNV = new BindingList<NhanVien>();

        public Form1()
        {
            InitializeComponent();
            CauHinhGridView();
            DuLieuMau();
        }

        private void CauHinhGridView()
        {
            GridView.DataSource = dsNV;
            GridView.AutoGenerateColumns = false;
            GridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            GridView.MultiSelect = false;
            GridView.AllowUserToAddRows = false;
            GridView.ReadOnly = true;

            GridView.Columns.Clear();

            DataGridViewTextBoxColumn c1 = new DataGridViewTextBoxColumn();
            c1.DataPropertyName = "MSNV";
            c1.HeaderText = "MSNV";
            c1.Width = 100;
            GridView.Columns.Add(c1);

            DataGridViewTextBoxColumn c2 = new DataGridViewTextBoxColumn();
            c2.DataPropertyName = "TenNV";
            c2.HeaderText = "Tên NV";
            c2.Width = 220;
            GridView.Columns.Add(c2);

            DataGridViewTextBoxColumn c3 = new DataGridViewTextBoxColumn();
            c3.DataPropertyName = "LuongCB";
            c3.HeaderText = "Lương CB";
            c3.Width = 140;
            GridView.Columns.Add(c3);
        }

        private void DuLieuMau()
        {
            dsNV.Add(new NhanVien
            {
                MSNV = "NV001",
                TenNV = "Nguyễn Thị Thu Hiền",
                LuongCB = 8500000
            });
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using (frmNhanVien f = new frmNhanVien())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    dsNV.Add(f.ThongTinNV);
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (GridView.CurrentRow == null || GridView.CurrentRow.Index < 0)
            {
                MessageBox.Show("Chọn nhân viên cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int idx = GridView.CurrentRow.Index;
            using (frmNhanVien f = new frmNhanVien(dsNV[idx]))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    dsNV[idx] = f.ThongTinNV;
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (GridView.CurrentRow == null || GridView.CurrentRow.Index < 0)
            {
                MessageBox.Show("Chọn nhân viên cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int idx = GridView.CurrentRow.Index;
            DialogResult kq = MessageBox.Show(
                "Xóa nhân viên " + dsNV[idx].TenNV + "?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (kq == DialogResult.Yes)
            {
                dsNV.RemoveAt(idx);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}