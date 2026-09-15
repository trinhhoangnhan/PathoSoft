# Business Rules - Hệ thống phân quyền GPB_PQ_

## 1. Phạm vi

Hệ thống phân quyền áp dụng cho các thành phần:

- User
- Category
- Page
- Group
- Function
- Action
- Phân quyền màn hình
- Phân quyền action

---

## 2. Cấu trúc chức năng

## BR-01. Cây chức năng chuẩn
Cây chức năng phần mềm được tổ chức theo đúng 4 cấp:

- Category
- Page
- Group
- Function

## BR-02. Quan hệ phân cấp
- Một `Category` có nhiều `Page`.
- Một `Page` có nhiều `Group`.
- Một `Group` có nhiều `Function`.
- Một `Function` thuộc duy nhất một `Group`.

## BR-03. Function là menu item cuối
`Function` là đơn vị chức năng cuối cùng mà người dùng bấm để mở màn hình.

## BR-04. Một Function tương ứng một màn hình chức năng
Mỗi `Function` đại diện cho một màn hình hoặc một điểm vào nghiệp vụ riêng biệt.

---

## 3. Action

## BR-05. Action là thao tác trên màn hình
`Action` là thao tác mà user được phép thực hiện trong màn hình, ví dụ:
- VIEW
- ADD
- EDIT
- DELETE
- PRINT
- APPROVE
- UNAPPROVE
- SUBMIT
- CANCELSUBMIT

## BR-06. Action chuẩn dùng chung
Danh mục action chuẩn được quản lý tập trung tại `GPB_PQ_Action`.

## BR-07. Không phải Function nào cũng có cùng action
Action thực tế của từng màn hình được xác định thông qua `GPB_PQ_FunctionAction`.

## BR-08. FunctionAction là đơn vị gắn action vào màn hình
Mỗi record `GPB_PQ_FunctionAction` xác định:
- function nào
- có action nào
- control nào trên form
- event nào xử lý

---

## 4. Quyền user

## BR-09. Phân quyền có 2 cấp
Hệ thống có 2 lớp quyền:

### Cấp 1
Quyền truy cập màn hình, lưu tại `GPB_PQ_UserFunctionPermission`.

### Cấp 2
Quyền thao tác action trong màn hình, lưu tại `GPB_PQ_UserActionPermission`.

## BR-10. Quyền màn hình là điều kiện tiên quyết
Nếu user không có quyền vào màn hình thì mọi action của màn hình đó đều không có hiệu lực.

## BR-11. Quyền màn hình lưu theo Function
Quyền truy cập màn hình chỉ được lưu ở mức `Function`, không lưu trực tiếp ở `Category`, `Page`, `Group`.

## BR-12. Quyền action lưu theo FunctionAction
Quyền action phải lưu theo `FunctionAction`, không lưu trực tiếp theo `Action`.

## BR-13. Check là accept, uncheck là deny
Trong màn hình phân quyền:
- check = cho phép
- uncheck = không cho phép

## BR-14. Giá trị quyền phải lưu tường minh
Hệ thống ưu tiên lưu bản ghi quyền với giá trị bit rõ ràng:
- `1` = allow
- `0` = deny

Không phụ thuộc vào việc có hay không có record để suy luận quyền.

---

## 5. Quy tắc hiệu lực quyền

## BR-15. Điều kiện để mở màn hình
User chỉ được mở màn hình khi:
- tồn tại record trong `GPB_PQ_UserFunctionPermission`
- `IsAllowView = 1`

## BR-16. Điều kiện để thực hiện action
User chỉ được thực hiện action khi đồng thời:
- `IsAllowView = 1`
- `IsAllowed = 1` cho action tương ứng

## BR-17. Công thức hiệu lực
`EffectiveAction = FunctionViewPermission AND ActionPermission`

## BR-18. Thiếu quyền mặc định là deny
Nếu không tìm thấy cấu hình quyền hoặc không tìm thấy mapping action thì hệ thống phải xử lý theo hướng không cho phép.

---

## 6. Quy tắc đồng bộ menu từ frmFromMain

## BR-19. Nguồn menu chuẩn
Nguồn danh mục menu chuẩn được lấy từ `frmFromMain`.

## BR-20. Quy tắc ánh xạ control
- `RibbonPageCategory` -> `Category`
- `RibbonPage` -> `Page`
- `RibbonPageGroup` -> `Group`
- `BarButtonItem` -> `Function`

## BR-21. Thêm mới không được trùng
Khi scan từ `frmFromMain`, nếu record đã tồn tại theo business key thì không được thêm mới trùng lặp.

