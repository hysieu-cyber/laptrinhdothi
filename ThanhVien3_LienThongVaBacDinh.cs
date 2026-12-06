using System;
using System.Collections.Generic;

namespace NhomEuler;

// Thành viên 3: bậc đỉnh và thành phần liên thông.
public static class LienThongVaBacDinh
{
    // Giữ tư tưởng hàm bacDinh trong mã nguồn ban đầu.
    public static int BacDinh(DoThi doThi, int dinh)
    {
        int bac = 0;
        for (int i = 0; i < doThi.SoDinh; i++)
            bac += doThi.MaTranKe[dinh, i];
        return bac;
    }

    public static List<int> LayDanhSachDinhBacLe(DoThi doThi)
    {
        List<int> danhSach = new();
        for (int i = 0; i < doThi.SoDinh; i++)
            if (BacDinh(doThi, i) % 2 != 0)
                danhSach.Add(i);
        return danhSach;
    }

    // Tách từ DiTimCacDinhLienThong của mã nguồn ban đầu.
    private static void DiTimCacDinhLienThong(
        DoThi doThi,
        int[] nhan,
        int dinh)
    {
        for (int j = 0; j < doThi.SoDinh; j++)
        {
            if (doThi.MaTranKe[dinh, j] != 0 && nhan[j] != nhan[dinh])
            {
                nhan[j] = nhan[dinh];
                DiTimCacDinhLienThong(doThi, nhan, j);
            }
        }
    }

    // Tách từ XetLienThong của mã nguồn ban đầu.
    public static int XetLienThong(DoThi doThi, out int[] nhan)
    {
        nhan = new int[doThi.SoDinh];
        int soThanhPhanLienThong = 0;

        for (int i = 0; i < doThi.SoDinh; i++)
        {
            if (nhan[i] == 0)
            {
                soThanhPhanLienThong++;
                nhan[i] = soThanhPhanLienThong;
                DiTimCacDinhLienThong(doThi, nhan, i);
            }
        }
        return soThanhPhanLienThong;
    }

    public static void XuatCacThanhPhanLienThong(DoThi doThi)
    {
        int soThanhPhan = XetLienThong(doThi, out int[] nhan);
        Console.WriteLine($"Số thành phần liên thông là: {soThanhPhan}");

        for (int thanhPhan = 1; thanhPhan <= soThanhPhan; thanhPhan++)
        {
            Console.Write($"Thành phần liên thông thứ [{thanhPhan}] gồm các đỉnh: ");
            for (int dinh = 0; dinh < doThi.SoDinh; dinh++)
                if (nhan[dinh] == thanhPhan)
                    Console.Write(dinh + " ");
            Console.WriteLine();
        }
    }

    // Khi xét Euler, bỏ qua đỉnh cô lập.
    public static bool LienThongTrenCacDinhCoCanh(DoThi doThi)
    {
        int dinhBatDau = -1;
        for (int i = 0; i < doThi.SoDinh; i++)
            if (BacDinh(doThi, i) > 0)
            {
                dinhBatDau = i;
                break;
            }

        if (dinhBatDau == -1) return true;

        bool[] daTham = new bool[doThi.SoDinh];
        DuyetSau(doThi, dinhBatDau, daTham);

        for (int i = 0; i < doThi.SoDinh; i++)
            if (BacDinh(doThi, i) > 0 && !daTham[i])
                return false;
        return true;
    }

    private static void DuyetSau(DoThi doThi, int dinh, bool[] daTham)
    {
        daTham[dinh] = true;
        for (int j = 0; j < doThi.SoDinh; j++)
            if (doThi.MaTranKe[dinh, j] != 0 && !daTham[j])
                DuyetSau(doThi, j, daTham);
    }
}
