namespace EduReg.Core;

public static class TinhDiem
{
    public static double TinhDiemTB(double[] diem, int[] tinChi)
    {
        ArgumentNullException.ThrowIfNull(diem);
        ArgumentNullException.ThrowIfNull(tinChi);

        if (diem.Length != tinChi.Length)
        {
            throw new ArgumentException("So luong diem va tin chi phai bang nhau.");
        }

        if (diem.Length == 0)
        {
            return 0;
        }

        double tongDiemCoTrongSo = 0;
        int tongTinChi = 0;
        for (int i = 0; i < diem.Length; i++)
        {
            tongDiemCoTrongSo += diem[i] * tinChi[i];
            tongTinChi += tinChi[i];
        }

        if (tongTinChi == 0)
        {
            return 0;
        }

        return Math.Round(tongDiemCoTrongSo / tongTinChi, 2, MidpointRounding.AwayFromZero);
    }
}
