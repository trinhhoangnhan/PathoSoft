namespace PathoSoft {
 partial class frmTechnicalCatalog {
  private System.ComponentModel.IContainer components;
  protected override void Dispose(bool disposing) {if(disposing && components!=null)components.Dispose();base.Dispose(disposing);}
  private System.Windows.Forms.DataGridView grid;
  private System.Windows.Forms.ComboBox type;
  private System.Windows.Forms.Button add,save,reload;
  private void InitializeComponent() {
   components=new System.ComponentModel.Container();
   grid=new System.Windows.Forms.DataGridView();type=new System.Windows.Forms.ComboBox();
   add=new System.Windows.Forms.Button();save=new System.Windows.Forms.Button();reload=new System.Windows.Forms.Button();
   var toolbar=new System.Windows.Forms.FlowLayoutPanel();
   toolbar.Dock=System.Windows.Forms.DockStyle.Top;toolbar.Height=42;toolbar.Padding=new System.Windows.Forms.Padding(6);
   type.DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList;type.Width=240;
   type.Items.AddRange(new object[]{"Danh mục trang thiết bị","Danh mục quy trình kỹ thuật"});
   type.SelectedIndexChanged+=new System.EventHandler(this.TypeChanged);
   add.Text="Thêm";save.Text="Lưu dòng";reload.Text="Tải lại";
   add.Click+=new System.EventHandler(this.Add_Click);save.Click+=new System.EventHandler(this.Save_Click);reload.Click+=new System.EventHandler(this.Reload_Click);
   toolbar.Controls.AddRange(new System.Windows.Forms.Control[]{type,add,save,reload});
   grid.Dock=System.Windows.Forms.DockStyle.Fill;grid.AllowUserToAddRows=false;grid.AllowUserToDeleteRows=false;
   grid.AutoGenerateColumns=true;grid.SelectionMode=System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
   grid.MultiSelect=false;grid.AutoSizeColumnsMode=System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
   Controls.Add(grid);Controls.Add(toolbar);Text="Danh mục thiết bị và quy trình kỹ thuật";
   Width=1150;Height=600;StartPosition=System.Windows.Forms.FormStartPosition.CenterParent;
   Load+=new System.EventHandler(this.Form_Load);
  }
 }
}