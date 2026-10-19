# Đồng bộ menu, màn hình, action và SysAdmin

Version: **v2026.10.18.11** — 18/10/2026. Nền source: bản tích lũy v2026.10.18.10.

## Phân tích và thay đổi

Màn hình quét menu trước đây lưu cây menu riêng, quét action ở màn hình khác và xóa các chức năng bị bỏ chọn khi lưu. Bản này thiết kế lại `FrmSoftwareFunction` để xem trước và đồng bộ trọn bộ menu → form → action trong một thao tác. Form hiển thị ở tab MDI của Main, mở lại sẽ kích hoạt tab đang có.

Bản seed hiện có **105 lệnh menu Ribbon**, trong đó 88 lệnh đã gắn vào nhóm và 17 lệnh chưa gắn nhóm; ánh xạ được **59 loại form**, **553 mapping action** gồm 105 quyền VIEW. Một form có thể có nhiều menu nên số mapping action có thể lớn hơn số mã action riêng biệt. Các quyền đã có ngoài bản seed cũng được cấp cho SysAdmin.

Các lệnh chưa gắn nhóm được ghi vào nhánh DB “Lệnh Ribbon chưa gắn nhóm / Lệnh hệ thống / Menu chưa gắn nhóm”. Việc này phục vụ đăng ký phân quyền, không thêm liên kết menu mới lên Ribbon. Control giao diện như gallery chọn skin không được coi là lệnh menu.

Giao diện dùng DevExpress: panel Dock, các control Anchor, TreeListLookUpEdit chọn nhánh menu, ô tìm chứa, bảng menu và bảng action, SearchLookUpEdit chọn form. Có thể tìm theo tên menu, mã, control, form hoặc tên nhóm. **Đồng bộ toàn bộ luôn xử lý toàn bộ bản quét, kể cả menu đang bị ẩn do phân quyền và các dòng không nằm trong bộ lọc đang xem.**

## Cơ chế xử lý

1. Đọc cây Ribbon thật trên Main, gồm cả menu ẩn và các lệnh chưa gắn nhóm. Không tạo mới Main và không thay đổi cây Ribbon trong lúc quét.
2. Xác định form qua Tag kiểu `Type`, Tag tên form hoặc đọc metadata của handler ItemClick thực tế. Có hỗ trợ handler gọi `OpenMdiForm<T>()`; lấy đúng assembly của form thay cho giá trị cố định `PhanQuyen` trước đây.
3. Đọc các field, caption và event binding của form từ metadata/IL. **Không khởi tạo form nghiệp vụ, không chạy Load, camera, HIS hoặc tác vụ nghiệp vụ để quét.** Các lệnh được ghi nhận gồm button, toolbar/menu và các sự kiện Click/DoubleClick/LinkClicked/ButtonClick đã gắn trên control hỗ trợ. Mỗi control được quét thành một lệnh theo sự kiện chính; đây không phải quét mọi phương thức C# hay mọi SP nghiệp vụ.
4. Mỗi menu có VIEW và các action của form tương ứng. Bảng action xem trước có mã, control, sự kiện và handler. Handler của action dùng để tra cứu trên màn hình; schema FunctionAction hiện tại lưu ControlName/EventName. HandlerName trên Function lưu handler mở menu.
5. Nếu menu chưa xác định form, chọn dòng menu → chọn form → **Gán và quét action**. Với tác vụ không mở form, chọn **Tác vụ không có form**. Các thay đổi này ở bản xem trước cho đến khi đồng bộ. Ánh xạ hợp lệ đã lưu trong DB được dùng lại khi source không suy ra được form.
6. BUS kiểm tra cây cha–con, mã trùng và độ dài cột. DAO mở **kết nối GPB riêng**, truyền XML và gọi `usp_GPB_PQ_Menu_Synchronize_V11`. Không dùng kết nối HIS hay kết nối dùng chung của form khác.
7. SP lấy khóa đồng bộ, bắt đầu transaction, upsert Category/Page/Group/Function/Action/FunctionAction, sau đó cấp quyền SysAdmin và commit. Khóa chống hai phiên đồng bộ đồng thời. Nếu có lỗi trong SP thì rollback toàn bộ phần ghi dữ liệu của lần gọi.
8. Khi nhận phản hồi hoàn tất, form làm mới quyền menu trên Main. Nếu bước làm mới UI thất bại, vẫn thông báo DB đã đồng bộ xong và hướng dẫn đăng nhập lại. Khi đang chờ DB, khóa thao tác và đóng form để chờ phản hồi. Timeout kết nối hoặc mất phản hồi có thể khiến client chưa biết commit đã xảy ra hay chưa; có thể chạy lại vì SP không thêm trùng.

