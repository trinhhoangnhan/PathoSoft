# Nguyên tắc xử lý phân quyền runtime bằng C#

## 1. Mục tiêu runtime

Hệ thống runtime phải bảo đảm 4 việc:

1. Người dùng chỉ nhìn thấy hoặc chỉ mở được các menu được cấp quyền.
2. Khi đã vào form, user chỉ được thao tác các action được cấp.
3. Quyền màn hình là điều kiện tiên quyết; không có quyền màn hình thì không xét action.
4. Cơ chế kiểm tra quyền phải thống nhất cho toàn hệ thống, không hardcode rải rác.

---

## 2. Bảng dữ liệu runtime sử dụng

### 2.1 Quyền màn hình
- `GPB_PQ_UserFunctionPermission`
- Trường quyết định: `IsAllowView`

### 2.2 Quyền action
- `GPB_PQ_UserActionPermission`
- Bảng trung gian action của form: `GPB_PQ_FunctionAction`
- Trường quyết định: `IsAllowed`

### 2.3 Cây chức năng
- `GPB_PQ_Category`
- `GPB_PQ_Page`
- `GPB_PQ_Group`
- `GPB_PQ_Function`

---

## 3. Nguyên tắc tổng quát

### Rule 1
Menu chỉ được hiển thị hoặc enable khi user có `IsAllowView = 1` trên `Function`.

### Rule 2
Action chỉ được dùng khi đồng thời thỏa:
- user có quyền vào màn hình
- user có quyền action tương ứng

### Rule 3
Không check quyền theo `ActionCode` đơn lẻ.
Luôn check theo `FunctionActionID` hoặc cặp:
- `FunctionCode`
- `ActionCode`

### Rule 4
Không hardcode `if (user == "admin") ...` trong form nghiệp vụ.
Mọi quyết định phải đi qua service phân quyền.

---

## 4. Kiến trúc code khuyến nghị

## 4.1 Lớp domain model

```csharp
public sealed class UserFunctionPermissionDto
{
    public int UserId { get; set; }
    public int FunctionId { get; set; }
    public string FunctionCode { get; set; }
    public string FunctionName { get; set; }
    public bool IsAllowView { get; set; }
}

public sealed class UserActionPermissionDto
{
    public int UserId { get; set; }
    public long FunctionActionId { get; set; }
    public int FunctionId { get; set; }
    public string FunctionCode { get; set; }
    public string ActionCode { get; set; }
    public string ActionName { get; set; }
    public string ControlName { get; set; }
    public bool IsAllowed { get; set; }
}
```

---

## 4.2 Interface service

```csharp
public interface IPermissionService
{
    void LoadPermissions(int userId);

    bool CanView(string functionCode);

    bool CanDo(string functionCode, string actionCode);

    UserFunctionPermissionDto GetFunctionPermission(string functionCode);

    IReadOnlyList<UserActionPermissionDto> GetActionPermissions(string functionCode);

    void ApplyMenuPermissions(DevExpress.XtraBars.Ribbon.RibbonControl ribbon);

    void ApplyFormPermissions(string functionCode, System.Windows.Forms.Control rootControl);
}
```

---

## 4.3 Cache quyền theo user đăng nhập

Khuyến nghị load toàn bộ quyền một lần sau khi login thành công và lưu vào memory:

```csharp
private readonly Dictionary<string, UserFunctionPermissionDto> _functionMap
    = new Dictionary<string, UserFunctionPermissionDto>(StringComparer.OrdinalIgnoreCase);

private readonly Dictionary<string, Dictionary<string, UserActionPermissionDto>> _actionMap
    = new Dictionary<string, Dictionary<string, UserActionPermissionDto>>(StringComparer.OrdinalIgnoreCase);
```

Key đề xuất:
- function: `FunctionCode`
- action: `ActionCode`

Lợi ích:
- không query DB lặp lại nhiều lần
- tốc độ mở form nhanh
- logic đơn giản

---

## 5. Query load quyền

## 5.1 Load quyền màn hình

```sql
SELECT
    UFP.UserID,
    UFP.FunctionID,
    F.FunctionCode,
    F.FunctionName,
    UFP.IsAllowView
FROM dbo.GPB_PQ_UserFunctionPermission UFP
INNER JOIN dbo.GPB_PQ_Function F
    ON F.FunctionID = UFP.FunctionID
WHERE UFP.UserID = @UserID
  AND F.IsActive = 1;
```

## 5.2 Load quyền action

```sql
SELECT
    UAP.UserID,
    UAP.FunctionActionID,
    FA.FunctionID,
    F.FunctionCode,
    A.ActionCode,
    A.ActionName,
    FA.ControlName,
    UAP.IsAllowed
FROM dbo.GPB_PQ_UserActionPermission UAP
INNER JOIN dbo.GPB_PQ_FunctionAction FA
    ON FA.FunctionActionID = UAP.FunctionActionID
INNER JOIN dbo.GPB_PQ_Function F
    ON F.FunctionID = FA.FunctionID
INNER JOIN dbo.GPB_PQ_Action A
    ON A.ActionID = FA.ActionID
WHERE UAP.UserID = @UserID
  AND FA.IsActive = 1
  AND F.IsActive = 1
  AND A.IsActive = 1;
```

