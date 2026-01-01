using BUS;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace BTKTCK
{
    public partial class Form1 : Form
    {
        private readonly SachService sachService = new SachService();

        public Form1()
        {
            InitializeComponent();
            // Thiết lập DataGridView lấp đầy chiều ngang
            dgvSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // Sự kiện Load Form
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                // Chỉ cần gọi một hàm nạp dữ liệu duy nhất
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi khởi động: " + ex.Message);
            }
        }

        // Hàm dùng chung để nạp lại toàn bộ dữ liệu lên giao diện
        private void LoadData()
        {
            // 1. Nạp ComboBox
            var listLoai = sachService.GetAllLoai();
            cboLoaiSach.DataSource = listLoai;
            cboLoaiSach.DisplayMember = "TenLoai";
            cboLoaiSach.ValueMember = "MaLoai";

            // 2. Nạp DataGridView
            BindGrid(sachService.GetAll());
        }

        private void BindGrid(List<Sach> listSach)
        {
            dgvSach.Rows.Clear();
            foreach (var item in listSach)
            {
                int index = dgvSach.Rows.Add();
                dgvSach.Rows[index].Cells[0].Value = item.MaSach;
                dgvSach.Rows[index].Cells[1].Value = item.TenSach;
                dgvSach.Rows[index].Cells[2].Value = item.NamXB;
                dgvSach.Rows[index].Cells[3].Value = item.LoaiSach?.TenLoai;
            }
        }

        // --- CÁC SỰ KIỆN NÚT BẤM ---

        // Nút Thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Kiểm tra đầu vào cơ bản
                if (string.IsNullOrEmpty(txtMaSach.Text) || string.IsNullOrEmpty(txtTenSach.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                    return;
                }

                // 2. Tạo đối tượng sách từ Giao diện
                Sach s = new Sach()
                {
                    MaSach = txtMaSach.Text,        // Đây là khóa chính để EF phân biệt Thêm hay Sửa
                    TenSach = txtTenSach.Text,
                    NamXB = int.Parse(txtNamXB.Text),
                    MaLoai = (int)cboLoaiSach.SelectedValue
                };

                // 3. Gọi BUS để xử lý xuống CSDL
                sachService.InsertUpdate(s);

                // 4. Cập nhật lại GridView để thấy thay đổi ngay lập tức
                List<Sach> dsSach = sachService.GetAll();
                BindGrid(dsSach);

                MessageBox.Show("Thao tác dữ liệu thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }


        // Nút Xóa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            var dr = MessageBox.Show("Bạn có muốn xóa không?", "Xác nhận", MessageBoxButtons.YesNo);
            if (dr == DialogResult.Yes)
            {
                sachService.Delete(txtMaSach.Text);
                LoadData();
                MessageBox.Show("Xóa thành công!");
            }
        
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem đã chọn loại sách chưa
                if (cboLoaiSach.SelectedValue == null) return;

                // Tạo đối tượng sách từ thông tin trên giao diện
                Sach s = new Sach()
                {
                    MaSach = txtMaSach.Text, // Mã này phải khớp với mã dưới DataGridView
                    TenSach = txtTenSach.Text,
                    NamXB = int.Parse(txtNamXB.Text),
                    MaLoai = (int)cboLoaiSach.SelectedValue
                };

                // Gọi hàm Update đã sửa ở trên
                sachService.UpdateSach(s);

                // Nạp lại dữ liệu lên bảng
                BindGrid(sachService.GetAll());

                MessageBox.Show("Cập nhật dữ liệu cũ thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // --- HÀM HỖ TRỢ ---

        // Kiểm tra ràng buộc dữ liệu đầu vào
        private bool CheckInput()
        {
            if (string.IsNullOrWhiteSpace(txtMaSach.Text) || string.IsNullOrWhiteSpace(txtTenSach.Text) || string.IsNullOrWhiteSpace(txtNamXB.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return false;
            }

            if (txtMaSach.Text.Length != 6)
            {
                MessageBox.Show("Mã sách phải có đúng 6 ký tự!");
                return false;
            }

            if (!int.TryParse(txtNamXB.Text, out _))
            {
                MessageBox.Show("Năm xuất bản phải là số!");
                return false;
            }

            return true;
        }

        // Làm trống các ô nhập liệu
        private void ResetForm()
        {
            txtMaSach.Clear();
            txtTenSach.Clear();
            txtNamXB.Clear();
            if (cboLoaiSach.Items.Count > 0) cboLoaiSach.SelectedIndex = 0;
        }

        // Sự kiện Click vào dòng trên lưới
        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSach.Rows[e.RowIndex];
                txtMaSach.Text = row.Cells[0].Value?.ToString();
                txtTenSach.Text = row.Cells[1].Value?.ToString();
                txtNamXB.Text = row.Cells[2].Value?.ToString();
                cboLoaiSach.Text = row.Cells[3].Value?.ToString();
            }
        }

        private void thốngKêSáchTheoNămToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Tạo mới Form báo cáo
            frmThongKe f = new frmThongKe();

            // Gán phím tắt Ctrl + P cho chức năng này trong Properties của MenuStrip
            f.ShowDialog();
        }
    }
}