## BR-22. FunctionCode nên lấy theo Name control
`FunctionCode` nên dùng giá trị `Name` của `BarButtonItem` để ổn định khi check quyền runtime.

## BR-23. FunctionName lấy theo Caption
`FunctionName` lấy theo `Caption` của menu item để hiển thị.

## BR-24. Trạng thái hiển thị menu gốc cần được lưu
Nếu menu trên `frmFromMain` đang `Visibility = Never` hoặc `Visible = false` thì nên lưu cờ kỹ thuật để phục vụ kiểm tra và đối chiếu.

---

## 7. Quy tắc scan action từ form

## BR-25. Action chi tiết được scan từ từng form chức năng
Các action như:
- Add
- Edit
- Delete
- Approve
- Print
- grid edit
- button action khác

được scan từ từng form và ghi vào `GPB_PQ_FunctionAction`.

## BR-26. Một action của form cần có thông tin kỹ thuật tối thiểu
Nên lưu:
- `ControlName`
- `EventName`

## BR-27. Cùng ActionCode ở form khác nhau là quyền khác nhau
Ví dụ:
- `EDIT` của `btnTiepNhan`
- `EDIT` của `bbiGrossing`

là hai quyền khác nhau vì thuộc hai `FunctionAction` khác nhau.

---

## 8. Quy tắc dữ liệu

## BR-28. Mỗi User - Function chỉ có một record quyền
Khóa nghiệp vụ duy nhất:
- `UserID + FunctionID`

## BR-29. Mỗi User - FunctionAction chỉ có một record quyền
Khóa nghiệp vụ duy nhất:
- `UserID + FunctionActionID`

## BR-30. Mỗi Function - Action - ControlName chỉ có một mapping
Khóa nghiệp vụ duy nhất:
- `FunctionID + ActionID + ControlName`

## BR-31. ActionCode phải chuẩn hóa toàn hệ thống
Không cho phép dùng nhiều mã khác nhau cho cùng một ý nghĩa, ví dụ:
- không vừa dùng `DELETE` vừa dùng `XOA`
- không vừa dùng `APPROVE` vừa dùng `DUYET`

---

## 9. Quy tắc giao diện phân quyền

## BR-32. Category/Page/Group chỉ là lớp hiển thị
Ba cấp:
- Category
- Page
- Group

được dùng để hiển thị cây và thao tác check/uncheck theo nhóm.

## BR-33. Quyền thực tế vẫn lưu ở Function và FunctionAction
Khi user check một `Category`, `Page` hoặc `Group`, hệ thống phải phân rã thành các record quyền ở level `Function` và `FunctionAction`.

## BR-34. Uncheck Function phải kéo theo deny action
Khi một `Function` bị bỏ quyền truy cập, toàn bộ action bên dưới function đó phải được chuyển về deny để tránh mâu thuẫn dữ liệu.

---

## 10. Quy tắc runtime

## BR-35. Menu không có quyền thì không mở được
Nếu user click menu không có quyền, hệ thống phải chặn và thông báo không có quyền.

## BR-36. Không chỉ ẩn nút, phải chặn logic
Việc ẩn hoặc disable button chỉ là lớp giao diện. Trước khi xử lý nghiệp vụ phải kiểm tra quyền lại trong code.

## BR-37. Thiếu mapping action phải coi là không có quyền
Nếu form có button nhưng chưa khai báo `FunctionAction`, hệ thống mặc định deny action đó.

## BR-38. Quyền phải được nạp lại theo user đăng nhập
Khi đổi user hoặc đăng nhập lại, cache quyền runtime phải được làm mới.

---

## 11. Quy tắc vận hành

## BR-39. User ngưng hoạt động không được cấp quyền mới
Nếu `GPB_PQ_User.IsActive = 0` thì user không còn hiệu lực sử dụng hệ thống.

## BR-40. Danh mục ngưng hoạt động không được dùng trong runtime
Nếu `Category`, `Page`, `Group`, `Function`, `Action`, `FunctionAction` có `IsActive = 0` thì không được đưa vào quyền runtime.

## BR-41. Hệ thống ưu tiên tính nhất quán dữ liệu hơn sự thuận tiện nhập liệu
Mọi thao tác cấp quyền hàng loạt phải bảo đảm không tạo dữ liệu mâu thuẫn giữa:
- quyền màn hình
- quyền action

---

## 12. Kết luận

Bộ rule này xác định rõ:

- đơn vị chức năng là `Function`
- đơn vị thao tác là `FunctionAction`
- quyền runtime được tính theo 2 lớp
- `Category / Page / Group` chỉ là cấu trúc hiển thị
- mọi tình huống không rõ quyền phải xử lý theo hướng deny
