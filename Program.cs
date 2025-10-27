using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;


public class MyToDo
{
    public string TenCongViec { get; set; } = "";
    public int DoUuTien { get; set; }
    public string MoTa { get; set; } = "";
    public string TrangThai { get; set; } = "";

    public MyToDo() { }

    public MyToDo(string tencongviec, int douutien, string mota, string trangthai)
    {
        TenCongViec = tencongviec;
        DoUuTien = douutien;
        MoTa = mota;
        TrangThai = trangthai;
    }

    public void HienThiThongTin()
    {
        Console.WriteLine($"Tên công việc: {TenCongViec}");
        Console.WriteLine($"Độ ưu tiên: {DoUuTien}");
        Console.WriteLine($"Mô tả công việc: {MoTa}");
        Console.WriteLine($"Trạng thái: {TrangThai}");
        Console.WriteLine("---------------------------------");
    }
}

class Program
{
    static List<MyToDo> danhsach = new List<MyToDo>();

    static string BoDau(string s)
    {
        string temp = s.Normalize(NormalizationForm.FormD);
        Regex regex = new Regex("\\p{IsCombiningDiacriticalMarks}+");
        return regex.Replace(temp, "").ToLower();
    }

    static void NhapDanhSach()
    {
        while (true)
        {
            Console.Write("Nhập số lượng công việc cần khai báo: ");
            string? SL_input = Console.ReadLine();
            int soluong;
            if (int.TryParse(SL_input, out soluong) && soluong > 0)
            {
                for (int i = 0; i < soluong; i++)
                {
                    Console.WriteLine($"Nhập công việc thứ {i + 1}");

                    // Nhập tên công việc.
                    string? ten;
                    do
                    {
                        Console.Write("Tên công việc: ");
                        ten = Console.ReadLine();
                    } while (string.IsNullOrWhiteSpace(ten));

                    // Nhập độ ưu tiên.
                    int douutien;
                    while (true)
                    {
                        Console.Write("Độ ưu tiên (1-5): ");
                        string? UT_input = Console.ReadLine();
                        if (int.TryParse(UT_input, out douutien) && douutien >= 1 && douutien <= 5)
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Độ ưu tiên phải là số nguyên từ 1 đến 5.");
                        }
                    }

                    // Nhập mô tả công việc.
                    string? mota;
                    do
                    {
                        Console.Write("Mô tả công việc: ");
                        mota = Console.ReadLine();
                    } while (string.IsNullOrWhiteSpace(mota));

                    // Nhập trạng thái thực hiện công việc.
                    string trangthai = NhapTrangThai();


                    danhsach.Add(new MyToDo(ten, douutien, mota, trangthai));
                }
                Console.WriteLine("\nNhập danh sách công việc thành công!\n");
                break;
            }
            else
            {
                Console.WriteLine("Giá trị nhập không hợp lệ! Vui lòng nhập một số nguyên dương.\n");
            }
        }
    }

    static string NhapTrangThai()
    {
        while (true)
        {
            Console.Write("Trạng thái (Chưa làm / Đang làm / Đã xong): ");
            string? trangthai = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(trangthai))
            {
                Console.WriteLine("Trạng thái không được để trống! Vui lòng nhập lại.\n");
                continue;
            }
            string tt = trangthai.ToLowerInvariant();
            if (tt == "chưa làm" || tt == "chua lam") return "Chưa làm";
            if (tt == "đang làm" || tt == "dang lam") return "Đang làm";
            if (tt == "đã xong" || tt == "da xong") return "Đã xong";
            Console.WriteLine("Trạng thái không hợp lệ! Chỉ được nhập: Chưa làm / Đang làm / Đã xong.\n");
        }
    }

    static void HienThiDanhSach()
    {
        Console.WriteLine("\n====== DANH SÁCH CÔNG VIỆC ======");
        if (danhsach.Count == 0)
        {
            Console.WriteLine("Không có công việc nào trong danh sách.\n");
            return;
        }
        for (int i = 0; i < danhsach.Count; i++)
        {
            Console.WriteLine($"--- Công việc số {i + 1} ---");
            danhsach[i].HienThiThongTin();
        }
    }

    static void XoaCongViec()
    {

        if (danhsach.Count == 0)
        {
            Console.WriteLine("Danh sách công việc hiện đang rỗng, không có gì để xóa.");
            return;
        }
        Console.WriteLine("\n====== XÓA CÔNG VIỆC ======");
        Console.WriteLine($"Hiện có {danhsach.Count} công việc.");
        int vitri;
        while (true)
        {
            Console.Write($"Nhập vị trí công việc muốn xóa (1 - {danhsach.Count}): ");
            string? VT_input = Console.ReadLine();
            if (int.TryParse(VT_input, out vitri) && vitri >= 1 && vitri <= danhsach.Count)
            {
                break;
            }
            else
            {
                Console.WriteLine("Vị trí không hợp lệ. Vui lòng nhập lại.");
            }
        }
        danhsach.RemoveAt(vitri - 1);
        Console.WriteLine("Thành công!\n");
    }

    static void CapNhatTrangThai()
    {
        if (danhsach.Count == 0)
        {
            Console.WriteLine("Danh sách rỗng, không có gì để cập nhật.");
            return;
        }
        Console.WriteLine("\n===== CẬP NHẬT TRẠNG THÁI CÔNG VIỆC =====");
        Console.WriteLine($"Hiện có {danhsach.Count} công việc.");
        int vitri;
        while (true)
        {
            Console.Write($"Nhập vị trí công việc muốn cập nhật (1 - {danhsach.Count}): ");
            string? VT_input = Console.ReadLine();
            if (int.TryParse(VT_input, out vitri) && vitri >= 1 && vitri <= danhsach.Count)
            {
                break;
            }
            else
            {
                Console.WriteLine("Vị trí không hợp lệ. Vui lòng nhập lại!");
            }
        }
        string trangthai = NhapTrangThai();
        danhsach[vitri - 1].TrangThai = trangthai;
        Console.WriteLine("Thành công!\n");
    }

    static void TimKiemTheoTen()
    {
        if (danhsach.Count == 0)
        {
            Console.WriteLine("Danh sách rỗng!");
            return;
        }
        Console.Write("\nNhập tên công việc cần tìm: ");
        string? tukhoa = Console.ReadLine();
        if (string.IsNullOrEmpty(tukhoa))
        {
            Console.WriteLine("Không được để trống!\n");
            return;
        }
        Console.WriteLine($"\nKết quả tìm kiếm với từ khóa: \"{tukhoa}\"");
        bool timThay = false;
        for (int i = 0; i < danhsach.Count; i++)
        {
            if (BoDau(danhsach[i].TenCongViec).Contains(BoDau(tukhoa)))

            {
                Console.WriteLine($"--- Công việc số {i + 1} ---");
                danhsach[i].HienThiThongTin();
                timThay = true;
            }
        }
        if (!timThay)
        {
            Console.WriteLine("Không tìm thấy công việc nào phù hợp!\n");
        }
    }

    static void HienThiTheoUuTien()
    {
        Console.WriteLine("\n===== DANH SÁCH THEO ĐỘ ƯU TIÊN GIẢM DẦN =====");
        if (danhsach.Count == 0)
        {
            Console.WriteLine("Không có công việc nào trong danh sách!\n");
            return;
        }
        var danhSachSapXep = danhsach.OrderByDescending(cv => cv.DoUuTien).ToList();
        for (int i = 0; i < danhSachSapXep.Count; i++)
        {
            Console.WriteLine($"--- Công việc số {i + 1} ---");
            danhSachSapXep[i].HienThiThongTin();
        }
    }

    static void Main(string[] args)
    {
        Console.WriteLine("---CHƯƠNG TRÌNH QUẢN LÝ CÔNG VIỆC---");
        NhapDanhSach();
        while (true)
        {
            Console.WriteLine("\n===== MENU QUẢN LÝ CÔNG VIỆC =====");
            Console.WriteLine("1. Nhập danh sách công việc");
            Console.WriteLine("2. Hiển thị toàn bộ danh sách công việc");
            Console.WriteLine("3. Xóa công việc theo vị trí");
            Console.WriteLine("4. Cập nhật trạng thái công việc theo vị trí");
            Console.WriteLine("5. Tìm kiếm công việc theo tên");
            Console.WriteLine("6. Hiển thị danh sách theo độ ưu tiên giảm dần");
            Console.WriteLine("7. Thoát chương trình");
            Console.Write("Mời bạn chọn chức năng (1-7): ");
            string? chon = Console.ReadLine();
            Console.WriteLine();
            switch (chon)
            {
                case "1": NhapDanhSach(); break;
                case "2": HienThiDanhSach(); break;
                case "3": XoaCongViec(); break;
                case "4": CapNhatTrangThai(); break;
                case "5": TimKiemTheoTen(); break;
                case "6": HienThiTheoUuTien(); break;
                case "7":
                    Console.WriteLine("Chương trình kết thúc. Tạm biệt!");
                    return;
                default:
                    Console.WriteLine("Lựa chọn không hợp lệ. Vui lòng chọn lại.\n");
                    break;
            }
        }
    }
}