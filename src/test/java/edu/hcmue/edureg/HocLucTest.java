package edu.hcmue.edureg;

import org.junit.jupiter.params.ParameterizedTest;
import org.junit.jupiter.params.provider.CsvSource;

import static org.junit.jupiter.api.Assertions.assertEquals;

class HocLucTest {

    @ParameterizedTest(name = "diem={0} -> {1}")
    @CsvSource({
            "0.0, Yếu",
            "0.01, Yếu",
            "1.99, Yếu",
            "2.0, 'Trung bình'",
            "2.01, 'Trung bình'",
            "2.49, 'Trung bình'",
            "2.5, Khá",
            "2.51, Khá",
            "3.19, Khá",
            "3.2, Giỏi",
            "3.21, Giỏi",
            "3.59, Giỏi",
            "3.6, 'Xuất sắc'",
            "3.61, 'Xuất sắc'",
            "3.99, 'Xuất sắc'",
            "4.0, 'Xuất sắc'"
    })
    void xepLoaiHocLuc_diemHopLeTheoBienBVA(double diem, String mongDoi) {
        // Arrange: diem va mongDoi duoc cap tu CsvSource.
        // Act
        String thucTe = HocLuc.xepLoaiHocLuc(diem);

        // Assert
        assertEquals(mongDoi, thucTe, "Diem " + diem + " xep loai sai");
    }

    @ParameterizedTest(name = "diem={0} -> Khong hop le")
    @CsvSource({
            "-0.01",
            "-0.5",
            "-1",
            "4.01",
            "4.5",
            "5",
            "10"
    })
    void xepLoaiHocLuc_diemNgoaiKhoang_khongHopLe(double diem) {
        // Arrange: diem duoc cap tu CsvSource.
        // Act
        String thucTe = HocLuc.xepLoaiHocLuc(diem);

        // Assert
        assertEquals("Không hợp lệ", thucTe, "Diem " + diem + " phai khong hop le");
    }
}
