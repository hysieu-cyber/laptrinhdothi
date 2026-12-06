using System;

namespace NhomEuler;

// Thành viên 2: xuất ma trận và kiểm tra dữ liệu đồ thị.
public static class KiemTraVaHienThiDoThi
{
    // Tách từ XuatMaTranKe của mã nguồn ban đầu.
    public static void XuatMaTranKe(DoThi doThi)
    {
        Console.WriteLine($"Số đỉnh của đồ thị là: {doThi.SoDinh}");
        Console.WriteLine("Ma trận kề của đồ thị:");

        for (int i = 0; i < doThi.SoDinh; i++)
        {
            for (int j = 0; j < doThi.SoDinh; j++)
                Console.Write($"{doThi.MaTranKe[i, j],4}");
            Console.WriteLine();
        }
    }

    // Tách từ KiemTraMaTranKeHopLe của mã nguồn ban đầu.
    public static bool KiemTraMaTranKeHopLe(DoThi doThi)
    {
        for (int i = 0; i < doThi.SoDinh; i++)
            if (doThi.MaTranKe[i, i] != 0)
                return false;
        return true;
    }

    // Tách từ KiemTraDoThiVoHuong của mã nguồn ban đầu.
    public static bool KiemTraDoThiVoHuong(DoThi doThi)
    {
        for (int i = 0; i < doThi.SoDinh; i++)
            for (int j = 0; j < doThi.SoDinh; j++)
                if (doThi.MaTranKe[i, j] != doThi.MaTranKe[j, i])
                    return false;
        return true;
    }

    public static int DemSoCanh(DoThi doThi)
    {
        int tong = 0;
        for (int i = 0; i < doThi.SoDinh; i++)
            for (int j = i + 1; j < doThi.SoDinh; j++)
                tong += doThi.MaTranKe[i, j];
        return tong;
    }
}
