using System;
using System.IO;

namespace NhomEuler;

// Thành viên 1: mô hình đồ thị và đọc tệp ma trận kề.
public class DoThi
{
    public int SoDinh { get; set; }
    public int[,] MaTranKe { get; set; } = new int[0, 0];

    public DoThi TaoBanSao()
    {
        return new DoThi
        {
            SoDinh = SoDinh,
            MaTranKe = (int[,])MaTranKe.Clone()
        };
    }
}

public static class DocTepDoThi
{
    // Tách từ hàm DocMaTranKe của mã nguồn ban đầu.
    public static bool DocMaTranKe(
        string tenTep,
        out DoThi doThi,
        out string thongBaoLoi)
    {
        doThi = new DoThi();
        thongBaoLoi = string.Empty;

        if (!File.Exists(tenTep))
        {
            thongBaoLoi = "Không tìm thấy tệp dữ liệu.";
            return false;
        }

        try
        {
            string[] cacDong = File.ReadAllLines(tenTep);
            if (cacDong.Length == 0)
                throw new Exception("Tệp dữ liệu rỗng.");

            int soDinh = int.Parse(cacDong[0].Trim());
            if (soDinh <= 0)
                throw new Exception("Số đỉnh phải lớn hơn 0.");
            if (cacDong.Length < soDinh + 1)
                throw new Exception("Tệp không đủ số dòng ma trận kề.");

            int[,] maTranKe = new int[soDinh, soDinh];
            for (int i = 0; i < soDinh; i++)
            {
                string[] giaTri = cacDong[i + 1].Split(
                    new[] { ' ', '\t' },
                    StringSplitOptions.RemoveEmptyEntries);

                if (giaTri.Length != soDinh)
                    throw new Exception($"Dòng {i + 2} phải có đúng {soDinh} giá trị.");

                for (int j = 0; j < soDinh; j++)
                {
                    maTranKe[i, j] = int.Parse(giaTri[j]);
                    if (maTranKe[i, j] < 0)
                        throw new Exception("Ma trận kề không được chứa số âm.");
                }
            }

            doThi = new DoThi { SoDinh = soDinh, MaTranKe = maTranKe };
            return true;
        }
        catch (Exception loi)
        {
            thongBaoLoi = loi.Message;
            return false;
        }
    }
}
