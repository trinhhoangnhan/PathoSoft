# Phân tích luồng xử lý PathoSoft

## 1. Phạm vi phân tích

Báo cáo này được lập từ solution WinForms và hai tệp SQL bàn giao ngày 25/08/2026. Phạm vi thay đổi trong lần này chỉ gồm:

- đổi tên solution, project giao diện, assembly và namespace chính thành `PathoSoft`;
- đổi tên database đích thành `GPB_PathoSoft`;
- chuẩn hóa tất cả điểm lấy chuỗi kết nối chính để luôn trỏ tới database mới;
- giữ nguyên nghiệp vụ, tên bảng nghiệp vụ và cấu trúc bốn tầng hiện hữu;
- loại bỏ hai view và một stored procedure phân quyền theo role còn sót lại nhưng không có bảng nền trong schema hiện tại.
- loại bỏ toàn bộ chức năng add/check whitelist theo chiều dọc từ khởi động, giao diện, code-behind, BUS, DAO, DTO đến SQL.

## 2. Kiến trúc tổng thể

Hệ thống là ứng dụng desktop C# WinForms trên .NET Framework 4.8, dùng DevExpress 23.2 và SQL Server. Solution gồm bốn project:

| Project | Vai trò |
|---|---|
| `PathoSoft` | Form WinForms, ribbon/menu, report, camera, import/export và điều phối nghiệp vụ |
| `BUS` | Kiểm tra dữ liệu, quy tắc nghiệp vụ và điều phối DAO |
| `DTO` | Đối tượng truyền dữ liệu; đồng thời chứa điểm truy cập chuỗi kết nối dùng chung |
| `DAO` | Thực thi câu lệnh SQL và stored procedure |

Luồng gọi điển hình:

```mermaid
flowchart TD
    UI["WinForms / DevExpress"] --> BUS["BUS: quy tắc nghiệp vụ"]
    BUS --> DTO["DTO: dữ liệu truyền"]
    BUS --> DAO["DAO: truy cập dữ liệu"]
    DAO --> SQL["SQL Server: GPB_PathoSoft"]
    UI --> FS["File system: ảnh, scan, Excel"]
```

Một số form cũ vẫn gọi SQL trực tiếp thay vì đi đủ qua BUS/DAO. Vì vậy kiến trúc thực tế là mô hình phân tầng có pha trộn mã truy cập dữ liệu tại tầng giao diện.

## 3. Khởi động, xác thực và phân quyền

1. `Program.Main()` khởi tạo WinForms và mở thẳng `frm_Login`; không còn lấy dấu vân tay hoặc kiểm tra whitelist thiết bị.
2. `frm_Login` băm mật khẩu theo cơ chế MD5 hiện hữu, tra tài khoản đang hoạt động trong `GPB_PQ_User`, rồi lưu người dùng hiện tại vào `UserDTO` và `AppRuntimeContext`.
3. Đăng nhập thành công mở `frmFromMain`.
4. `MainFormPermissionService` nạp cây quyền từ các bảng `GPB_PQ_*`, ẩn/hiện ribbon page, group, menu và bật/tắt action trên từng form theo tên control.

Các form quản lý/chặn thiết bị, menu whitelist, DTO dấu vân tay, BUS/DAO và mọi lời gọi stored procedure whitelist đã được xóa. Việc truy cập ứng dụng hiện chỉ đi qua xác thực tài khoản và cơ chế phân quyền nghiệp vụ hiện hữu.

## 4. Luồng nghiệp vụ giải phẫu bệnh chính

```mermaid
flowchart TD
    A["Nhập yêu cầu / GPB_DSYEUCAUDVU"] --> B["Tiếp nhận và cấp số"]
    B --> C["GPB_NHANMAU"]
    C --> D["Mô tả đại thể, block, ảnh"]
    D --> E["Nhập kết quả GPB / FNA / PAP"]
    E --> F["Khóa dữ liệu đại thể"]
    F --> G["In, tra cứu, báo cáo"]
```

### 4.1. Nhập danh sách yêu cầu

