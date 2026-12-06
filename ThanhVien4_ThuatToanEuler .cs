using System.Collections.Generic;

namespace NhomEuler;

// Thành viên 4: thuật toán đệ quy và Stack để tìm Euler.
public static class ThuatToanEuler
{
    // Giữ đúng tư tưởng TimDuongDi: xóa cạnh, gọi đệ quy rồi Push đỉnh.
    private static void TimDuongDi(int dinh, DoThi doThiTam, Stack<int> nganXep)
    {
        for (int dinhKe = 0; dinhKe < doThiTam.SoDinh; dinhKe++)
        {
            while (doThiTam.MaTranKe[dinh, dinhKe] != 0)
            {
                doThiTam.MaTranKe[dinh, dinhKe]--;
                doThiTam.MaTranKe[dinhKe, dinh]--;
                TimDuongDi(dinhKe, doThiTam, nganXep);
            }
        }
        nganXep.Push(dinh);
    }

    private static bool DaXoaHetCanh(DoThi doThiTam)
    {
        for (int i = 0; i < doThiTam.SoDinh; i++)
            for (int j = 0; j < doThiTam.SoDinh; j++)
                if (doThiTam.MaTranKe[i, j] != 0)
                    return false;
        return true;
    }

    public static List<int>? TimChuTrinhEuler(DoThi doThi)
    {
        if (!LienThongVaBacDinh.LienThongTrenCacDinhCoCanh(doThi))
            return null;

        int dinhBatDau = -1;
        for (int i = 0; i < doThi.SoDinh; i++)
        {
            int bac = LienThongVaBacDinh.BacDinh(doThi, i);
            if (bac % 2 != 0) return null;
            if (dinhBatDau == -1 && bac > 0) dinhBatDau = i;
        }

        if (dinhBatDau == -1) return new List<int>();

        DoThi doThiTam = doThi.TaoBanSao();
        Stack<int> nganXep = new();
        TimDuongDi(dinhBatDau, doThiTam, nganXep);
        if (!DaXoaHetCanh(doThiTam)) return null;

        List<int> chuTrinh = new();
        while (nganXep.Count > 0) chuTrinh.Add(nganXep.Pop());
        if (chuTrinh.Count < 2 || chuTrinh[0] != chuTrinh[^1]) return null;
        return chuTrinh;
    }

    public static List<int>? TimDuongDiEuler(DoThi doThi)
    {
        if (!LienThongVaBacDinh.LienThongTrenCacDinhCoCanh(doThi))
            return null;

        List<int> dinhBacLe = LienThongVaBacDinh.LayDanhSachDinhBacLe(doThi);
        if (dinhBacLe.Count != 2) return null;

        DoThi doThiTam = doThi.TaoBanSao();
        Stack<int> nganXep = new();
        TimDuongDi(dinhBacLe[0], doThiTam, nganXep);
        if (!DaXoaHetCanh(doThiTam)) return null;

        List<int> duongDi = new();
        while (nganXep.Count > 0) duongDi.Add(nganXep.Pop());
        if (duongDi.Count < 2 || duongDi[0] == duongDi[^1]) return null;
        return duongDi;
    }
}