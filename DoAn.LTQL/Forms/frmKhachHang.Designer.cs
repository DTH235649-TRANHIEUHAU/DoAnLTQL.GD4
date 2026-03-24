namespace DoAn.LTQL.Forms
{
	partial class frmKhachHang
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
			clmID = new DataGridViewTextBoxColumn();
			clmHoVaTen = new DataGridViewTextBoxColumn();
			clmDT = new DataGridViewTextBoxColumn();
			clmDC = new DataGridViewTextBoxColumn();
			groupBox1 = new GroupBox();
			btnXuat = new Button();
			btnThoat = new Button();
			btnNhap = new Button();
			btnXoa = new Button();
			btnTimKiem = new Button();
			btnHuyBo = new Button();
			btnSua = new Button();
			btnLuu = new Button();
			btnThem = new Button();
			txtDienThoai = new TextBox();
			txtDiaChi = new TextBox();
			txtHoVaTen = new TextBox();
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
			groupBox2.Location = new Point(0, 179);
			groupBox2.Name = "groupBox2";
			groupBox2.Size = new Size(1123, 401);
			groupBox2.TabIndex = 3;
			groupBox2.TabStop = false;
			groupBox2.Text = "Danh sách khách hàng";
			// 
			// dataGridView
			// 
			dataGridView.AllowUserToAddRows = false;
			dataGridView.AllowUserToDeleteRows = false;
			dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridView.Columns.AddRange(new DataGridViewColumn[] { clmID, clmHoVaTen, clmDT, clmDC });
			dataGridView.Dock = DockStyle.Fill;
			dataGridView.Location = new Point(3, 27);
			dataGridView.MultiSelect = false;
			dataGridView.Name = "dataGridView";
			dataGridView.RowHeadersWidth = 62;
			dataGridView.Size = new Size(1117, 371);
			dataGridView.TabIndex = 0;
			// 
			// clmID
			// 
			clmID.HeaderText = "ID";
			clmID.MinimumWidth = 8;
			clmID.Name = "clmID";
			// 
			// clmHoVaTen
			// 
			clmHoVaTen.HeaderText = "Họ và Tên";
			clmHoVaTen.MinimumWidth = 8;
			clmHoVaTen.Name = "clmHoVaTen";
			// 
			// clmDT
			// 
			clmDT.HeaderText = "Điện thoại";
			clmDT.MinimumWidth = 8;
			clmDT.Name = "clmDT";
			// 
			// clmDC
			// 
			clmDC.HeaderText = "Địa chỉ";
			clmDC.MinimumWidth = 8;
			clmDC.Name = "clmDC";
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(btnXuat);
			groupBox1.Controls.Add(btnThoat);
			groupBox1.Controls.Add(btnNhap);
			groupBox1.Controls.Add(btnXoa);
			groupBox1.Controls.Add(btnTimKiem);
			groupBox1.Controls.Add(btnHuyBo);
			groupBox1.Controls.Add(btnSua);
			groupBox1.Controls.Add(btnLuu);
			groupBox1.Controls.Add(btnThem);
			groupBox1.Controls.Add(txtDienThoai);
			groupBox1.Controls.Add(txtDiaChi);
			groupBox1.Controls.Add(txtHoVaTen);
			groupBox1.Controls.Add(label3);
			groupBox1.Controls.Add(label2);
			groupBox1.Controls.Add(label1);
			groupBox1.Location = new Point(0, -4);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(1123, 204);
			groupBox1.TabIndex = 2;
			groupBox1.TabStop = false;
			groupBox1.Text = "Thông tin khách hàng";
			// 
			// btnXuat
			// 
			btnXuat.Location = new Point(1005, 110);
			btnXuat.Name = "btnXuat";
			btnXuat.Size = new Size(112, 34);
			btnXuat.TabIndex = 11;
			btnXuat.Text = "Xuất";
			btnXuat.UseVisualStyleBackColor = true;
			// 
			// btnThoat
			// 
			btnThoat.Location = new Point(887, 110);
			btnThoat.Name = "btnThoat";
			btnThoat.Size = new Size(112, 34);
			btnThoat.TabIndex = 11;
			btnThoat.Text = "Thoát";
			btnThoat.UseVisualStyleBackColor = true;
			btnThoat.Click += btnThoat_Click;
			// 
			// btnNhap
			// 
			btnNhap.Location = new Point(1005, 70);
			btnNhap.Name = "btnNhap";
			btnNhap.Size = new Size(112, 34);
			btnNhap.TabIndex = 10;
			btnNhap.Text = "Nhập";
			btnNhap.UseVisualStyleBackColor = true;
			// 
			// btnXoa
			// 
			btnXoa.ForeColor = Color.Red;
			btnXoa.Location = new Point(769, 110);
			btnXoa.Name = "btnXoa";
			btnXoa.Size = new Size(112, 34);
			btnXoa.TabIndex = 8;
			btnXoa.Text = "Xóa";
			btnXoa.UseVisualStyleBackColor = true;
			btnXoa.Click += btnXoa_Click;
			// 
			// btnTimKiem
			// 
			btnTimKiem.Location = new Point(1005, 30);
			btnTimKiem.Name = "btnTimKiem";
			btnTimKiem.Size = new Size(112, 34);
			btnTimKiem.TabIndex = 9;
			btnTimKiem.Text = "Tìm kiếm";
			btnTimKiem.UseVisualStyleBackColor = true;
			// 
			// btnHuyBo
			// 
			btnHuyBo.Location = new Point(887, 70);
			btnHuyBo.Name = "btnHuyBo";
			btnHuyBo.Size = new Size(112, 34);
			btnHuyBo.TabIndex = 10;
			btnHuyBo.Text = "Hủy bỏ";
			btnHuyBo.UseVisualStyleBackColor = true;
			btnHuyBo.Click += btnHuyBo_Click;
			// 
			// btnSua
			// 
			btnSua.Location = new Point(769, 70);
			btnSua.Name = "btnSua";
			btnSua.Size = new Size(112, 34);
			btnSua.TabIndex = 7;
			btnSua.Text = "Sửa";
			btnSua.UseVisualStyleBackColor = true;
			// 
			// btnLuu
			// 
			btnLuu.Location = new Point(887, 30);
			btnLuu.Name = "btnLuu";
			btnLuu.Size = new Size(112, 34);
			btnLuu.TabIndex = 9;
			btnLuu.Text = "Lưu";
			btnLuu.UseVisualStyleBackColor = true;
			btnLuu.Click += btnLuu_Click;
			// 
			// btnThem
			// 
			btnThem.Location = new Point(769, 30);
			btnThem.Name = "btnThem";
			btnThem.Size = new Size(112, 34);
			btnThem.TabIndex = 6;
			btnThem.Text = "Thêm";
			btnThem.UseVisualStyleBackColor = true;
			btnThem.Click += btnThem_Click;
			// 
			// txtDienThoai
			// 
			txtDienThoai.Location = new Point(552, 51);
			txtDienThoai.Name = "txtDienThoai";
			txtDienThoai.Size = new Size(211, 31);
			txtDienThoai.TabIndex = 5;
			// 
			// txtDiaChi
			// 
			txtDiaChi.Location = new Point(169, 101);
			txtDiaChi.Name = "txtDiaChi";
			txtDiaChi.Size = new Size(594, 31);
			txtDiaChi.TabIndex = 4;
			// 
			// txtHoVaTen
			// 
			txtHoVaTen.Location = new Point(169, 48);
			txtHoVaTen.Name = "txtHoVaTen";
			txtHoVaTen.Size = new Size(282, 31);
			txtHoVaTen.TabIndex = 3;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new Point(457, 51);
			label3.Name = "label3";
			label3.Size = new Size(97, 25);
			label3.TabIndex = 2;
			label3.Text = "Điện thoại:";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(74, 101);
			label2.Name = "label2";
			label2.Size = new Size(69, 25);
			label2.TabIndex = 1;
			label2.Text = "Địa chỉ:";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(27, 51);
			label1.Name = "label1";
			label1.Size = new Size(116, 25);
			label1.TabIndex = 0;
			label1.Text = "Họ và tên (*):";
			// 
			// frmKhachHang
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1122, 596);
			Controls.Add(groupBox2);
			Controls.Add(groupBox1);
			Name = "frmKhachHang";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Khách Hàng";
			Load += frmKhachHang_Load;
			groupBox2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			ResumeLayout(false);
		}

		#endregion

		private GroupBox groupBox2;
		private DataGridView dataGridView;
		private DataGridViewTextBoxColumn clmID;
		private DataGridViewTextBoxColumn clmHoVaTen;
		private DataGridViewTextBoxColumn clmDT;
		private DataGridViewTextBoxColumn clmDC;
		private GroupBox groupBox1;
		private Button btnXuat;
		private Button btnThoat;
		private Button btnNhap;
		private Button btnXoa;
		private Button btnTimKiem;
		private Button btnHuyBo;
		private Button btnSua;
		private Button btnLuu;
		private Button btnThem;
		private TextBox txtDienThoai;
		private TextBox txtDiaChi;
		private TextBox txtHoVaTen;
		private Label label3;
		private Label label2;
		private Label label1;
	}
}