Giữ nguyên cấu trúc bảng phân quyền. Không thêm/sửa bảng nghiệp vụ nhận mẫu hoặc kết quả. Không ALTER các SP nghiệp vụ đang có. Ba SP phân quyền V11 được tạo mới; chạy lại installer có thể cập nhật chính ba SP V11 này. Các script lịch sử v2026.10.18.1 được giữ nguyên.

Upsert theo mã và cấp cha hiện tại: CategoryCode; CategoryID+PageCode; PageID+GroupCode; GroupID+FunctionCode; ActionCode; FunctionID+ActionID+ControlName. Giữ ID của bản ghi khớp, giữ toàn bộ quyền của user khác. Không xóa menu/action bị bỏ khỏi source hoặc thay đổi quyền user khác. Đổi mã hoặc chuyển menu sang cấp cha khác được xem là đăng ký mới; không tự gộp hoặc xóa bản ghi cũ. Nếu DB đã có mã trùng trong cùng cấp, SP báo cụ thể và rollback để xử lý dữ liệu trùng trước.

## Tài khoản SysAdmin

- Login: **SysAdmin**.
- Mật khẩu khởi tạo nếu chưa có tài khoản: **SysAdmin@2026!**. Đổi mật khẩu sau lần đăng nhập đầu.
- Đây là user ứng dụng ở `dbo.GPB_PQ_User`, không tạo SQL Server login.
- Mật khẩu seed dùng đúng định dạng `Uit.it_Encryt.EncryptMD5(password, true)` mà màn hình đăng nhập đang đối chiếu; không lưu mật khẩu rõ vào cột Passwork.
- Nếu SysAdmin đã tồn tại, giữ mật khẩu, IDBS và MaNhanVien hiện có; kích hoạt tài khoản và quyền ChoPhepGhiDe. Khi có hơn một dòng LoginName tương ứng SysAdmin, installer/SP báo lỗi để tránh cấp nhầm user.
- Cấp mọi Function vào `GPB_PQ_UserFunctionPermission` với IsAllowView=1 và mọi FunctionAction vào `GPB_PQ_UserActionPermission` với IsAllowed=1; gồm cả dữ liệu phân quyền cũ ngoài bản quét. Dữ liệu đang ngưng dùng vẫn giữ trạng thái ngưng dùng trừ các chức năng/action được đồng bộ lại từ source hiện tại.
- Mỗi lần đồng bộ menu, lưu action ở màn hình cũ hoặc chạy script đăng ký màn hình, hai bảng quyền trên được bổ sung trong cùng transaction.
- Quyền menu/action được cấp bằng dữ liệu DB. Không thêm điều kiện bỏ qua kiểm tra chỉ vì LoginName là SysAdmin. Các điều kiện nghiệp vụ về bác sĩ đọc/duyệt, ký/hủy ký, HSM và tài khoản ký số vẫn áp dụng. Nếu cần thực hiện nghiệp vụ bằng tài khoản này thì cấu hình đúng nhân viên/bác sĩ và mapping ký số như các tài khoản khác.

## Cài đặt