---

## 6. Load quyền sau login

```csharp
public void LoadPermissions(int userId)
{
    _functionMap.Clear();
    _actionMap.Clear();

    var functionPermissions = _permissionRepository.GetFunctionPermissions(userId);
    foreach (var item in functionPermissions)
    {
        _functionMap[item.FunctionCode] = item;
    }

    var actionPermissions = _permissionRepository.GetActionPermissions(userId);
    foreach (var item in actionPermissions)
    {
        if (!_actionMap.TryGetValue(item.FunctionCode, out var actionDict))
        {
            actionDict = new Dictionary<string, UserActionPermissionDto>(StringComparer.OrdinalIgnoreCase);
            _actionMap[item.FunctionCode] = actionDict;
        }

        actionDict[item.ActionCode] = item;
    }
}
```

---

## 7. Hàm kiểm tra quyền

## 7.1 Quyền màn hình

```csharp
public bool CanView(string functionCode)
{
    if (string.IsNullOrWhiteSpace(functionCode))
        return false;

    if (!_functionMap.TryGetValue(functionCode, out var permission))
        return false;

    return permission.IsAllowView;
}
```

## 7.2 Quyền action

```csharp
public bool CanDo(string functionCode, string actionCode)
{
    if (!CanView(functionCode))
        return false;

    if (string.IsNullOrWhiteSpace(actionCode))
        return false;

    if (!_actionMap.TryGetValue(functionCode, out var actions))
        return false;

    if (!actions.TryGetValue(actionCode, out var permission))
        return false;

    return permission.IsAllowed;
}
```

---

## 8. Xử lý tại frmFromMain

## 8.1 Nguyên tắc
Mỗi `BarButtonItem` trên menu phải map với `FunctionCode` tương ứng trong DB.

Khuyến nghị:
- `FunctionCode` chính là `Name` của `BarButtonItem`
- ví dụ:
  - `btnTiepNhan`
  - `btnPAP`
  - `barMayIn`

## 8.2 Áp quyền lên RibbonControl

```csharp
public void ApplyMenuPermissions(RibbonControl ribbon)
{
    if (ribbon == null) return;

    foreach (var item in ribbon.Items)
    {
        if (item is DevExpress.XtraBars.BarButtonItem button)
        {
            var functionCode = button.Name;
            var canView = CanView(functionCode);

            button.Visibility = canView
                ? DevExpress.XtraBars.BarItemVisibility.Always
                : DevExpress.XtraBars.BarItemVisibility.Never;

            button.Enabled = canView;
        }
    }
}
```

## 8.3 Áp quyền cho PageGroup/Page/Category

Sau khi xử lý xong menu item, tiếp tục duyệt ngược lên:

- Group không có item nào được phép -> `Visible = false`
- Page không còn group nào hiển thị -> `Visible = false`
- Category không còn page nào hiển thị -> `Visible = false`

```csharp
public static void NormalizeRibbon(RibbonControl ribbon)
{
    foreach (var category in ribbon.PageCategories)
    {
        foreach (var page in category.Pages)
        {
            foreach (var group in page.Groups)
            {
                bool hasVisibleItem = group.ItemLinks
                    .Cast<DevExpress.XtraBars.BarItemLink>()
                    .Any(x => x.Item.Visibility == DevExpress.XtraBars.BarItemVisibility.Always);

                group.Visible = hasVisibleItem;
            }

            page.Visible = page.Groups.Cast<DevExpress.XtraBars.Ribbon.RibbonPageGroup>().Any(g => g.Visible);
        }

        category.Visible = category.Pages.Cast<DevExpress.XtraBars.Ribbon.RibbonPage>().Any(p => p.Visible);
    }
}
```

---

## 9. Kiểm tra trước khi mở form

Tại handler click menu, luôn chặn từ đầu:

```csharp
private readonly IPermissionService _permissionService;

private void OpenFormByPermission(string functionCode, Func<Form> factory)
{
    if (!_permissionService.CanView(functionCode))
    {
        XtraMessageBox.Show("Bạn không có quyền truy cập chức năng này.");
        return;
    }

    using (var frm = factory())
    {
        frm.ShowDialog();
    }
}
```

Ví dụ:

```csharp
private void btnTiepNhan_ItemClick(object sender, ItemClickEventArgs e)
{
    OpenFormByPermission("btnTiepNhan", () => new frmTiepNhan());
}
```

---

## 10. Áp quyền trong form chức năng

## 10.1 Nguyên tắc
Mỗi form phải biết `FunctionCode` của chính nó.

Khuyến nghị:
- khai báo hằng trong form
- hoặc truyền từ nơi mở form

```csharp
private const string FunctionCode = "btnTiepNhan";
```

## 10.2 Quyền action chuẩn

Ví dụ với các button chuẩn:

