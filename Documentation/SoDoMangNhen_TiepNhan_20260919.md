# Sơ đồ mạng nhện – nâng cấp màn hình tiếp nhận

## Luồng source code

```mermaid
flowchart TD
    UI["frmTiepNhan<br/>WinForms + DevExpress"]
    DTO["TTXacNhanDTO<br/>DanhMucTiepNhanDTO"]
    BUS["TTXacNhanBUS<br/>DanhMucTiepNhanBUS"]
    DAO["TTXacNhanDAO<br/>DanhMucTiepNhanDAO"]
    DB["SQL Server 2017<br/>Stored procedures"]

    UI --> DTO
    UI --> BUS
    BUS --> DAO
    DAO --> DTO
    DAO --> DB
```

```mermaid
flowchart TD
    TN["frmTiepNhan"]
    NN["comNguoiNhan"]
    NTH["comNoiThuHien"]
    KTM["comKichThuocMau"]
    SAVE["Xác nhận / cập nhật mẫu"]
    EMP["GPB_DM_NHANVIEN"]
    TB1["GPB_DM_NOITHUCHIEN"]
    TB2["GPB_DM_KICHTHUOCMAU"]
    HIS["Danh mục bác sĩ HIS"]
    POS["txtViTriLayMau"]
    NM["GPB_NHANMAU"]

    TN --> NN --> EMP
    TN --> NTH --> TB1
    TN --> KTM --> TB2
    TN --> SAVE --> NM
    EMP -. "NguoiNhan" .-> NM
    TB1 -. "IDNoiThucHien" .-> NM
    TB2 -. "IDKichThuocMau" .-> NM
    HIS --> POS
    HIS --> EMP
```

## Ánh xạ xử lý

| Nhánh | UI | BUS/DAO | Stored procedure | Bảng |
|---|---|---|---|---|
| Người nhận mẫu | `comNguoiNhan` | `DanhMucTiepNhanBUS/DAO.GetNhanVienNhanMau` | `usp_GPB_DM_NHANVIEN_GetDangSuDung` | `GPB_DM_NHANVIEN` |
| Nơi thực hiện | `comNoiThuHien`, `frmDanhMucTiepNhan` | `DanhMucTiepNhanBUS/DAO` | `usp_GPB_DM_NOITHUCHIEN_Get/Save/Delete` | `GPB_DM_NOITHUCHIEN` |
| Kích thước mẫu | `comKichThuocMau`, `frmDanhMucTiepNhan` | `DanhMucTiepNhanBUS/DAO` | `usp_GPB_DM_KICHTHUOCMAU_Get/Save/Delete` | `GPB_DM_KICHTHUOCMAU` |
| Vị trí lấy mẫu HIS | `txtViTriLayMau` | `HISIntegrationBUS` | `HIS_GPB_GetDanhSachChiDinh` | Dữ liệu chỉ định HIS |
| Nhân viên từ bác sĩ HIS | `frm_ThemBsCD` | `HISIntegrationBUS/DAO` | `HIS_GPB_GetDanhMuc`, `usp_GPB_DM_NHANVIEN_UpsertTuHIS` | `GPB_DM_NHANVIEN` |
| Nhận mẫu | `setDataXacNhan`, nút xác nhận | `TTXacNhanBUS/DAO` | `usp_GPB_InsertDaXacNhan` | `GPB_NHANMAU` |
| Sửa mẫu đã nhận | `btnUpdInf_BN` | `TTXacNhanBUS/DAO` | `usp_GPB_Upd_DaXacNhan` | `GPB_NHANMAU` |
| Đọc mẫu đã nhận | danh sách/refresh | `GetThongTinSearchBUS/DAO` | `usp_GPB_GetDsDaNhan`, `usp_GPB_GetDsDaNhanBySoTB` | `GPB_NHANMAU` + danh mục |
| Phân loại dịch vụ | `frmPhanLoaiDichVu.grdDichVu` | `DanhMucSoTieuBanBUS/DAO` | `usp_GPB_DICHVU_PHANLOAI_Get/Save` | `GPB_DICHVU` + `GPB_LOAI` |
| Ma trận format | `frmPhanLoaiDichVu.grdCauHinh` | `DanhMucSoTieuBanBUS/DAO` | `usp_GPB_LOAI_CAUHINH_STB_Get/Save/Delete` | `GPB_LOAI_CAUHINH_STB` + hai bảng danh mục |
| Chọn cấu hình số tiêu bản | `comDichVu`, `comNoiThuHien`, `comKichThuocMau` | `GetThongTinSearchBUS/DAO.SearchPhanLoaiDV` | `usp_GPB_LOAI_Resolve` | `GPB_DICHVU` + `GPB_LOAI` + `GPB_LOAI_CAUHINH_STB` |
| Chọn màn hình nhập kết quả | double-click danh sách tiếp nhận/kết quả | `DanhMucSoTieuBanBUS/DAO`, `KetQuaFormFactory` | `usp_GPB_LOAI_GetManHinhNhapKQ` | `GPB_LOAI.ManHinhNhapKQ` |