1. Giải nén và chép đúng đường dẫn tương đối vào source đang dùng ở v2026.10.18.10. Gói chỉ gồm file thay đổi/mới, không phải toàn bộ solution.
2. Trong SSMS chọn đúng **database GPB** ở kết nối đang cấu hình `ConnectPhkham`. Chạy **`database/01_GPB_PQ_MenuSync_SysAdmin_v2026.10.18.11.sql`** để cài ba SP và tạo/cấp quyền SysAdmin cho dữ liệu đang có. Installer chạy DDL và seed user trong một transaction, không cần SQLCMD mode.
3. Chạy **`database/02_GPB_PQ_SeedAllMenus_v2026.10.18.11.sql`** để đăng ký đầy đủ menu, form, action của source bản này và cấp quyền SysAdmin. Các script có thể chạy lại. Tài khoản SQL kết nối GPB cần quyền EXECUTE ba SP V11.
4. **`database/03_GPB_PQ_Register_FrmSoftwareFunction_v2026.10.18.11.sql`** đăng ký riêng màn hình đồng bộ đã thiết kế lại, làm mẫu script độc lập theo màn hình. Nếu đã chạy 02 thì không bắt buộc chạy 03.
5. Mở solution với .NET Framework 4.8 và DevExpress 23.2.4, Clean/Rebuild DTO → DAO → BUS → UI. UI csproj đã thêm reference **DevExpress.XtraDialogs.v23.2** cho hộp thoại xuất SQL; nếu máy chỉ có thư viện rời, bổ sung DLL đúng phiên bản bằng Add Reference và triển khai DLL này cùng ứng dụng. Giữ các reference DevExpress/Uit hiện có.
6. Đăng nhập SysAdmin, vào **Quản trị → Hệ thống → Phân quyền → Đồng bộ menu**. Kiểm tra bản xem trước, các menu chưa gán form, nhấn Đồng bộ toàn bộ. Đăng nhập lại nếu phiên đang mở chưa hiển thị đủ menu.

Không cần chạy SQL trên HIS. Bản này chưa được chạy trực tiếp trên Windows/.NET Framework/DevExpress hoặc SQL Server của bạn; cần Rebuild và chạy kiểm tra triển khai trên môi trường thực tế. Đã kiểm tra cú pháp C#, khai báo Designer/project, metadata source và mô phỏng upsert/quyền/chạy lại; mô phỏng không thay thế kiểm thử SQL Server.

## Khi thêm màn hình mới — bắt buộc kèm script

1. Thêm form `.cs`/`.Designer.cs` đúng 3 lớp và các SP nghiệp vụ liên quan; đăng ký Compile vào project. Form con mở dạng MDI và dùng cơ chế không mở trùng của Main.
2. Thêm menu trên Main. Nên gán rõ `menu.Tag = typeof(TenFormMoi)` và handler mở đúng form. Metadata vẫn có thể suy ra handler thông thường/generic; Tag giúp giữ ánh xạ rõ ràng khi handler phức tạp.
3. Build, mở Đồng bộ menu → Quét lại → chọn dòng menu mới → kiểm tra form và danh sách action.
4. Chọn **Xuất script màn hình**, lưu vào `database/GPB_PQ_Register_<TenManHinh>_<version>.sql`. Script có đủ Category/Page/Group/Function, form/namespace/assembly/handler, action và lời gọi SP cấp quyền SysAdmin. Nếu form có nhiều menu, xuất từng menu hoặc chọn **Xuất script toàn bộ**.
5. Khi giao tính năng mới, phải đóng gói script này cùng source và tăng version theo bản phát hành; không chỉ yêu cầu người triển khai tự quét menu. Script gọi SP V11 nên cần installer 01 trên DB đích; không ghi mật khẩu SysAdmin vào script đăng ký màn hình.
6. Chạy script trên DB GPB, đăng nhập SysAdmin để kiểm tra menu và action. Cấp quyền cho các user nghiệp vụ khác theo chức năng phân quyền hiện có.

