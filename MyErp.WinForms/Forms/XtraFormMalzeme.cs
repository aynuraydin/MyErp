using DevExpress.XtraEditors;
using MyErp.Entities.AppClass;
using DevExpress.XtraEditors;
using MyErp.Bll.Managers;
using MyErp.Entities.AppClass;
using MyErp.Entities.DbClass;
using MyErp.WinForms.ExtensionsMethods;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace MyErp.WinForms.Forms
{

    public partial class XtraFormMalzeme : DevExpress.XtraEditors.XtraForm
    {
        public ResultClass ResultClass { get; set; }
        private Malzeme Malzeme;

        public XtraFormMalzeme()
        {
            InitializeComponent();
            Malzeme = new Malzeme();
        }
        public XtraFormMalzeme(int malzemeId)
        {
            InitializeComponent();
            MalzemeManager malzemeManager = new MalzemeManager();
            Malzeme = malzemeManager.GetMalzemeById(malzemeId);
            textEdit1.Text = Malzeme.Ad; // Fixed the property name to 'Text'  
        }
        private void barButtonItemKaydet_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void barButtonItemKaydet_ItemClick_1(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Malzeme.Ad = textEdit1.Text.Trim();
            MalzemeManager malzemeManager = new MalzemeManager();
            ResultClass = Malzeme.Id > 0 ?
                malzemeManager.UpdateMalzeme(Malzeme) :
                malzemeManager.AddMalzeme(Malzeme);
            if (ResultClass.Result)
            {
                this.Close();
            }
            else
            {
                ResultClass.ShowDialog();
            }
        }

        private void XtraFormdDepartment_Load(object sender, EventArgs e)
        {
            ResultClass = new ResultClass();
        }

        private void labelControl2_Click(object sender, EventArgs e)
        {

        }
    }
}