- `frmImportDSNhanMau` đọc `.xlsx` hoặc `.csv` vào lưới dữ liệu thô.
- `GPBDSYeuCauDichVuImportBUS.Preprocess()` chuẩn hóa ngày, giới tính và các cột bắt buộc.
- Các lookup hiển thị tên nhưng giữ mã thật như `DVuCode`, mã đơn vị và bác sĩ chỉ định.
- Dữ liệu được kiểm tra lại sau khi người dùng sửa trên lưới.
- Các dòng hợp lệ được chuyển thành TVP `GPB_DSYEUCAUDVU_ImportType` và gửi một lượt tới `usp_GPB_DSYEUCAUDVU_ImportBatch`.
- Trạng thái thành công/lỗi theo từng dòng được ghi trả lại giao diện và có thể lưu lại file nguồn.

### 4.2. Tiếp nhận mẫu và cấp số

`frmTiepNhan` chia hồ sơ thành ba trạng thái:

| Giá trị | Ý nghĩa | Nguồn dữ liệu |
|---:|---|---|
| 0 | Chưa xác nhận | `GPB_DSYEUCAUDVU.TrangThai = 0` |
| 1 | Đã nhận, chưa có kết quả | `GPB_NHANMAU.bKetQua1 = 0` |
| 2 | Đã có kết quả | `GPB_NHANMAU.bKetQua1 = 1` |

Khi xác nhận:

1. Form tải đối tác, dịch vụ/bảng giá, đơn vị gửi, bác sĩ, dung dịch cố định và marker.
2. Số tiêu bản được tính theo loại số và `GPB_SOMAX`.
3. `TTXacNhanBUS.InsertDaXacNhan()` gọi `usp_GPB_InsertDaXacNhan` để ghi `GPB_NHANMAU`.
4. Yêu cầu nguồn được cập nhật trạng thái qua `usp_GPB_DSYEUCAUDVU_UpdateTrangThai`.
5. Số lớn nhất được cập nhật để cấp số kế tiếp.

### 4.3. Mô tả đại thể

Màn hình chính là `Tech_Lab/frmTech_1_MoTaDaiThe`:

- có thể mở ca đã tiếp nhận theo số tiêu bản hoặc tạo số tạm theo loại số 99;
- quản lý các block/cassette A, B, C..., vị trí lấy mẫu, kích thước, số mảnh mô, số block và số lam;
- hỗ trợ mô tả thủ công hoặc mẫu mô tả;
- tối đa 12 ảnh đại thể, tối đa 2 ảnh được chọn để in;
- ảnh JPEG Full HD được lưu ngoài DB theo thư mục năm/tháng/số tiêu bản; DB chỉ lưu metadata và tên file;
- lưu/cập nhật qua TVP block, TVP hình ảnh và các procedure `usp_GPB_TECH_MoTaDaiThe_Save`, `usp_GPB_TECH_MoTaDaiThe_Update`.

Trạng thái xử lý đại thể:

| Mã | Trạng thái |
|---:|---|
| 0 | Mới tạo |
| 1 | Đang mô tả |
| 2 | Đã hoàn tất đại thể |
| 3 | Đã chuyển nhập kết quả |
| 4 | Đã khóa/đã dùng trong kết quả GPB |
| 9 | Hủy |

### 4.4. Nhập kết quả

- `frmKetQuaGPB` nạp thông tin hành chính và kết quả hiện có.
- Nếu chưa có kết quả, form lấy `MoTaTongHop`, tổng số block và ảnh đại thể đã chọn từ module đại thể.
- Kết quả mô bệnh học được ghi vào `GPB_KETQUAGPB`; trạng thái nhận mẫu được cập nhật để `bKetQua1 = 1`.
- Sau khi lưu, `usp_GPB_TECH_MoTaDaiThe_LockAfterKetQuaGPB` đặt trạng thái đại thể về 4 và khóa sửa/xóa.
- `frmKetQuaFNA` và `frmKQTeBaoPAP` có luồng tương tự cho FNA và PAP, sử dụng bảng/procedure kết quả tương ứng.
- Ảnh vi thể x100/x400 và ảnh đại thể vẫn được lưu trên file system, còn DB lưu đường dẫn/tên file.

