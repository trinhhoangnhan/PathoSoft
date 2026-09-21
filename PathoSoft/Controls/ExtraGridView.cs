using DevExpress.Data.Filtering;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace PathoSoft.Controls
{
    /// <summary>
    /// GridView dùng chung cho các màn hình danh mục.
    /// Thanh tìm kiếm luôn hiển thị và tìm theo điều kiện chứa chuỗi.
    /// </summary>
    public class ExtraGridView : GridView
    {
        public ExtraGridView()
        {
            ConfigureSearch();
        }

        public ExtraGridView(GridControl ownerGrid)
            : base(ownerGrid)
        {
            ConfigureSearch();
        }

        private void ConfigureSearch()
        {
            OptionsFind.AlwaysVisible = true;
            OptionsFind.Condition = FilterCondition.Contains;
        }
    }
}
