namespace DoAn.LTQL.Forms
{
	partial class frmNhanVien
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
			groupBox2 = new GroupBox();
			dataGridView = new DataGridView();
			ID = new DataGridViewTextBoxColumn();
			HoVaTen = new DataGridViewTextBoxColumn();
			DienThoai = new DataGridViewTextBoxColumn();
			DiaChi = new DataGridViewTextBoxColumn();
			DangNhap = new DataGridViewTextBoxColumn();
			QuyenHan = new DataGridViewTextBoxColumn();
			groupBox1 = new GroupBox();
			cboQuyenHan = new ComboBox();
			btnXuat = new Button();
			btnThoat = new Button();
			btnNhap = new Button();
			btnXoa = new Button();
			btnTimKiem = new Button();
			btnHuyBo = new Button();
			btnSua = new Button();
			btnLuu = new Button();
			btnThem = new Button();
			txtMatKhau = new TextBox();
			txtTenDangNhap = new TextBox();
			txtDiaChi = new TextBox();
			txtDienThoai = new TextBox();
			txtHoVaTen = new TextBox();
			label6 = new Label();
			label5 = new Label();
			label4 = new Label();
			label3 = new Label();
			label2 = new Label();
			label1 = new Label();
			groupBox2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
			groupBox1.SuspendLayout();
			SuspendLayout();
			// 
			// groupBox2
			// 
			groupBox2.Controls.Add(dataGridView);
			groupBox2.Location = new Point(3, 228);
			groupBox2.Name = "groupBox2";
			groupBox2.Size = new Size(1122, 427);
			groupBox2.TabIndex = 3;
			groupBox2.TabStop = false;
			groupBox2.Text = "Danh sách nhân viên";
			// 
			// dataGridView
			// 
			dataGridView.AllowUserToAddRows = false;
			dataGridView.AllowUserToDeleteRows = false;
			dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridView.Columns.AddRange(new DataGridViewColumn[] { ID, HoVaTen, DienThoai, DiaChi, DangNhap, QuyenHan });
			dataGridView.Dock = DockStyle.Fill;
			dataGridView.Location = new Point(3, 27);
			dataGridView.MultiSelect = false;
			dataGridView.Name = "dataGridView";
			dataGridView.RowHeadersWidth = 62;
			dataGridView.Size = new Size(1116, 397);
			dataGridView.TabIndex = 0;
			// 
			// ID
			// 
			ID.HeaderText = "ID";
			ID.MinimumWidth = 8;
			ID.Name = "ID";
			// 
			// HoVaTen
			// 
			HoVaTen.HeaderText = "Họ và tên";
			HoVaTen.MinimumWidth = 8;
			HoVaTen.Name = "HoVaTen";
			// 
			// DienThoai
			// 
			DienThoai.HeaderText = "Điện thoại";
			DienThoai.MinimumWidth = 8;
			DienThoai.Name = "DienThoai";
			// 
			// DiaChi
			// 
			DiaChi.HeaderText = "Địa chỉ";
			DiaChi.MinimumWidth = 8;
			DiaChi.Name = "DiaChi";
			// 
			// DangNhap
			// 
			DangNhap.HeaderText = "Tên đăng nhập";
			DangNhap.MinimumWidth = 8;
			DangNhap.Name = "DangNhap";
			// 
			// QuyenHan
			// 
			QuyenHan.HeaderText = "Quyền hạn";
			QuyenHan.MinimumWidth = 8;
			QuyenHan.Name = "QuyenHan";
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(cboQuyenHan);
			groupBox1.Controls.Add(btnXuat);
			groupBox1.Controls.Add(btnThoat);
			groupBox1.Controls.Add(btnNhap);
			groupBox1.Controls.Add(btnXoa);
			groupBox1.Controls.Add(btnTimKiem);
			groupBox1.Controls.Add(btnHuyBo);
			groupBox1.Controls.Add(btnSua);
			groupBox1.Controls.Add(btnLuu);
			groupBox1.Controls.Add(btnThem);
			groupBox1.Controls.Add(txtMatKhau);
			groupBox1.Controls.Add(txtTenDangNhap);
			groupBox1.Controls.Add(txtDiaChi);
			groupBox1.Controls.Add(txtDienThoai);
			groupBox1.Controls.Add(txtHoVaTen);
			groupBox1.Controls.Add(label6);
			groupBox1.Controls.Add(label5);
			groupBox1.Controls.Add(label4);
			groupBox1.Controls.Add(label3);
			groupBox1.Controls.Add(label2);
			groupBox1.Controls.Add(label1);
			groupBox1.Location = new Point(3, 7);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(1122, 226);
			groupBox1.TabIndex = 2;
			groupBox1.TabStop = false;
			groupBox1.Text = "Thông tin nhân viên";
			// 
			// cboQuyenHan
			// 
			cboQuyenHan.FormattingEnabled = true;
			cboQuyenHan.Items.AddRange(new object[] { "Nhân Viên", "Quản Lý" });
			cboQuyenHan.Location = new Point(560, 159);
			cboQuyenHan.Name = "cboQuyenHan";
			cboQuyenHan.Size = new Size(182, 33);
			cboQuyenHan.TabIndex = 21;
			// 
			// btnXuat
			// 
			btnXuat.Location = new Point(996, 157);
			btnXuat.Name = "btnXuat";
			btnXuat.Size = new Size(112, 34);
			btnXuat.TabIndex = 19;
			btnXuat.Text = "Xuất";
			btnXuat.UseVisualStyleBackColor = true;
			// 
			// btnThoat
			// 
			btnThoat.Location = new Point(878, 157);
			btnThoat.Name = "btnThoat";
			btnThoat.Size = new Size(112, 34);
			btnThoat.TabIndex = 20;
			btnThoat.Text = "Thoát";
			btnThoat.UseVisualStyleBackColor = true;
			btnThoat.Click += btnThoat_Click;
			// 
			// btnNhap
			// 
			btnNhap.Location = new Point(996, 111);
			btnNhap.Name = "btnNhap";
			btnNhap.Size = new Size(112, 34);
			btnNhap.TabIndex = 17;
			btnNhap.Text = "Nhập";
			btnNhap.UseVisualStyleBackColor = true;
			// 
			// btnXoa
			// 
			btnXoa.ForeColor = Color.Red;
			btnXoa.Location = new Point(760, 157);
			btnXoa.Name = "btnXoa";
			btnXoa.Size = new Size(112, 34);
			btnXoa.TabIndex = 14;
			btnXoa.Text = "Xóa";
			btnXoa.UseVisualStyleBackColor = true;
			btnXoa.Click += btnXoa_Click;
			// 
			// btnTimKiem
			// 
			btnTimKiem.Location = new Point(996, 62);
			btnTimKiem.Name = "btnTimKiem";
			btnTimKiem.Size = new Size(112, 34);
			btnTimKiem.TabIndex = 15;
			btnTimKiem.Text = "Tìm kiếm";
			btnTimKiem.UseVisualStyleBackColor = true;
			// 
			// btnHuyBo
			// 
			btnHuyBo.Location = new Point(878, 111);
			btnHuyBo.Name = "btnHuyBo";
			btnHuyBo.Size = new Size(112, 34);
			btnHuyBo.TabIndex = 18;
			btnHuyBo.Text = "Hủy bỏ";
			btnHuyBo.UseVisualStyleBackColor = true;
			btnHuyBo.Click += btnHuyBo_Click;
			// 
			// btnSua
			// 
			btnSua.Location = new Point(760, 111);
			btnSua.Name = "btnSua";
			btnSua.Size = new Size(112, 34);
			btnSua.TabIndex = 13;
			btnSua.Text = "Sửa";
			btnSua.UseVisualStyleBackColor = true;
			btnSua.Click += btnSua_Click;
			// 
			// btnLuu
			// 
			btnLuu.Location = new Point(878, 62);
			btnLuu.Name = "btnLuu";
			btnLuu.Size = new Size(112, 34);
			btnLuu.TabIndex = 16;
			btnLuu.Text = "Lưu";
			btnLuu.UseVisualStyleBackColor = true;
			btnLuu.Click += btnLuu_Click;
			// 
			// btnThem
			// 
			btnThem.Location = new Point(760, 62);
			btnThem.Name = "btnThem";
			btnThem.Size = new Size(112, 34);
			btnThem.TabIndex = 12;
			btnThem.Text = "Thêm";
			btnThem.UseVisualStyleBackColor = true;
			btnThem.Click += btnThem_Click;
			// 
			// txtMatKhau
			// 
			txtMatKhau.Location = new Point(559, 113);
			txtMatKhau.Name = "txtMatKhau";
			txtMatKhau.Size = new Size(183, 31);
			txtMatKhau.TabIndex = 10;
			// 
			// txtTenDangNhap
			// 
			txtTenDangNhap.Location = new Point(559, 63);
			txtTenDangNhap.Name = "txtTenDangNhap";
			txtTenDangNhap.Size = new Size(183, 31);
			txtTenDangNhap.TabIndex = 9;
			// 
			// txtDiaChi
			// 
			txtDiaChi.Location = new Point(144, 162);
			txtDiaChi.Name = "txtDiaChi";
			txtDiaChi.Size = new Size(226, 31);
			txtDiaChi.TabIndex = 8;
			// 
			// txtDienThoai
			// 
			txtDienThoai.Location = new Point(144, 113);
			txtDienThoai.Name = "txtDienThoai";
			txtDienThoai.Size = new Size(226, 31);
			txtDienThoai.TabIndex = 7;
			// 
			// txtHoVaTen
			// 
			txtHoVaTen.Location = new Point(144, 66);
			txtHoVaTen.Name = "txtHoVaTen";
			txtHoVaTen.Size = new Size(226, 31);
			txtHoVaTen.TabIndex = 6;
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Location = new Point(428, 162);
			label6.Name = "label6";
			label6.Size = new Size(125, 25);
			label6.TabIndex = 5;
			label6.Text = "Quyền hạn (*):";
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Location = new Point(440, 113);
			label5.Name = "label5";
			label5.Size = new Size(113, 25);
			label5.TabIndex = 4;
			label5.Text = "Mật khẩu (*):";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Location = new Point(397, 66);
			label4.Name = "label4";
			label4.Size = new Size(156, 25);
			label4.TabIndex = 3;
			label4.Text = "Tên đăng nhập (*):";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new Point(58, 162);
			label3.Name = "label3";
			label3.Size = new Size(69, 25);
			label3.TabIndex = 2;
			label3.Text = "Địa chỉ:";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(30, 113);
			label2.Name = "label2";
			label2.Size = new Size(97, 25);
			label2.TabIndex = 1;
			label2.Text = "Điện thoại:";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(10, 66);
			label1.Name = "label1";
			label1.Size = new Size(117, 25);
			label1.TabIndex = 0;
			label1.Text = "Họ và Tên (*):";
			// 
			// frmNhanVien
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1129, 662);
			Controls.Add(groupBox2);
			Controls.Add(groupBox1);
			Name = "frmNhanVien";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Nhân Viên";
			Load += frmNhanVien_Load;
			groupBox2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			ResumeLayout(false);
		}

		#endregion

		private GroupBox groupBox2;
		private DataGridView dataGridView;
		private DataGridViewTextBoxColumn ID;
		private DataGridViewTextBoxColumn HoVaTen;
		private DataGridViewTextBoxColumn DienThoai;
		private DataGridViewTextBoxColumn DiaChi;
		private DataGridViewTextBoxColumn DangNhap;
		private DataGridViewTextBoxColumn QuyenHan;
		private GroupBox groupBox1;
		private ComboBox cboQuyenHan;
		private Button btnXuat;
		private Button btnThoat;
		private Button btnNhap;
		private Button btnXoa;
		private Button btnTimKiem;
		private Button btnHuyBo;
		private Button btnSua;
		private Button btnLuu;
		private Button btnThem;
		private TextBox txtMatKhau;
		private TextBox txtTenDangNhap;
		private TextBox txtDiaChi;
		private TextBox txtDienThoai;
		private TextBox txtHoVaTen;
		private Label label6;
		private Label label5;
		private Label label4;
		private Label label3;
		private Label label2;
		private Label label1;
	}
}