### 4.5. Tra cứu, dashboard và báo cáo

- `frmTimKiemKQTiepNhan` mặc định tìm trong 30 ngày, lọc theo từ khóa, trạng thái kết quả, bệnh nhân, chẩn đoán, đơn vị gửi và đối tác.
- DAO gọi `usp_GPB_TimKiemKetQuaTiepNhan`; double-click mở đúng form kết quả theo loại dịch vụ.
- Kết quả tìm kiếm được xuất `.xlsx` bằng DevExpress.
- Dashboard và báo cáo thù lao gọi các stored procedure tổng hợp.

### 4.6. Hóa chất, vật tư và kho

Nhóm `HC_VT` quản lý danh mục hàng hóa, đơn vị tính, nhà cung cấp/nhà sản xuất, phiếu đề xuất, đơn đặt hàng, nhập kho, xuất kho và tồn kho. Các chứng từ chi tiết được truyền bằng DTO/TVP và xử lý trong nhóm bảng `GPB_HC_*`.

## 5. Cấu trúc database

Tệp `GPB_PathoSoft_structure.sql` là bản cấu trúc đầy đủ nhất trong bộ bàn giao:

| Loại object | Số lượng |
|---|---:|
| User-defined table type | 5 |
| Table | 69 |
| View | 1 |
| Stored procedure | 193 |
| Function | 0 |
| Trigger | 0 |

Nhóm dữ liệu chính:

- yêu cầu và tiếp nhận: `GPB_DSYEUCAUDVU`, `GPB_NHANMAU`, `GPB_SOMAX`;
- danh mục/nghiệp vụ: `GPB_DICHVU`, `GPB_BangGiaDVu`, `GPB_SYS_DOITAC`, đơn vị gửi, bác sĩ, marker, dung dịch cố định;
- đại thể: `GPB_TECH_MoTaDaiThe`, `GPB_TECH_MoTaDaiThe_Block`, `GPB_TECH_MoTaDaiThe_HinhAnh`;
- kết quả: `GPB_KETQUAGPB`, các bảng kết quả PAP/FNA và chi tiết;
- bảo mật: `GPB_PQ_*`;
- vật tư/kho: `GPB_HC_*`.

`GPB_PathoSoft_Data.sql` có tên là “Data” nhưng thực tế chỉ chứa 34 lệnh `CREATE TABLE`, không có lệnh `INSERT`. Cả 34 bảng đều đã có trong bản `structure`. Do đó:

- không chạy `GPB_PathoSoft_Data.sql` sau `GPB_PathoSoft_structure.sql`, vì sẽ lỗi object đã tồn tại;
- giữ tệp `Data` như snapshot cấu trúc con để đối chiếu;
- dùng bản `structure` làm nguồn triển khai DB chính.

Schema phân quyền đang được ứng dụng sử dụng là quyền trực tiếp theo người dùng, gồm `GPB_PQ_UserFunctionPermission` và `GPB_PQ_UserActionPermission`. Hai view `VW_GPB_PQ_UserEffectiveNodePermission`, `VW_GPB_PQ_UserEffectiveActionPermission` và procedure `usp_GPB_PQ_GetMainMenuPermissionsByUser` thuộc mô hình role cũ, tham chiếu 11 bảng không tồn tại trong schema hiện tại và không được source C# gọi. Ba object legacy này đã được loại khỏi bản `structure`; không tạo thêm bảng `GPB_PQ_UserRole` chỉ để che lỗi vì sẽ trộn hai mô hình phân quyền không hoàn chỉnh.

Hai bảng `GPB_SYS_DeviceWhitelist`, `GPB_SYS_DeviceAccessLog` cùng toàn bộ procedure `usp_GPB_SYS_DeviceWhitelist_*` đã được loại khỏi cả hai snapshot SQL. Bản hotfix đi kèm dùng để xóa các object và metadata phân quyền whitelist khỏi database hiện hữu.

