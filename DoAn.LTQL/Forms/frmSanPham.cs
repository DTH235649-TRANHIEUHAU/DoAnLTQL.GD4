using DoAn.LTQL.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn.LTQL.Forms
{
	public partial class frmSanPham : Form
	{

		string imagesFolder = Application.StartupPath.Replace("bin\\Debug\\net5.0-windows", "Images");
		QLBHDbContext context = new QLBHDbContext();
		bool xuLyThem = false;
		int id;

		private void BatTatChucNang(bool giaTri)
		{
			btnLuu.Enabled = giaTri;
			btnHuyBo.Enabled = giaTri;

			cboLoaiSanPham.Enabled = giaTri;
			cboHangSanXuat.Enabled = giaTri;
			txtTenSanPham.Enabled = giaTri;
			numSoLuong.Enabled = giaTri;
			numDonGia.Enabled = giaTri;
			txtMoTa.Enabled = giaTri;
			btnDoiAnh.Enabled = giaTri; // Cho phép bấm chọn ảnh khi đang sửa [cite: 485]

			btnThem.Enabled = !giaTri;
			btnSua.Enabled = !giaTri;
			btnXoa.Enabled = !giaTri;
			btnTimKiem.Enabled = !giaTri;
			btnNhap.Enabled = !giaTri;
			btnXuat.Enabled = !giaTri;
		}

		public frmSanPham()
		{
			InitializeComponent();
		}

		public void LayLoaiSanPhamVaoComboBox()
		{
			cboLoaiSanPham.DataSource = context.LoaiSanPham.ToList();
			cboLoaiSanPham.ValueMember = "ID";
			cboLoaiSanPham.DisplayMember = "TenLoai";
		}

		public void LayHangSanXuatVaoComboBox()
		{
			cboHangSanXuat.DataSource = context.HangSanXuat.ToList();
			cboHangSanXuat.ValueMember = "ID";
			cboHangSanXuat.DisplayMember = "TenHangSanXuat";
		}

		private void btnDoiAnh_Click(object sender, EventArgs e)
		{

			OpenFileDialog open = new OpenFileDialog();
			open.Filter = "Tập tin hình ảnh |*.jpg;*.jpeg;*.png;*.gif;*.bmp";
			if (open.ShowDialog() == DialogResult.OK)
			{
				string fileName = Path.GetFileName(open.FileName);
				string fileSavePath = Path.Combine(imagesFolder, fileName);
				File.Copy(open.FileName, fileSavePath, true);
				picHinhAnh.ImageLocation = fileSavePath;
			}
		}

		private void btnLuu_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtTenSanPham.Text))
			{
				MessageBox.Show("Vui lòng nhập tên Sản Phẩm", "Lỗi");
				return;
			}

			if (xuLyThem) // THÊM MỚI
			{
				SanPham sp = new SanPham();
				sp.TenSanPham = txtTenSanPham.Text;
				sp.LoaiSanPhamID = (int)cboLoaiSanPham.SelectedValue;
				sp.HangSanXuatID = (int)cboHangSanXuat.SelectedValue;
				sp.SoLuong = (int)numSoLuong.Value;
				sp.DonGia = (int)numDonGia.Value;
				sp.MoTa = txtMoTa.Text;
				// Chỉ lưu cái tên file ảnh thôi nha ní
				sp.HinhAnh = Path.GetFileName(picHinhAnh.ImageLocation);

				context.SanPham.Add(sp);
			}
			else // CẬP NHẬT
			{
				SanPham sp = context.SanPham.Find(id);
				if (sp != null)
				{
					sp.TenSanPham = txtTenSanPham.Text;
					sp.LoaiSanPhamID = (int)cboLoaiSanPham.SelectedValue;
					sp.HangSanXuatID = (int)cboHangSanXuat.SelectedValue;
					sp.SoLuong = (int)numSoLuong.Value;
					sp.DonGia = (int)numDonGia.Value;
					sp.MoTa = txtMoTa.Text;
					sp.HinhAnh = Path.GetFileName(picHinhAnh.ImageLocation);
				}
			}
			context.SaveChanges();
			frmSanPham_Load(sender, e);
		}

		private void frmSanPham_Load(object sender, EventArgs e)
		{
			BatTatChucNang(false);

			// 2. Nạp dữ liệu vào 2 ComboBox (Loại và Hãng)
			LayLoaiSanPhamVaoComboBox();
			LayHangSanXuatVaoComboBox();

			// 3. Lấy danh sách sản phẩm kèm theo tên Loại và tên Hãng
			// Đoạn Select này giúp hiển thị chữ thay vì hiện mã ID số
			var ds = context.SanPham.Select(r => new DanhSachSanPham
			{
				ID = r.ID,
				TenLoai = r.LoaiSanPham.TenLoai,
				TenHangSanXuat = r.HangSanXuat.TenHangSanXuat,
				TenSanPham = r.TenSanPham,
				SoLuong = r.SoLuong,
				DonGia = r.DonGia,
				HinhAnh = r.HinhAnh,
				MoTa = r.MoTa
			}).ToList();

			// 4. Đổ dữ liệu vào BindingSource để hỗ trợ chọn dòng trên lưới
			BindingSource bin = new BindingSource();
			bin.DataSource = ds;

			// 5. Liên kết các ô nhập liệu với dòng đang chọn trên DataGridView
			txtTenSanPham.DataBindings.Clear();
			txtTenSanPham.DataBindings.Add("Text", bin, "TenSanPham", false, DataSourceUpdateMode.Never);

			txtMoTa.DataBindings.Clear();
			txtMoTa.DataBindings.Add("Text", bin, "MoTa", false, DataSourceUpdateMode.Never);

			numSoLuong.DataBindings.Clear();
			numSoLuong.DataBindings.Add("Value", bin, "SoLuong", false, DataSourceUpdateMode.Never);

			numDonGia.DataBindings.Clear();
			numDonGia.DataBindings.Add("Value", bin, "DonGia", false, DataSourceUpdateMode.Never);

			// 6. Xử lý hiển thị hình ảnh từ thư mục Images
			picHinhAnh.DataBindings.Clear();
			Binding hinhAnhBinding = new Binding("ImageLocation", bin, "HinhAnh", true);
			hinhAnhBinding.Format += (s, ev) =>
			{
				if (ev.Value != null && !string.IsNullOrEmpty(ev.Value.ToString()))
				{
					// Kết hợp đường dẫn thư mục Images với tên file trong DB
					ev.Value = Path.Combine(imagesFolder, ev.Value.ToString());
				}
			};
			picHinhAnh.DataBindings.Add(hinhAnhBinding);

			// 7. Gán nguồn dữ liệu cho DataGridView
			dataGridView.AutoGenerateColumns = false; // Tắt tự tạo cột để mình tự chỉnh
			dataGridView.DataSource = bin;
		}

		private void btnSua_Click(object sender, EventArgs e)
		{
			if (dataGridView.CurrentRow != null)
			{
				xuLyThem = false; // Đánh dấu là đang sửa chứ không phải thêm mới
				BatTatChucNang(true); // Mở khóa các ô nhập liệu

				// Lấy ID từ dòng đang chọn trên DataGridView
				id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
				txtTenSanPham.Focus();
			}
		}

		private void btnXoa_Click(object sender, EventArgs e)
		{
			if (dataGridView.CurrentRow != null)
			{
				string tenSP = txtTenSanPham.Text;
				if (MessageBox.Show("Ní có chắc muốn xóa sản phẩm [" + tenSP + "] không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
					var sp = context.SanPham.Find(id);
					if (sp != null)
					{
						context.SanPham.Remove(sp);
						context.SaveChanges();
						frmSanPham_Load(sender, e); // Load lại danh sách cho sạch
					}
				}
			}
		}

		private void btnHuyBo_Click(object sender, EventArgs e)
		{
			frmSanPham_Load(sender, e);
		}

		private void btnThoat_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void dataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
			if (dataGridView.Columns[e.ColumnIndex].Name == "HinhAnh" && e.Value != null)
			{
				try
				{
					// Kết hợp đường dẫn thư mục Images với tên file lấy từ DB
					string path = Path.Combine(imagesFolder, e.Value.ToString());

					if (File.Exists(path))
					{
						// Lấy hình từ file lên
						Image img = Image.FromFile(path);

						// Ép kích thước hình nhỏ lại (ví dụ 32x32) để nó nằm gọn trong ô lưới
						e.Value = new Bitmap(img, 32, 32);
					}
				}
				catch
				{
					// Nếu hình bị lỗi hoặc không tìm thấy thì bỏ qua, không báo lỗi app
				}
			}
		}
	}
}
