# PathoSoft v1.1.0

Gói phát hành: `PathoSoft_v1.1.0_Remove-Whitelist_Update-AppConfig_20260825.zip`

## Thay đổi

- Nhập nguyên trạng `app.config` người dùng cung cấp vào project `PathoSoft`.
- Loại bỏ kiểm tra whitelist khỏi `Program.Main()`; ứng dụng mở trực tiếp `frm_Login`.
- Xóa menu, handler và resource của màn hình quản lý whitelist.
- Xóa các form chặn/quản lý/import whitelist và toàn bộ lớp BUS, DAO, DTO dành riêng cho chức năng này.
- Xóa các tham chiếu compile/project và assembly `System.Management` không còn sử dụng.
- Xóa hai bảng whitelist/log cùng toàn bộ stored procedure whitelist khỏi hai snapshot SQL.
- Thêm `Database/HOTFIX_Remove_DeviceWhitelist_All.sql` để dọn object và metadata phân quyền trên database đã triển khai.

## Lưu ý nâng cấp database

Với database hiện hữu, sao lưu trước rồi chạy `Database/HOTFIX_Remove_DeviceWhitelist_All.sql` một lần. Hotfix xóa vĩnh viễn dữ liệu trong `GPB_SYS_DeviceWhitelist` và `GPB_SYS_DeviceAccessLog` nếu hai bảng còn tồn tại.

Database cài mới chỉ cần dùng `00_Create_GPB_PathoSoft.sql` và `GPB_PathoSoft_structure.sql`; không chạy tiếp file `GPB_PathoSoft_Data.sql` trên cùng database vì đây là snapshot cấu trúc con.

## Kiểm tra bàn giao

- `app.config` trong source khớp byte với file đính kèm; SHA-256: `0c6eee83029087fc24a5a65e68ad88e88d1381a175b868ddffee399a0cb93f72`.
- Không còn đường add/check whitelist trong C#, project file, resource hoặc hai snapshot SQL.
- Các từ khóa/object whitelist chỉ còn trong hotfix để nhận diện và xóa object cũ, cùng tài liệu phát hành này.
- Các project/resource/config được kiểm tra cấu trúc tĩnh. Chưa build nhị phân do môi trường kiểm tra không có .NET Framework/DevExpress trên Windows.
