# Cập nhật danh mục GPB, đồng bộ HIS và ExtraGridView

Ngày cập nhật: 18/09/2026  
Nền tảng: C# WinForms, .NET Framework 4.8, DevExpress 23.2, SQL Server 2017.

## 1. Kết quả phân tích sheet `DM dịch vụ`

Vùng dữ liệu thực tế là `C4:I87`, gồm 83 dịch vụ.

| Chỉ tiêu | Số lượng |
|---|---:|
| Tổng dịch vụ | 83 |
| `TrangThaiHIS = Đang sử dụng` | 39 |
| Trạng thái khác | 44 |
| Đang sử dụng nhưng cột `ghi chú = Ngưng` | 5 |
| Dòng đang dùng có đủ danh mục để tổng hợp | 34 |

Năm mã đang hoạt động trên HIS nhưng được đánh dấu `Ngưng` trong cột ghi chú là: `32211`, `4858`, `4860`, `4865`, `7532`. Các dòng này không có giá trị danh mục cần đưa vào hai bảng đích nên không làm thay đổi tập dữ liệu INSERT.

Sau khi trim khoảng trắng và chuẩn hóa `không` thành `Không`, danh mục cần thêm là:

| Bảng | Giá trị | Số dịch vụ sử dụng |
|---|---|---:|
| `utb_DM_GPB_DungDichCD` | Không | 27 |
|  | Lọ chuyên dụng | 1 |
|  | Cồn 96% | 1 |
|  | Formol đệm trung tính 10% | 1 |
|  | Ống nghiệm chuyên dụng | 4 |
| `GPB_LOAI` | Độc chất | 2 |
|  | Khác | 1 |
|  | Tế bào học | 13 |
|  | Mô bệnh học | 6 |
|  | Hóa mô miễn dịch | 4 |
|  | Bảo quản thi hài | 3 |
|  | Miễn dịch huỳnh quang | 1 |
|  | Sinh học phân tử | 4 |

Script `Database/Patches/20260918_Insert_DM_DichVu_GPB.sql` chỉ chèn tên chưa tồn tại và có thể chạy lại. `GPB_LOAI` ưu tiên ID 1..8 theo thứ tự xuất hiện trong Excel; nếu ID đã bị dùng, loại còn thiếu nhận ID mới sau `MAX(IDLoai)`. Các trường không có trong Excel được đặt theo mặc định của màn hình danh mục: `TrangThai = 0`, `LengSTB = 5`, `FormatSTB = YY00000`; `MaSo` và `TableKetQua` để `NULL`.

> Cần cấu hình `MaSo`, `FormatSTB` và `TableKetQua` theo quy tắc số tiêu bản thực tế trước khi đưa loại mới vào `GPB_SOMAX`. Hai stored procedure đại thể hiện dùng cố định `IDLoai = 4`, vì vậy script xuất cảnh báo nếu ID 4 không phải `Mô bệnh học`.

## 2. Quy trình đồng bộ HIS sau cập nhật

```mermaid
flowchart TD
    A[HIS_GPB_GetDanhMuc] --> B{TrangThai = Đang sử dụng?}
    B -- Không --> C[Bỏ qua]
    B -- Có --> D[BUS tạo DTO]
    D --> E[DAO xóa dữ liệu HIS cũ]
    E --> F[Upsert danh mục đang dùng]
    F --> G[Làm mới grid]
```

Lọc trạng thái được đặt trong `BUS/HISIntegrationBUS.cs`, áp dụng chung cho ba nghiệp vụ:

- `DongBoBacSi` tại `frm_ThemBsCD`.
- `DongBoKhoaPhong` tại `frm_ThemDVGui`.
- `DongBoDichVu` tại `frm_ThemDVu`.

Giá trị được trim và so sánh không phân biệt hoa/thường với đúng chuỗi `Đang sử dụng`. DAO và các stored procedure upsert không thay đổi. Các đối tượng liên quan:

| Database | Stored procedure / action |
|---|---|
| HIS | `HIS_GPB_GetDanhMuc`, action `HIS_GPB_GetDMBacSi` |
| HIS | `HIS_GPB_GetDanhMuc`, action `HIS_GPB_GetDMKhoaPhong` |
| HIS | `HIS_GPB_GetDanhMuc`, action `HIS_GPB_GetDMDichVu` |
| GPB | `usp_GPB_HIS_UpsertBacSi` |
| GPB | `usp_GPB_HIS_UpsertKhoaPhong` |
| GPB | `usp_GPB_HIS_UpsertDichVu` |

`Database/Patches/20260918_Verify_HIS_Sync_Objects.sql` dùng để kiểm tra các bảng, cột HIS metadata và stored procedure bắt buộc. Không có `ALTER PROCEDURE` trong đợt này vì yêu cầu lọc thuộc business rule và đã được xử lý tại BUS.

