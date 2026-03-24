using DoAn.LTQL.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BC = BCrypt.Net.BCrypt;

namespace DoAn.LTQL.Forms
{
	public partial class frmNhanVien : Form
	{

		QLBHDbContext context = new QLBHDbContext();
		bool xuLyThem = false;
		int id;

		private void BatTatChucNang(bool giaTri)
		{
			btnLuu.Enabled = btnHuyBo.Enabled = giaTri;
			txtHoVaTen.Enabled = txtDienThoai.Enabled = txtDiaChi.Enabled = giaTri;
			txtTenDangNhap.Enabled = txtMatKhau.Enabled = cboQuyenHan.Enabled = giaTri;
			btnThem.Enabled = btnSua.Enabled = btnXoa.Enabled = !giaTri;
		}

		public frmNhanVien()
		{
			InitializeComponent();
		}

		private void frmNhanVien_Load(object sender, EventArgs e)
		{
			BatTatChucNang(false);
			var ds = context.NhanVien.ToList();
			BindingSource bin = new BindingSource { DataSource = ds };

			dataGridView.DataSource = bin;
			// Binding các ô nhập liệu
			txtHoVaTen.DataBindings.Clear();
			txtHoVaTen.DataBindings.Add("Text", bin, "HoVaTen", false, DataSourceUpdateMode.Never);
			txtTenDangNhap.DataBindings.Clear();
			txtTenDangNhap.DataBindings.Add("Text", bin, "TenDangNhap", false, DataSourceUpdateMode.Never);
			cboQuyenHan.DataBindings.Clear();
			// Index 0 là Quản lý (True), Index 1 là Nhân viên (False)
			cboQuyenHan.DataBindings.Add("SelectedIndex", bin, "QuyenHan", true, DataSourceUpdateMode.Never);
		}

		private void btnLuu_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtHoVaTen.Text) || string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
			{
				MessageBox.Show("Vui lòng nhập đầy đủ thông tin bắt buộc!", "Lỗi");
				return;
			}

			if (xuLyThem) // Thêm mới
			{
				NhanVien nv = new NhanVien();
				nv.HoVaTen = txtHoVaTen.Text;
				nv.TenDangNhap = txtTenDangNhap.Text;
				nv.MatKhau = BC.HashPassword(txtMatKhau.Text); // Mã hóa ở đây
				nv.QuyenHan = (cboQuyenHan.SelectedIndex == 0);
				context.NhanVien.Add(nv);
			}
			else // Cập nhật
			{
				NhanVien nv = context.NhanVien.Find(id);
				if (nv != null)
				{
					nv.HoVaTen = txtHoVaTen.Text;
					nv.TenDangNhap = txtTenDangNhap.Text;
					nv.QuyenHan = (cboQuyenHan.SelectedIndex == 0);
					// Nếu có nhập mật khẩu mới thì mới đổi
					if (!string.IsNullOrWhiteSpace(txtMatKhau.Text))
						nv.MatKhau = BC.HashPassword(txtMatKhau.Text);
				}
			}
			context.SaveChanges();
			frmNhanVien_Load(sender, e);
		}

		private void btnThem_Click(object sender, EventArgs e)
		{
			xuLyThem = true;
			BatTatChucNang(true);
			txtHoVaTen.Clear(); txtTenDangNhap.Clear(); txtMatKhau.Clear();
		}

		private void btnSua_Click(object sender, EventArgs e)
		{
			xuLyThem = false;
			BatTatChucNang(true);
			id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);
		}

		private void btnXoa_Click(object sender, EventArgs e)
		{
			string tenNV = txtHoVaTen.Text;

			if (MessageBox.Show("Ní có chắc là muốn xóa nhân viên [" + tenNV + "] không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				try
				{
					// Lấy ID từ dòng đang chọn trên lưới
					id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());

					// Tìm nhân viên trong CSDL
					var nv = context.NhanVien.Find(id);
					if (nv != null)
					{
						context.NhanVien.Remove(nv); // Lệnh xóa
						context.SaveChanges(); // Lưu vào DB

						MessageBox.Show("Đã xóa xong nhân viên " + tenNV, "Thông báo");
						frmNhanVien_Load(sender, e); // Load lại danh sách cho sạch
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("Lỗi rồi ní ơi: " + ex.Message, "Lỗi");
				}
			}
		}

		private void btnHuyBo_Click(object sender, EventArgs e)
		{
			frmNhanVien_Load(sender, e);
		}

		private void btnThoat_Click(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}
