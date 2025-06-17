using DevExpress.XtraEditors;
using MyErp.Bll.Managers;
using MyErp.Entities.AppClass;
using MyErp.Entities.DbClass;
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
    public partial class XtraFormMalzemeGrups : DevExpress.XtraEditors.XtraForm
    {
        public ResultClass ResultClass { get; set; } = new ResultClass();
        public XtraFormMalzemeGrups()
        {
            InitializeComponent();
        }

        private void XtraFormMalzemeGrups_Load(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void gridControl1_Click(object sender, EventArgs e)
        {

        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            XtraFormMalzemeGrup xtraFormMalzemeGrup = new XtraFormMalzemeGrup();
            xtraFormMalzemeGrup.Text = "Yeni Malzeme Grubu Ekle";
            xtraFormMalzemeGrup.ShowDialog();

            if (xtraFormMalzemeGrup.ResultClass.Result)
            {
                RefreshGrid();
            }
        }

        void RefreshGrid()
        {
            MalzemeGrupManager malzemeGrupManager = new MalzemeGrupManager();
            List<MalzemeGrup> malzemeGruplar = malzemeGrupManager.GetAllMalzemeGruplari();
            malzemeGrupBindingSource.DataSource = malzemeGruplar;
        }

        private void barButtonItemUpdate_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            MalzemeGrup malzemeGrup = gridView1.GetFocusedRow() as MalzemeGrup;
            if (malzemeGrup == null)
            {
                XtraMessageBox.Show("Lütfen güncellemek istediğiniz malzeme grubunu seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            XtraFormMalzemeGrup xtraFormMalzemeGrup = new XtraFormMalzemeGrup(malzemeGrup.Id);
            xtraFormMalzemeGrup.Text = "Malzeme Grubu Güncelle";
            xtraFormMalzemeGrup.ShowDialog();

            if (xtraFormMalzemeGrup.ResultClass.Result)
            {
                RefreshGrid();
            }
        }
        
    }
}