## 3. ExtraGridView và tìm kiếm Contains

Source cũ không có lớp tên `ExtraGridView`. Bản cập nhật bổ sung `PathoSoft.Controls.ExtraGridView`, kế thừa `DevExpress.XtraGrid.Views.Grid.GridView` và cấu hình tập trung:

```csharp
OptionsFind.AlwaysVisible = true;
OptionsFind.Condition = FilterCondition.Contains;
```

Toàn bộ bảy GridView trên ba form được chuyển sang kiểu mới trong file `.designer.cs`: một view của `frm_ThemBsCD`, ba view của `frm_ThemDVGui`, ba view của `frm_ThemDVu`. Logic sự kiện vẫn nằm trong file `.cs` theo quy ước dự án.

## 4. Cài đặt

1. Sao lưu database `GPB_PathoSoft` và thư mục chương trình đang chạy.
2. Mở SSMS bằng tài khoản có quyền `INSERT` trên hai bảng danh mục.
3. Chọn đúng database `GPB_PathoSoft`, chạy `Database/Patches/20260918_Insert_DM_DichVu_GPB.sql`, kiểm tra hai result set cuối và cảnh báo ID 4.
4. Chạy phần A của `Database/Patches/20260918_Verify_HIS_Sync_Objects.sql` trên `GPB_PathoSoft`. Chạy phần B bằng kết nối HIS sau khi bỏ comment.
5. Trên máy build, cài Visual Studio 2022, .NET Framework 4.8 Developer Pack và DevExpress 23.2.4. Đảm bảo thư mục `lib` có các DLL nội bộ, đặc biệt `Uit.dll`, và restore các package được khai báo trong project.
6. Mở `PathoSoft.sln`, chọn `Release | Any CPU`, rồi `Rebuild Solution`. Thứ tự phụ thuộc là `DTO → DAO → BUS → PathoSoft` và Visual Studio sẽ tự xử lý qua project reference.
7. Sao chép file build Release cùng các DLL phụ thuộc và `PathoSoft.exe.config` sang thư mục triển khai. Không ghi đè file cấu hình kết nối đã kiểm thử nếu môi trường production dùng cấu hình riêng.
8. Kiểm tra `ConnectPhkham` trỏ tới `GPB_PathoSoft` và `ConnectHIS` trỏ tới database HIS. Có thể khai báo lại HIS qua màn hình cấu hình kết nối của ứng dụng.

Các file source chính đã thay đổi:

- `BUS/HISIntegrationBUS.cs`.
- `PathoSoft/Controls/ExtraGridView.cs` và `PathoSoft/PathoSoft.csproj`.
- `frm_ThemBsCD.cs/.designer.cs`.
- `frm_ThemDVGui.cs/.designer.cs`.
- `frm_ThemDVu.cs/.designer.cs`.
- Hai script trong `Database/Patches`.

## 5. Kiểm thử nghiệm thu

1. Mở lần lượt ba form và xác nhận thanh tìm kiếm luôn hiển thị.
2. Gõ một phần giữa mã hoặc tên; grid phải trả kết quả theo điều kiện chứa chuỗi.
3. Trên HIS chuẩn bị tối thiểu một dòng `Đang sử dụng` và một dòng `Ngưng` cho từng danh mục bác sĩ, khoa/phòng và dịch vụ.
4. Bấm `Đồng bộ HIS` trên từng form. Dòng `Đang sử dụng` phải xuất hiện; dòng `Ngưng` không được tồn tại trong tập dữ liệu HIS sau đồng bộ.
5. Kiểm tra dữ liệu nhập thủ công không có metadata HIS (`TrangThaiHIS`, `NgayDongBoHIS` đều `NULL`) vẫn được giữ nguyên.
6. Chạy lại script INSERT danh mục; kết quả `Đã thêm...` phải rỗng và không phát sinh bản ghi trùng.

Kiểm tra tĩnh của gói đã xác nhận: project XML hợp lệ, ba luồng BUS đều có chốt lọc trạng thái, bảy view đều dùng `ExtraGridView`, và tập danh mục trong SQL khớp với dữ liệu Excel đã chuẩn hóa. Chưa thể chạy full build trong môi trường đóng gói vì không có Windows/.NET Framework build tools, DevExpress 23.2 và `lib/Uit.dll`; cần thực hiện bước Rebuild Solution trên máy phát triển theo mục 4 trước khi triển khai production.

## 6. Rollback

- Source: triển khai lại bản build trước cập nhật.
- Database: script chỉ INSERT. Nếu cần hoàn tác, chỉ xóa các dòng có đúng tên trong danh sách trên sau khi xác nhận chưa có khóa ngoại/dịch vụ tham chiếu. Không xóa tự động trong gói này để tránh mất dữ liệu đang được sử dụng.
