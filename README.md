# Bài 9 - Kiểm thử tự động

## Mở và chạy Java bằng IntelliJ IDEA

Mở thư mục `B09` (hoặc trực tiếp mở `pom.xml`) trong IntelliJ IDEA, chọn JDK 17 trở lên, sau đó chạy `HocLucTest` hoặc chạy toàn bộ Maven tests:

```powershell
mvn -B test
```

JUnit 5 kiểm tra 16 trường hợp hợp lệ và 7 trường hợp ngoài khoảng theo BVA cho `HocLuc.xepLoaiHocLuc`. Báo cáo kiểm thử nằm ở `target/surefire-reports`; báo cáo độ bao phủ JaCoCo nằm ở `target/site/jacoco/index.html`.

## Bài 9.1 - Có nên tự động hóa?

| Hoạt động | Tự động hóa? | Lý do |
|---|---|---|
| a. Đăng nhập trên 5 trình duyệt sau mỗi bản build | Có | Kịch bản ổn định, lặp lại mỗi build; chạy tự động nhanh, song song và giảm lỗi thao tác. |
| b. Đánh giá giao diện mới có “dễ nhìn” hay không | Không | Đây là đánh giá chủ quan, chưa có tiêu chí đúng/sai đo được; cần người dùng hoặc chuyên gia đánh giá. |
| c. Kiểm tra công thức học phí với 300 bộ dữ liệu | Có | Dữ liệu/kết quả mong đợi xác định được; kiểm thử dữ liệu tự động nhanh, chính xác và không bỏ sót trường hợp. |
| d. Kiểm thử tính năng sẽ bị thay đổi hoàn toàn trong sprint tới | Chưa | Kịch bản sắp lỗi thời, chi phí xây dựng/bảo trì hiện tại khó thu hồi; chờ giao diện/chức năng ổn định. |
| e. Xuất báo cáo cuối năm, mỗi năm một lần, chạy tay mất 20 phút | Không | Tần suất thấp, thao tác ngắn; chi phí xây dựng và bảo trì tự động hóa không đáng so với lợi ích. |

## Bài 9.2 - Điểm hòa vốn

Gọi `k` là số lần chạy. Chi phí thủ công là `6k` giờ; chi phí tự động hóa là `60 + 1k` giờ.

`6k = 60 + k` nên `5k = 60`, tức hòa vốn sau **12 lần chạy** (mỗi phương án tốn 72 giờ). Tự động hóa bắt đầu có lợi từ **lần chạy thứ 13**: thủ công 78 giờ, tự động 73 giờ.

## Bài 9.3 - JUnit 5

Lớp `HocLuc` phân loại điểm trong khoảng `[0, 4]` theo các ngưỡng 2.0, 2.5, 3.2 và 3.6; điểm ngoài khoảng trả về `Không hợp lệ`. Chạy `HocLucTest` để thực hiện các ca BVA.

## Bài 9.4 - NUnit 4

Phần C# nằm trong `dotnet/EduReg.Core` và `dotnet/EduReg.Tests`. Hàm `TinhDiem.TinhDiemTB` tính trung bình có trọng số theo tín chỉ, làm tròn 2 chữ số; mảng rỗng hoặc tổng tín chỉ bằng 0 trả về 0, mảng null ném `ArgumentNullException`, và hai mảng khác độ dài ném `ArgumentException`. Lớp `TinhDiemTBTests` có 13 ca NUnit cho các trường hợp vòng lặp, trọng số, làm tròn và ngoại lệ.

```powershell
dotnet test dotnet/EduReg.Tests/EduReg.Tests.csproj
```

## CI

GitHub Actions chạy Maven/JUnit trên Java 17 và `dotnet test` trên mỗi lần push hoặc pull request; báo cáo kiểm thử và độ bao phủ được lưu thành artifacts. Sau khi đẩy project lên GitHub, bật branch protection và yêu cầu cả hai job (`java` và `dotnet`) thành công trước khi cho phép merge.
