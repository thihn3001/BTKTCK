using DAL; // Đảm bảo đã Add Reference sang project DAL
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using System.Data.Entity.Migrations; // Cần thiết để sử dụng hàm AddOrUpdate

namespace BUS
{
    public class SachService
    {
        // Khởi tạo một Context duy nhất dùng chung cho toàn bộ Class
        private Model1 db = new Model1();

        // Lấy toàn bộ danh sách sách kèm thông tin Loại Sách
        public List<Sach> GetAll()
        {
            // Sử dụng .Include để nạp dữ liệu từ bảng LoaiSach (giúp hiển thị TenLoai)
            return db.Sach.Include("LoaiSach").ToList();
        }

        // Lấy danh sách loại sách để đổ vào ComboBox
        public List<LoaiSach> GetAllLoai()
        {
            return db.LoaiSach.ToList();
        }

        // Hàm Thêm hoặc Cập nhật (EF tự dựa vào MaSach để quyết định)
        public void InsertUpdate(Sach s)
        {
            db.Sach.AddOrUpdate(s);
            db.SaveChanges();
        }

        // Hàm Xóa sách theo mã
        public void Delete(string maSach)
        {
            var item = db.Sach.FirstOrDefault(p => p.MaSach == maSach);
            if (item != null)
            {
                db.Sach.Remove(item);
                db.SaveChanges();
            }
        }
        public void UpdateSach(Sach s)
        {
            // 1. Tìm đối tượng cũ đang nằm trong Database dựa trên Mã Sách
            var dbSach = db.Sach.FirstOrDefault(p => p.MaSach == s.MaSach);

            if (dbSach != null)
            {
                // 2. Cập nhật từng cột dữ liệu mới vào đối tượng cũ này
                dbSach.TenSach = s.TenSach;
                dbSach.NamXB = s.NamXB;
                dbSach.MaLoai = s.MaLoai;

                // 3. Lưu thay đổi. EF sẽ tự hiểu đây là lệnh UPDATE
                db.SaveChanges();
            }
        }
        public List<Sach> GetSachSortedByYear()
        {
            // Lấy danh sách sắp xếp giảm dần theo năm xuất bản
            return db.Sach.Include("LoaiSach").OrderByDescending(s => s.NamXB).ToList();
        }
    }
}