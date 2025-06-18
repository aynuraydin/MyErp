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
                texteditName.text = Malzeme.Ad;


        }
        private void barButtonItemKaydet_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void barButtonItemKaydet_ItemClick_1(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void XtraFormdDepartment_Load(object sender, EventArgs e)
        {
            ResultClass = new ResultClass();
        }
    }