Chức năng xuất script phản ánh cả ánh xạ form vừa chỉnh ở bản xem trước; không cần lưu DB trước khi xuất. Export chỉ đọc source metadata và ghi file SQL tại vị trí đã chọn.

## Các menu chưa có form trong source

Các lệnh dưới đây vẫn được đăng ký Function + VIEW cho SysAdmin. Handler rỗng hoặc chưa gắn handler không có form nghiệp vụ để quét. Bản cập nhật không tự xây dựng các chức năng đang để trống này.

| Control | Caption | Handler hiện có |
| --- | --- | --- |
| `bar_HC_PPThanhToan` | PP Thanh Toán | `barPPThanhToan_ItemClick` |
| `bar_HC_HeSoQuyChuan` | Hệ số quy chuẩn | `barHeSoQuyChuan_ItemClick` |
| `bar_HC_TyLeQuyDoi` | DM Tỷ lệ quy đổi | `barTyLeQuyDoi_ItemClick` |
| `bbi_HC_ThanhToan` | Thanh toán | `bbiThanhToan_ItemClick` |
| `bbi_HC_HoaDon` | Hoá đơn | `bbiHoaDon_ItemClick` |
| `bbi_HC_CongNo` | Theo dõi công nợ | `bbiCongNo_ItemClick` |
| `bbi_HC_DinhMuc` | Định mức sử dụng | `bbiDinhMuc_ItemClick` |
| `bbi_HC_KiemKe` | Kiểm kê | `bbiKiemKe_ItemClick` |
| `bbi_HC_ChotKy` | Chốt kỳ | `bbiChotKy_ItemClick` |
| `bbi_HC_TheKho` | Thẻ kho | `bbiTheKho_ItemClick` |
| `bbiBCTonKho` | Bái cáo tồn kho | `` |
| `bbiBCNhapKho` | Báo cáo nhập kho | `` |
| `bbiBCXuatKho` | Báo cáo xuất kho | `` |
| `bbiBCHieuXuat` | Báo cáo hiệu suất sử dụng | `` |
| `bbiBCTienDoThanhToan` | Báo cáo tiến độ thanh toán | `` |
| `bbiBCCongNo` | Báo cáo công nợ | `` |
| `bbiBCHieuSuat` | Báo cáo hiệu suất sử dụng HC | `` |
| `bbiBCTTSuDung` | Báo cáo Tình trạng sử dụng | `` |
| `barLyLichMay` | Lý lịch máy | `` |
| `barKiemTraMay` | Kiểm tra máy | `` |
| `barTempDaiThe` | Template Miêu tả đại thể | `barTempDaiThe_ItemClick` |
| `barDMMayXlyMo` | DM máy xử lý mô | `` |
| `barProtocolXlyMo` | Protocol xử lý mô | `` |
| `barDMMayNhuom` | Danh mục máy nhuộm | `` |
| `barDMHoaChatNhuom` | Danh mục hoá chất nhuộm | `` |
| `barProtocolNhuom` | Protocol Nhuộm | `` |
| `barDMDinhMucHC` | Danh mục định mức | `` |
| `bbiCheckPoint` | Check Point Tissue | `` |
| `barDMTyLeQuyDoi_Lot` | DM Tỷ lệ Quy đổi LOT | `barDMTyLeQuyDoi_Lot_ItemClick` |
| `barButtonItem23` | Vai trò | `` |
| `barButtonItem6` | barButtonItem6 | `` |
| `barButtonItem7` | barButtonItem7 | `` |
| `barButtonItem9` | barButtonItem9 | `` |
| `barButtonItem10` | barButtonItem10 | `` |
| `barButtonItem11` | barButtonItem11 | `` |
| `barButtonItem17` | barButtonItem17 | `` |
| `barButtonItem18` | barButtonItem18 | `` |
| `barButtonItem19` | barButtonItem19 | `` |
| `barButtonItem8` | barButtonItem8 | `` |
| `barButtonItem20` | barButtonItem20 | `` |
| `barButtonItem28` | barButtonItem28 | `` |