## Nhánh ma trận số tiêu bản

```mermaid
flowchart TD
    CHON["Dịch vụ + nơi thực hiện + kích thước mẫu"]
    LOAI["GPB_DICHVU.IDLoaiDVu → GPB_LOAI"]
    MATRIX["GPB_LOAI_CAUHINH_STB<br/>khớp cụ thể trước, NULL là không check"]
    FORMAT["FormatSTB + LengSTB"]
    MAX["GPB_SOMAX<br/>số chạy theo IDLoai"]
    SAVE["Transaction: resolve lại cấu hình → kiểm tra số kế tiếp → INSERT mẫu → UPDATE số max"]

    CHON --> LOAI --> MATRIX --> FORMAT
    FORMAT --> SAVE
    MAX --> SAVE
```

## Nhánh phân loại dịch vụ

```mermaid
flowchart TD
    TYPE["Chọn GPB_LOAI"]
    SERVICE["Chọn các dịch vụ GPB_DICHVU"]
    PREVIEW["Xem màn hình kết quả và ma trận format"]
    SAVECLASS["Transaction: bỏ gán cũ → gán IDLoaiDVu mới"]
    RECEIVE["Tiếp nhận resolve format theo nơi thực hiện + kích thước mẫu"]

    TYPE --> PREVIEW
    TYPE --> SERVICE --> SAVECLASS --> RECEIVE
    PREVIEW --> SERVICE
```

| Loại dịch vụ | Loại mẫu | Nơi thực hiện | Format nguồn | Template hệ thống |
|---|---|---|---|---|
| Mô bệnh học | Mẫu lớn | Không check | `26Cxxxxx` | `YYC00000` |
| Mô bệnh học | Mẫu nhỏ | Không check | `26Sxxxxx` | `YYS00000` |
| Tế bào học | Không check | phòng khám 41 | `PK26xxxxx` | `PKYY00000` |
| Tế bào học | Không check | trong khoa GPB | `26xxxxxx` | `YY000000` |
| Tế bào học (Pap KSK) | KSK | Không check | `P26xxxxx` | `PYY00000` |
| Tế bào học (Thin) | Thin | Không check | `T26xxxxx` | `TYY00000` |
| Nhuộm đặc biệt (PAS, 3 màu, Grocott, Gomori) | Không check | Không check | `26SPxxxx` | `YYSP0000` |
| Nhuộm miễn dịch huỳnh quang | Không check | Không check | `26IFxxxx` | `YYIF0000` |
| Nhuộm hóa mô miễn dịch | Không check | Không check | `26HMxxxxx` | `YYHM00000` |

## Quy tắc nghiệp vụ đã chốt

