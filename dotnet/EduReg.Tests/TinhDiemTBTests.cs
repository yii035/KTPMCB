using EduReg.Core;
using NUnit.Framework;

namespace EduReg.Tests;

[TestFixture]
public class TinhDiemTBTests
{
    private const double DungSai = 1e-9;

    [Test]
    public void TinhDiemTB_mangRong_traVe0()
    {
        // Arrange
        double[] diem = [];
        int[] tinChi = [];

        // Act
        double thucTe = TinhDiem.TinhDiemTB(diem, tinChi);

        // Assert
        Assert.That(thucTe, Is.EqualTo(0).Within(DungSai));
    }

    [TestCase(new[] { 8.5 }, new[] { 3 }, 8.5,
        TestName = "TinhDiemTB_motPhanTu_traVeDiem")]
    [TestCase(new[] { 8.0, 6.0 }, new[] { 3, 2 }, 7.2,
        TestName = "TinhDiemTB_haiPhanTu_tinhDungTrongSo")]
    [TestCase(new[] { 9.0, 7.5, 8.0, 6.5, 10.0 }, new[] { 3, 4, 2, 3, 3 }, 8.17,
        TestName = "TinhDiemTB_nhieuPhanTu_tinhDungTrongSo")]
    public void TinhDiemTB_mangCungDoDai_traVeTrungBinhCoTrongSo(
        double[] diem, int[] tinChi, double mongDoi)
    {
        // Arrange: du lieu duoc cung cap boi TestCase.
        // Act
        double thucTe = TinhDiem.TinhDiemTB(diem, tinChi);

        // Assert
        Assert.That(thucTe, Is.EqualTo(mongDoi).Within(DungSai));
    }

    [Test]
    public void TinhDiemTB_tinChiKhacNhau_tinhTheoTrongSo()
    {
        // Arrange
        double[] diem = [10.0, 0.0];
        int[] tinChi = [1, 3];

        // Act
        double thucTe = TinhDiem.TinhDiemTB(diem, tinChi);

        // Assert
        Assert.That(thucTe, Is.EqualTo(2.5).Within(DungSai));
    }

    [Test]
    public void TinhDiemTB_lamTronHaiChuSo()
    {
        // Arrange: 23 / 3 = 7.666...
        double[] diem = [7.0, 8.0];
        int[] tinChi = [1, 2];

        // Act
        double thucTe = TinhDiem.TinhDiemTB(diem, tinChi);

        // Assert
        Assert.That(thucTe, Is.EqualTo(7.67).Within(DungSai));
    }

    [Test]
    public void TinhDiemTB_dungGiuaHaiGiaTri_lamTronLen()
    {
        // Arrange
        double[] diem = [8.125];
        int[] tinChi = [1];

        // Act
        double thucTe = TinhDiem.TinhDiemTB(diem, tinChi);

        // Assert
        Assert.That(thucTe, Is.EqualTo(8.13).Within(DungSai));
    }

    [Test]
    public void TinhDiemTB_soThucCoSaiSoDauPhay_dungDungSai()
    {
        // Arrange
        double[] diem = [0.1, 0.2];
        int[] tinChi = [1, 1];

        // Act
        double thucTe = TinhDiem.TinhDiemTB(diem, tinChi);

        // Assert
        Assert.That(thucTe, Is.EqualTo(0.15).Within(DungSai));
    }

    [Test]
    public void TinhDiemTB_mangDiemDaiHonMangTinChi_nemArgumentException()
    {
        // Arrange
        double[] diem = [8.0, 7.0];
        int[] tinChi = [3];

        // Act + Assert
        Assert.Throws<ArgumentException>(() => TinhDiem.TinhDiemTB(diem, tinChi));
    }

    [Test]
    public void TinhDiemTB_mangTinChiDaiHonMangDiem_nemArgumentException()
    {
        // Arrange
        double[] diem = [8.0];
        int[] tinChi = [3, 2];

        // Act + Assert
        Assert.Throws<ArgumentException>(() => TinhDiem.TinhDiemTB(diem, tinChi));
    }

    [Test]
    public void TinhDiemTB_tongTinChiBang0_traVe0()
    {
        // Arrange
        double[] diem = [8.0];
        int[] tinChi = [0];

        // Act
        double thucTe = TinhDiem.TinhDiemTB(diem, tinChi);

        // Assert
        Assert.That(thucTe, Is.EqualTo(0).Within(DungSai));
    }

    [Test]
    public void TinhDiemTB_mangDiemNull_nemArgumentNullException()
    {
        // Arrange
        int[] tinChi = [3];

        // Act + Assert
        Assert.Throws<ArgumentNullException>(() => TinhDiem.TinhDiemTB(null!, tinChi));
    }

    [Test]
    public void TinhDiemTB_mangTinChiNull_nemArgumentNullException()
    {
        // Arrange
        double[] diem = [8.0];

        // Act + Assert
        Assert.Throws<ArgumentNullException>(() => TinhDiem.TinhDiemTB(diem, null!));
    }
}
