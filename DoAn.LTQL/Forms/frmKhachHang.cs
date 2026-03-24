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

namespace DoAn.LTQL.Forms
{
	public partial class frmKhachHang : Form
	{

		QLBHDbContext context = new QLBHDbContext(); // Khởi tạo ngữ cảnh CSDL
		bool xuLyThem = false; // Biến đánh dấu đang Thêm hay Sửa
		int id;

		private void BatTatChucNang(bool giaTri)
		{
			btnLuu.Enabled = btnHuyBo.Enabled = txtHoVaTen.Enabled = txtDienThoai.Enabled = txtDiaChi.Enabled = giaTri;
			btnThem.Enabled = btnSua.Enabled = btnXoa.Enabled = btnTimKiem.Enabled = btnNhap.Enabled = btnXuat.Enabled = !giaTri;
		}

		public frmKhachHang()
		{
			InitializeComponent();
		}

		private void frmKhachHang_Load(object sender, EventArgs e)
		{
			BatTatChucNang(false); // Khóa các ô nhập liệu khi mới mở
			var ds = context.KhachHang.ToList(); // Lấy dữ liệu từ bảng KhachHang
			BindingSource bin = new BindingSource();
			bin.DataSource = ds;

			// Đổ dữ liệu lên Grid và liên kết với TextBox
			dataGridView.DataSource = bin;
			txtHoVaTen.DataBindings.Clear();
			txtHoVaTen.DataBindings.Add("Text", bin, "HoVaTen", false, DataSourceUpdateMode.Never);
			txtDienThoai.DataBindings.Clear();
			txtDienThoai.DataBindings.Add("Text", bin, "DienThoai", false, DataSourceUpdateMode.Never);
			txtDiaChi.DataBindings.Clear();
			txtDiaChi.DataBindings.Add("Text", bin, "DiaChi", false, DataSourceUpdateMode.Never);
		}

		private void btnThem_Click(object sender, EventArgs e)
		{
			xuLyThem = true; // Đánh dấu đang thực hiện thêm mới [cite: 60, 88]
			BatTatChucNang(true); // Mở khóa các ô nhập liệu [cite: 89]
			txtHoVaTen.Clear(); // Xóa trắng dữ liệu cũ [cite: 90]
			txtDienThoai.Clear();
			txtDiaChi.Clear();
			txtHoVaTen.Focus();
		}

		private void btnLuu_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtHoVaTen.Text))
			{
				MessageBox.Show("Vui lòng nhập họ và tên khách hàng?", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			if (xuLyThem)
			{
				KhachHang kh = new KhachHang();
				kh.HoVaTen = txtHoVaTen.Text;
				kh.DienThoai = txtDienThoai.Text;
				kh.DiaChi = txtDiaChi.Text;
				context.KhachHang.Add(kh);
			}
			else
			{
				KhachHang kh = context.KhachHang.Find(id);
				if (kh != null)
				{
					kh.HoVaTen = txtHoVaTen.Text;
					kh.DienThoai = txtDienThoai.Text;
					kh.DiaChi = txtDiaChi.Text;
					context.KhachHang.Update(kh);
				}
			}
			context.SaveChanges(); // Lưu thay đổi vào CSDL [cite: 116, 126]
			frmKhachHang_Load(sender, e);
		}

		private void btnXoa_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Xác nhận xóa khách hàng " + txtHoVaTen.Text + "?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
				KhachHang kh = context.KhachHang.Find(id);
				if (kh != null)
				{
					context.KhachHang.Remove(kh);
					context.SaveChanges();
					frmKhachHang_Load(sender, e);
				}
			}
		}

		private void btnHuyBo_Click(object sender, EventArgs e)
		{
			frmKhachHang_Load(sender, e);
		}

		private void btnThoat_Click(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}