## 6. Các thay đổi đổi tên đã thực hiện

| Hạng mục | Trước | Sau |
|---|---|---|
| Solution | `GPB_PK141.sln` | `PathoSoft.sln` |
| Main project | `LAB_141/GPB_PK141.csproj` | `PathoSoft/PathoSoft.csproj` |
| Assembly / Root namespace | `GPB_PK141` | `PathoSoft` |
| Startup object | `GPB_PK141.Program` | `PathoSoft.Program` |
| Database | `GPB_PK141` / script cũ `GIAIPHAUBENH` | `GPB_PathoSoft` |
| SQL snapshot | `GPB_141_*.sql` | `GPB_PathoSoft_*.sql` |

Chuỗi `ConnectPhkham` trong `app.config` đang được mã hóa bằng thư viện `Uit`. Thay vì sửa trực tiếp ciphertext, lớp `DTO.PathoSoftDatabase`:

1. gọi cơ chế `Uit` hiện hữu để lấy chuỗi kết nối đã giải mã;
2. giữ nguyên server, tài khoản và các tùy chọn kết nối;
3. đặt `InitialCatalog = GPB_PathoSoft`;
4. trả chuỗi đã chuẩn hóa cho toàn bộ 55 điểm gọi trong source.

Cách này tránh phải biết khóa mã hóa và bảo đảm ứng dụng không vô tình quay lại tên DB cũ.

## 7. Triển khai

### Database

1. Chạy `Database/00_Create_GPB_PathoSoft.sql` bằng tài khoản có quyền tạo DB.
2. Chạy `Database/GPB_PathoSoft_structure.sql` trên DB vừa tạo.
3. Không chạy tiếp `GPB_PathoSoft_Data.sql` trên cùng DB.
4. Các file trong thư mục `DB` là script thay đổi/chuyên đề lịch sử; chỉ chạy có chọn lọc khi đã đối chiếu phiên bản, không chạy hàng loạt sau bản structure.

Nếu đã chạy bản structure cũ và SSMS vẫn tiếp tục qua các batch lỗi, chạy `Database/HOTFIX_Remove_Legacy_Permission_Objects.sql` một lần. Nếu công cụ dừng ngay ở lỗi đầu tiên khiến database chỉ được tạo một phần, không chạy chồng lại toàn bộ structure; với database mới chưa có dữ liệu, hãy tạo lại database rồi chạy hai bước cài mới ở trên.

Đối với database hiện hữu, chạy thêm `Database/HOTFIX_Remove_DeviceWhitelist_All.sql` một lần. Script xóa toàn bộ procedure, hai bảng whitelist/log và metadata phân quyền liên quan. Dữ liệu thiết bị whitelist và lịch sử truy cập cũ trong hai bảng này sẽ bị xóa vĩnh viễn, nên cần sao lưu DB trước khi chạy nếu còn nhu cầu lưu trữ lịch sử.

### Ứng dụng

1. Mở `PathoSoft.sln` bằng Visual Studio có .NET Framework 4.8.
2. Khôi phục các package và bảo đảm máy phát triển có DevExpress 23.2. Các DLL tùy biến/phần cứng `Uit`, `DShowNET` và `toupcam` cần thiết đã được giữ trong thư mục `lib` và cấu hình copy khi build.
3. Cấu hình ciphertext `ConnectPhkham` cho đúng SQL Server; lớp dùng chung sẽ tự đặt DB là `GPB_PathoSoft`.
4. Kiểm tra các cấu hình ngoài DB như `pathStrHinh` và `ConnectPhMo` nếu môi trường dùng chúng.
5. Ứng dụng mở trực tiếp màn hình đăng nhập và không còn cơ chế add/check whitelist thiết bị.

## 8. Điểm cần lưu ý và hướng cải tiến

Các điểm sau được phát hiện khi đọc source nhưng không thay đổi trong yêu cầu đổi tên này:

