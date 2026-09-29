using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTO;
using PathoSoft.Infrastructure;

namespace PathoSoft
{
    public partial class uct_ChupHinhDS : DevExpress.XtraEditors.XtraUserControl
    {
        public uct_ChupHinhDS()
        {
            InitializeComponent();
        }

        public string EnsureStorageFolder(ImageStorageSettingDTO setting, DateTime imageDate)
        {
            return ImageStorageService.EnsureStorageFolder(setting, imageDate);
        }
    }
}
