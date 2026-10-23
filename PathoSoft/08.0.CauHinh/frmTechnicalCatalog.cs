using System;
using System.Data;
using System.Windows.Forms;
using BUS;
using DTO;
namespace PathoSoft {
 public partial class frmTechnicalCatalog:DevExpress.XtraEditors.XtraForm {
  private DataTable data;
  public frmTechnicalCatalog() {InitializeComponent();}
  private string Kind {get{return type.SelectedIndex==1?"QT":"TB";}}
  private void Form_Load(object sender,EventArgs e) {type.SelectedIndex=0;}
  private bool CanDiscard() {
   grid.EndEdit();if(data!=null)BindingContext[data].EndCurrentEdit();
   return data==null || data.GetChanges()==null || MessageBox.Show(this,"Bỏ các thay đổi chưa lưu?","Danh mục",MessageBoxButtons.YesNo)==DialogResult.Yes;
  }
  private int previousType;
  private bool changing;
  private void TypeChanged(object sender,EventArgs e) {
   if(changing)return;
   if(!CanDiscard()){changing=true;type.SelectedIndex=previousType;changing=false;return;}
   previousType=type.SelectedIndex;LoadData();
  }
  private void Reload_Click(object sender,EventArgs e) {if(CanDiscard())LoadData();}
  private void LoadData() {
   try {
    grid.DataSource=null;data=null;
    data=TechnicalCatalogBUS.List(Kind,true);grid.DataSource=data;
    grid.Columns["ID"].Visible=false;
    string[] names={"Ma","MaQuyetDinh","Ten","ViTri","Model","SoSerial","GhiChu","NgungSuDung"};
    string[] captions={"Mã","Mã theo QĐ","Tên","Vị trí lắp đặt / áp dụng","Model / phiên bản","Số serial","Ghi chú","Ngưng sử dụng"};
    for(int i=0;i<names.Length;i++)grid.Columns[names[i]].HeaderText=captions[i];
    foreach(DataGridViewRow row in grid.Rows) row.Cells["Ma"].ReadOnly=Convert.ToInt32(row.Cells["ID"].Value)>0;
   } catch(Exception ex){MessageBox.Show(this,ex.Message,"Không tải được danh mục");}
  }
  private void Add_Click(object sender,EventArgs e) {
   if(data==null)return;
   var row=data.NewRow();row["ID"]=0;row["Ma"]="";row["Ten"]="";row["NgungSuDung"]=false;data.Rows.Add(row);
   grid.CurrentCell=grid.Rows[grid.Rows.Count-1].Cells["Ma"];grid.BeginEdit(true);
  }
  private void Save_Click(object sender,EventArgs e) {
   try {
    grid.EndEdit();if(data!=null)BindingContext[data].EndCurrentEdit();
    if(grid.CurrentRow==null)return;
    var row=((DataRowView)grid.CurrentRow.DataBoundItem).Row;
    int savedId=TechnicalCatalogBUS.Save(new TechnicalCatalogDTO {
     ID=Convert.ToInt32(row["ID"]),Loai=Kind,Ma=Convert.ToString(row["Ma"]),Ten=Convert.ToString(row["Ten"]),
     MaQuyetDinh=Convert.ToString(row["MaQuyetDinh"]),ViTri=Convert.ToString(row["ViTri"]),Model=Convert.ToString(row["Model"]),
     SoSerial=Convert.ToString(row["SoSerial"]),GhiChu=Convert.ToString(row["GhiChu"]),NgungSuDung=Convert.ToBoolean(row["NgungSuDung"])
    });
    // Save remaining edited rows explicitly rather than losing them on refresh.
    row["ID"]=savedId;row.AcceptChanges();
    grid.CurrentRow.Cells["Ma"].ReadOnly=true;
    if(data.GetChanges()==null)LoadData();
    else MessageBox.Show(this,"Đã lưu dòng hiện tại. Còn dòng khác chưa lưu.","Danh mục");
   }catch(Exception ex){MessageBox.Show(this,ex.Message,"Không lưu được danh mục");}
  }
  protected override void OnFormClosing(FormClosingEventArgs e) {
   if(!CanDiscard())e.Cancel=true;base.OnFormClosing(e);
  }
 }
}