- Trạng thái chưa xác nhận: vô hiệu hóa `btnUpdInf_BN` và chặn lại trong sự kiện click.
- `comDSDoiTac` không cho chọn; hệ thống dùng mặc định `IDDoiTac = 100`.
- Khi gán `comDichVu` ở trạng thái chưa xác nhận, hệ thống đồng bộ `IDLoai`, `NhomPL`, độ dài và định dạng số tiêu bản.
- Các control đã loại bỏ được thay bằng mặc định khi insert/update: `PPMo = ''`, `IDNhanVienSale = 0`, `TyleCK = 0`, `DienGiaiPPMo = ''`, `IDMoTang = 0`.
- Danh mục nơi thực hiện và kích thước mẫu dùng xóa mềm: `TrangThai = 1`. Dữ liệu lịch sử trong `GPB_NHANMAU` vẫn giữ liên kết.
- Mỗi danh mục chỉ có tối đa một dòng `MacDinh = 1`; khi chọn mặc định mới, mặc định cũ tự động được bỏ. Dòng mặc định phải ở trạng thái đang sử dụng.
- Khi mở màn hình tiếp nhận hoặc tạo hồ sơ mới, `comNoiThuHien` và `comKichThuocMau` tự chọn giá trị mặc định đang hoạt động.
- `txtViTriLayMau` nhận trực tiếp giá trị `ViTriLayMau` của chỉ định HIS đang chọn.
- `NguoiNhan` lưu chuỗi mã nhân viên được chọn, phân cách theo định dạng của `CheckedComboBoxEdit`, tối đa 500 ký tự.
- Chức năng **Thêm NV nhận mẫu** lấy bác sĩ HIS đang sử dụng, thêm mới hoặc cập nhật `GPB_DM_NHANVIEN`; không xóa nhân viên nhập thủ công.
- `GPB_LOAI` chỉ giữ loại nghiệp vụ và màn hình nhập kết quả. Format theo tổ hợp nằm tại `GPB_LOAI_CAUHINH_STB`; không nhân bản `IDLoai` cho cùng một loại.
- `NULL` ở `IDNoiThucHien` hoặc `IDKichThuocMau` nghĩa là **Không check**. Khi có nhiều dòng phù hợp, cấu hình có nhiều điều kiện cụ thể hơn được ưu tiên.
- `frmPhanLoaiDichVu` cho phép thêm, sửa và ngưng sử dụng từng dòng ma trận. Thao tác ngưng chỉ cập nhật `TrangThai = 1`, không xóa vật lý cấu hình đã từng dùng.
- Cả lưới dịch vụ và lưới ma trận là `ExtraGridView`; tìm kiếm dùng điều kiện `Contains`.
- Chỉ ba màn hình được chấp nhận: `frmKetQuaFNA`, `frmKetQuaGPB`, `frmKQTeBaoPAP`. Việc mở form dùng danh sách cho phép, không tạo form bằng reflection.
- `YY` được thay bằng năm hiện tại; vùng `0` là số chạy. Vì vậy template không bị cố định ở năm 2026.
- Khi đổi một trong ba giá trị dịch vụ/nơi thực hiện/kích thước mẫu ở trạng thái chưa xác nhận, số preview cũ bị xóa và được tạo lại theo đúng tổ hợp.
- Số chạy vẫn quản lý theo `IDLoai` trong `GPB_SOMAX`; các format của cùng loại dùng chung dãy số để giữ tương thích dữ liệu hiện có.
- Khi xác nhận, DAO resolve và khóa lại dòng `GPB_LOAI_CAUHINH_STB` theo đúng dịch vụ/nơi thực hiện/kích thước mẫu, sau đó khóa `GPB_SOMAX`, kiểm tra số kế tiếp, INSERT mẫu và UPDATE số max trong cùng transaction. Nếu quản trị đổi/ngưng cấu hình hoặc người khác đã nhận số preview thì toàn bộ thao tác bị hủy.

## Cài đặt

1. Sao lưu database và source hiện tại.
2. Nếu chưa có hai danh mục, chạy `Database/Patches/20260919_TiepNhan_DanhMucMoi.sql` trước.
3. Chạy `Database/Patches/20260921_GPB_LOAI_MaTranSoTieuBan.sql`; script tự bổ sung các kích thước mẫu/nơi thực hiện bắt buộc nếu còn thiếu.
4. Chạy `Database/Patches/20260921_PhanLoaiDichVu_MaTran.sql` để tạo SP tải/lưu phân loại dịch vụ và đổi thao tác xóa cấu hình thành ngưng sử dụng.
5. Chép các file trong gói cập nhật vào đúng thư mục tương ứng của solution và ghi đè khi được hỏi.
6. Mở `PathoSoft.sln`, kiểm tra reference DevExpress 23.2 và target .NET Framework 4.8.
7. Clean/Rebuild solution.
8. Dùng `frmPhanLoaiDichVu` để gán dịch vụ vào loại; thêm/sửa/ngưng ma trận ở khung bên phải. Cả hai lưới phải tìm kiếm được theo chuỗi con.
9. Kiểm thử chuyển một dịch vụ từ loại cũ sang loại mới, bỏ chọn và chọn lại; mỗi lần lưu phải cập nhật toàn bộ trong một transaction.
10. Kiểm thử đủ 9 dòng ma trận tại màn hình tiếp nhận và xác nhận FNA, GPB, PAP mở đúng màn hình kết quả được cấu hình.

### Kiểm thử bắt buộc sau cài đặt

| Tình huống | Kết quả mong đợi |
|---|---|
| Chọn dịch vụ + nơi thực hiện + kích thước mẫu khớp dòng cụ thể | Preview dùng đúng `FormatSTB` của dòng cụ thể, không dùng wildcard |
| Không có dòng ma trận phù hợp | Không tạo số và không cho xác nhận mẫu |
| Ngưng cấu hình sau khi một máy đã preview | Máy đó không insert mẫu, không tăng `GPB_SOMAX`; phải tạo lại số |
| Hai máy cùng preview một số | Chỉ giao dịch xác nhận trước thành công; giao dịch sau không insert và không tăng số |
| Insert `GPB_NHANMAU` thất bại | `GPB_SOMAX` giữ nguyên |
| Chuyển dịch vụ sang loại khác tại `frmPhanLoaiDichVu` | `GPB_DICHVU.IDLoaiDVu` đổi trong một transaction; lần tiếp nhận sau resolve theo loại mới |
