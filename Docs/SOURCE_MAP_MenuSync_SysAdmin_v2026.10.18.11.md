# Bản đồ nhánh đồng bộ menu / phân quyền

Version: **v2026.10.18.11**. Cập nhật có phạm vi trên bản tích lũy v2026.10.18.10.

| File | Vai trò / hàm chính |
| --- | --- |
| `PathoSoft/frmFormMain.cs` | `btnSyncMenu_ItemClick` mở tab duy nhất qua `OpenMdiForm<FrmSoftwareFunction>()`; `RefreshMenuPermissions` nạp lại quyền sau commit. |
| `PathoSoft/09.0.Phan_Quyen/FrmSoftwareFunction.cs` | `ScanMenus`, `ApplySearch`, `ShowSelectedMenu`, `btnSyncAll_Click`, `ExportSql`: điều phối xem trước, lọc, gán form, đồng bộ bất đồng bộ và xuất script. |
| `PathoSoft/09.0.Phan_Quyen/FrmSoftwareFunction.Designer.cs` | Control và event UI; chỉ panel Dock, control Anchor, lookup cây/search, hai grid đọc. |
| `PathoSoft/09.0.Phan_Quyen/MenuSynchronizationScanner.cs` | `Scan`, `ResolveForm`, `AssignForm`: hợp nhất metadata Ribbon, ánh xạ DB và action thành snapshot. |
| `PathoSoft/09.0.Phan_Quyen/FormMainScanner.cs` | `ScanFromMainForm`, `ScanFromRibbon`, `ScanRibbonCategories/Pages/Groups`, `ScanBarItemRecursive`: cây menu, lệnh chưa gắn nhóm, form và assembly. |
| `PathoSoft/09.0.Phan_Quyen/FormCommandMetadata.cs` | `Read`, `ReadCore`, `ReadInstructions`, `ResolveTargetForm`: đọc IL và binding thực tế, cache theo Type, không chạy constructor. |
| `PathoSoft/09.0.Phan_Quyen/FormActionScanner.cs` | `ScanActions(Type)`, `ScanActions(Form)`, `ResolveActionCode/Name/HandlerMethodName`: một command cho mỗi control hỗ trợ. |
| `PathoSoft/09.0.Phan_Quyen/FrmFunctionAction.cs` | Màn hình đồng bộ action riêng vẫn sử dụng được; quét theo Type, không khởi tạo form nghiệp vụ. |
| `DTO/PhanQuyen/MenuSynchronizationDto.cs` | `MenuSyncNodeDto`, `MenuSyncActionDto`, `MenuSyncSnapshotDto`, `MenuSyncResultDto`. Kế thừa DTO phân quyền hiện có. |
| `BUS/PhanQuyen/MenuSynchronizationBus.cs` | `Validate`, `Synchronize`, `SynchronizeActions`, `BuildRegistrationScript`: kiểm tra dữ liệu và xuất script toàn bộ/một menu kèm cấp cha. |
| `BUS/PhanQuyen/FunctionActionBus.cs` | `SaveSelectedActions` gọi luồng SP mới để luôn cấp quyền SysAdmin cùng transaction. Các API đọc/xóa cũ giữ lại cho các caller khác. |
| `DAO/PhanQuyen/MenuSynchronizationDao.cs` | `GetCatalog`, `Synchronize`, `SynchronizeActions`, `BuildPayload`: XML tham số hóa, kết nối GPB riêng, chỉ CommandType.StoredProcedure. |
| `DTO/DTO.csproj`, `DAO/DAO.csproj`, `BUS/BUS.csproj` | Compile lớp mới đúng tầng. |
| `PathoSoft/PathoSoft.csproj` | Compile hai helper UI mới; thêm reference DevExpress.XtraDialogs.v23.2. |
| `database/01_GPB_PQ_MenuSync_SysAdmin_v2026.10.18.11.sql` | Cài ba SP, tạo SysAdmin theo mật khẩu ứng dụng hiện hành, cấp quyền dữ liệu đang có. |
| `database/02_GPB_PQ_SeedAllMenus_v2026.10.18.11.sql` | Snapshot menu/form/action hiện tại, chạy lại an toàn. |
| `database/03_GPB_PQ_Register_FrmSoftwareFunction_v2026.10.18.11.sql` | Script riêng cho màn hình đồng bộ đã thiết kế lại; cấu trúc tương đương tính năng export. |

## DB

Không tạo/ALTER bảng. Tận dụng các bảng sau:

| Bảng | Dữ liệu |
| --- | --- |
| `GPB_PQ_Category` → `GPB_PQ_Page` → `GPB_PQ_Group` | Cấp cha của menu. |
| `GPB_PQ_Function` | FunctionCode/Name; FormName, NamespaceName, AssemblyName, HandlerName, ControlName; trạng thái hiển thị và thứ tự. |
| `GPB_PQ_Action` | Mã action chung, tên, loại UI/SYSTEM. |
| `GPB_PQ_FunctionAction` | Mapping action vào menu theo FunctionID, ActionID, ControlName/EventName. |
| `GPB_PQ_User` | Tài khoản ứng dụng SysAdmin; Passwork đúng định dạng hiện tại. |
| `GPB_PQ_UserFunctionPermission` | SysAdmin được IsAllowView=1 cho mọi Function. |
| `GPB_PQ_UserActionPermission` | SysAdmin được IsAllowed=1 cho mọi FunctionAction. |

| SP mới | Hợp đồng |
| --- | --- |
| `usp_GPB_PQ_Menu_Catalog_V11` | Đọc metadata cây phân quyền đang lưu, kể cả cấp cha trống; kết nối GPB riêng được dispose sau khi đọc. |
| `usp_GPB_PQ_SysAdmin_EnsureAndGrant_V11` | `@InitialPasswork` chỉ cần khi tạo user; `@Actor`; OUTPUT UserID/MenuGrantCount/ActionGrantCount. Không trả resultset. |
| `usp_GPB_PQ_Menu_Synchronize_V11` | `@Payload xml`, `@Actor`, tùy chọn `@FunctionID` cho chế độ chỉ action. Trả một dòng MenuCount/ActionCount/SysAdminUserID/MenuGrantCount/ActionGrantCount sau khi hoàn tất. |

XML: `MenuSync/Nodes/Node` mang key/parent/kind/code/name/control/form/assembly/ns/handler/order; `MenuSync/Actions/Action` mang function/code/name/control/event/order. Chế độ chỉ action dùng Nodes rỗng và FunctionID đã có. Các SP ghi dùng cùng transaction và khóa `GPB_PQ_MENU_SYNC_V11`.

## Quy tắc cho các lần cập nhật sau

- Màn hình mới phải có menu/Tag xác định form, metadata action và **script đăng ký dưới database, cấp quyền SysAdmin trong cùng transaction**. Giao script cùng các file source có thay đổi, giữ đường dẫn và tăng version.
- Dùng nút Xuất script màn hình/toàn bộ để lấy payload thật, tránh nhập thủ công ActionCode hoặc FunctionID. Script không phụ thuộc ID sinh ở máy phát triển.
- Không đổi SQL nghiệp vụ khi chỉ cập nhật nhánh phân quyền. Giữ nguyên nhận mẫu, kết quả, report, HSM/HIS và quy tắc ký.
- Script v2026.10.18.1 vẫn bất biến theo quy định riêng của phiên bản đó. Không khôi phục source v2026.10.17.43 đã hủy.