1. Một số DAO/form cũ ghép chuỗi SQL trực tiếp. Nên chuyển dần sang parameter hoặc stored procedure để tránh SQL injection và lỗi định dạng ngày/số.
2. Mật khẩu đang dùng MD5. Nên chuyển sang thuật toán băm có salt và cost như PBKDF2, bcrypt hoặc Argon2, kèm lộ trình nâng cấp tài khoản cũ.
3. Ghi nhận mẫu và cập nhật trạng thái yêu cầu được thực hiện thành các bước riêng; source đã có cảnh báo trường hợp bước đầu thành công nhưng bước sau thất bại. Nên gom vào một transaction DB duy nhất.
4. File ảnh và metadata DB không nằm trong cùng transaction; lỗi file system có thể tạo bản ghi thiếu file hoặc file mồ côi. Nên có cơ chế staging, checksum và tác vụ đối soát.
5. Logic kết nối và mở/đóng `SqlConnection` còn phân tán ở nhiều form. Lớp `PathoSoftDatabase` mới chỉ chuẩn hóa tên DB; bước sau nên gom quản lý connection/factory về DAO/infrastructure.
6. Mã phím tắt ở màn hình đại thể xử lý `F1` để chụp ảnh, trong khi comment ghi `F2`; cần thống nhất với tài liệu vận hành.
7. Có các bản sao thử nghiệm như `Camera/New folder`; nên tách khỏi project production hoặc xóa sau khi xác nhận không còn dùng.
8. Source hiện tại vẫn dùng bảng trung gian `GPB_DSYEUCAUDVU` cho yêu cầu đầu vào. Nếu triển khai kiến trúc tích hợp HIS mới, nên thay luồng này bằng stored procedure/API HIS theo thiết kế tích hợp, thay vì tiếp tục mở rộng bảng trung gian.

## 9. Kiểm tra kỹ thuật đã thực hiện

- Bản sửa build ngày 25/08/2026 đã loại `dsXacNhan.Designer.cs` cũ khỏi source. File này và `dsXacNhan1.Designer.cs` cùng sinh lớp `PathoSoft.dsXacNhan`, gây các lỗi `Ambiguity between ...`. Source hiện chỉ giữ `dsXacNhan1.Designer.cs`, đúng với `LastGenOutput` của `dsXacNhan.xsd` và chứa đủ bốn bảng báo cáo đang được sử dụng.
- Solution trỏ đúng tới cả bốn project; không có project path bị thiếu.
- Toàn bộ item `Compile`, `EmbeddedResource`, `Content`, `None` và `ProjectReference` trong các `.csproj` đều tồn tại.
- 86 tệp XML/project/config/resource được parse thành công.
- Không còn tên solution/database cũ trong source hoặc script triển khai; tên cũ chỉ xuất hiện trong bảng đối chiếu “trước/sau” của tài liệu này.
- 55 điểm lấy chuỗi kết nối chính đã đi qua `DTO.PathoSoftDatabase`; chỉ còn đúng một lời gọi giải mã `ConnectPhkham` nằm trong lớp dùng chung.
- Tất cả script SQL nhìn thấy được đã đổi sang `GPB_PathoSoft`.
- Không còn mã nguồn, file project, resource, menu hoặc object trong hai snapshot SQL có thể add/check whitelist; từ khóa whitelist chỉ còn trong hotfix và tài liệu phát hành để mô tả phần đã xóa.
- Source text đã được chuẩn hóa để đọc được bằng UTF-8.

Môi trường phân tích không có MSBuild/.NET Framework Windows và DevExpress 23.2, nên chưa thể thực hiện build nhị phân. Cần chạy bước restore/build trên máy Windows có đủ dependency theo mục 7.

## 10. Kết luận

Luồng cốt lõi của PathoSoft bắt đầu từ đăng nhập/phân quyền, sau đó đi qua nhập yêu cầu, tiếp nhận/cấp số, đại thể, kết quả, khóa dữ liệu, tra cứu/báo cáo đến kho vật tư. Toàn bộ chức năng add/check whitelist đã được gỡ theo chiều dọc startup → UI → BUS/DAO/DTO → SQL mà không thay đổi các nghiệp vụ giải phẫu bệnh còn lại.