```csharp
private void ApplyActionPermission()
{
    btnThem.Enabled = _permissionService.CanDo(FunctionCode, "ADD");
    btnSua.Enabled = _permissionService.CanDo(FunctionCode, "EDIT");
    btnXoa.Enabled = _permissionService.CanDo(FunctionCode, "DELETE");
    btnIn.Enabled = _permissionService.CanDo(FunctionCode, "PRINT");
    btnDuyet.Enabled = _permissionService.CanDo(FunctionCode, "APPROVE");
    btnHuyDuyet.Enabled = _permissionService.CanDo(FunctionCode, "UNAPPROVE");
}
```

---

## 10.3 Map action theo Tag để tránh hardcode
Khuyến nghị gắn `Tag = ActionCode` cho các control.

Ví dụ:
- `btnThem.Tag = "ADD"`
- `btnSua.Tag = "EDIT"`
- `btnXoa.Tag = "DELETE"`

Sau đó dùng hàm áp quyền chung:

```csharp
public void ApplyFormPermissions(string functionCode, Control rootControl)
{
    if (rootControl == null) return;

    foreach (Control control in GetAllControls(rootControl))
    {
        if (control.Tag == null) continue;

        string actionCode = control.Tag.ToString();
        bool allowed = CanDo(functionCode, actionCode);

        control.Enabled = allowed;
        control.Visible = allowed;
    }
}

private IEnumerable<Control> GetAllControls(Control parent)
{
    foreach (Control child in parent.Controls)
    {
        yield return child;

        foreach (var nested in GetAllControls(child))
            yield return nested;
    }
}
```

Nếu dùng DevExpress `BarButtonItem`, `SimpleButton`, `GridColumn` thì nên viết thêm overload riêng.

---

## 11. Xử lý action grid

Các thao tác như:
- edit trên grid
- delete trên grid
- duyệt dòng
- hủy duyệt dòng

không nên để chạy trực tiếp mà không kiểm tra quyền.

Ví dụ:

```csharp
private void repositoryItemButtonEdit_Edit_Click(object sender, EventArgs e)
{
    if (!_permissionService.CanDo(FunctionCode, "EDIT"))
    {
        XtraMessageBox.Show("Bạn không có quyền sửa dữ liệu.");
        return;
    }

    DoEdit();
}
```

---

## 12. Xử lý form chưa khai báo action

Nếu form chưa có record trong `GPB_PQ_FunctionAction` cho action nào đó thì mặc định:
- `deny`

Điều này an toàn hơn `allow`.

```csharp
public bool CanDo(string functionCode, string actionCode)
{
    if (!CanView(functionCode))
        return false;

    if (!_actionMap.TryGetValue(functionCode, out var actions))
        return false;

    if (!actions.TryGetValue(actionCode, out var permission))
        return false;

    return permission.IsAllowed;
}
```

---

## 13. Mẫu repository khuyến nghị

```csharp
public interface IPermissionRepository
{
    List<UserFunctionPermissionDto> GetFunctionPermissions(int userId);
    List<UserActionPermissionDto> GetActionPermissions(int userId);
}
```

Khuyến nghị tách:
- Repository: lấy dữ liệu
- Service: xử lý nghiệp vụ
- UI: chỉ gọi service

---

## 14. Trình tự runtime chuẩn

### Bước 1
User login thành công.

### Bước 2
Gọi `LoadPermissions(userId)`.

### Bước 3
Tại `frmFromMain_Load`:
- `ApplyMenuPermissions(ribbonControl1)`
- `NormalizeRibbon(ribbonControl1)`

### Bước 4
Khi click menu:
- kiểm tra `CanView(functionCode)`
- nếu true thì mở form

### Bước 5
Khi form load:
- gọi `ApplyFormPermissions(FunctionCode, this)`

### Bước 6
Tại các action nghiệp vụ quan trọng:
- kiểm tra lại `CanDo(functionCode, actionCode)` trước khi thực thi

---

## 15. Nguyên tắc bảo mật bắt buộc

1. Không chỉ ẩn nút rồi cho rằng đã an toàn.
2. Trước khi thực thi action phải kiểm tra quyền lần nữa trong code.
3. Nếu action liên quan cập nhật/xóa/duyệt dữ liệu, nên kiểm tra cả ở tầng service nghiệp vụ.
4. Mặc định thiếu quyền = deny.

---

## 16. Khuyến nghị mở rộng

1. Có thể thêm `PermissionContext.CurrentUser`.
2. Có thể cache theo phiên đăng nhập.
3. Có thể thêm `RefreshPermissions()` khi admin sửa quyền xong.
4. Có thể viết base form:

```csharp
public abstract class BasePermissionForm : XtraForm
{
    protected abstract string FunctionCode { get; }

    protected IPermissionService PermissionService { get; }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        PermissionService.ApplyFormPermissions(FunctionCode, this);
    }
}
```

---

## 17. Kết luận

Runtime phải đi theo chuỗi thống nhất:

- đăng nhập
- nạp quyền
- áp quyền menu
- kiểm tra trước khi mở form
- áp quyền action khi form load
- kiểm tra lại trước khi thực thi nghiệp vụ

Đây là cách triển khai an toàn, dễ bảo trì và phù hợp với WinForms + DevExpress + .NET Framework 4.8.
