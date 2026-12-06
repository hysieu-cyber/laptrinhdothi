using System;
using System.Collections.Generic;
using System.Text;

namespace NhomEuler;

// Thành viên 5: tích hợp chương trình, xuất kết quả và kiểm thử đầu cuối.
public class Program
{
    private static void XuatHanhTrinh(string tieuDe, List<int>? hanhTrinh)
    {
        if (hanhTrinh == null)
        {
            Console.WriteLine($"Không tìm thấy {tieuDe.ToLower()}.");
            return;
        }

        if (hanhTrinh.Count == 0)
        {
            Console.WriteLine("Đồ thị không có cạnh.");
            return;
        }

        Console.WriteLine(tieuDe + ":");
        Console.WriteLine(string.Join(" -> ", hanhTrinh));
    }

    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("CHƯƠNG TRÌNH TÌM ĐƯỜNG ĐI VÀ CHU TRÌNH EULER");
        Console.Write("Nhập tên tệp dữ liệu đồ thị: ");
        string tenTep = Console.ReadLine() ?? string.Empty;

        if (!DocTepDoThi.DocMaTranKe(tenTep, out DoThi doThi, out string loi))
        {
            Console.WriteLine("Không đọc được dữ liệu: " + loi);
            return;
        }

        Console.WriteLine("Đã đọc thành công dữ liệu đồ thị.\n");
        KiemTraVaHienThiDoThi.XuatMaTranKe(doThi);

        if (!KiemTraVaHienThiDoThi.KiemTraMaTranKeHopLe(doThi))
        {
            Console.WriteLine("Ma trận kề không hợp lệ vì đường chéo chính khác 0.");
            return;
        }

        if (!KiemTraVaHienThiDoThi.KiemTraDoThiVoHuong(doThi))
        {
            Console.WriteLine("Đồ thị có hướng; chương trình này xử lý đồ thị vô hướng.");
            return;
        }

        Console.WriteLine($"Số cạnh của đồ thị: {KiemTraVaHienThiDoThi.DemSoCanh(doThi)}");
        Console.WriteLine();
        LienThongVaBacDinh.XuatCacThanhPhanLienThong(doThi);
        Console.WriteLine();

        List<int>? chuTrinh = ThuatToanEuler.TimChuTrinhEuler(doThi);
        if (chuTrinh != null)
        {
            XuatHanhTrinh("Chu trình Euler", chuTrinh);
            return;
        }

        List<int>? duongDi = ThuatToanEuler.TimDuongDiEuler(doThi);
        XuatHanhTrinh("Đường đi Euler", duongDi);
    }
}
