using DevExpress.XtraEditors;
using Microsoft.EntityFrameworkCore;
using MyErp.Bll.Managers;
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
    public partial class XtraFormMalzemes : DevExpress.XtraEditors.XtraForm
    {
        public XtraFormMalzemes()
        {
            InitializeComponent();
        }

        private void XtraFormMalzemes_Load(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void barButtonItemEkle_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            XtraFormMalzeme xtraFormMalzeme = new XtraFormMalzeme();
            xtraFormMalzeme.Text = "Yeni Malzeme Ekle";
            xtraFormMalzeme.ShowDialog();

            if (xtraFormMalzeme.ResultClass.Result)
            {
                RefreshGrid();
            }
        }

        private void RefreshGrid()
        {
            MalzemeManager malzemeManager = new MalzemeManager();
            List<Malzeme> malzemes = malzemeManager.GetAllMalzemes();
            malzemeBindingSource.DataSource = malzemes;
        }

        private void barButtonItemGüncelle_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

            Malzeme malzeme = gridView1.GetFocusedRow() as Malzeme;
            if (malzeme == null)
            {
                XtraMessageBox.Show("Lütfen güncellemek istediğiniz malzemeyi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            XtraFormMalzeme xtraFormMalzeme = new XtraFormMalzeme(malzeme.Id);
            xtraFormMalzeme.Text = "Malzeme Güncelle";
            xtraFormMalzeme.ShowDialog();

            if (xtraFormMalzeme.ResultClass.Result)
            {
                RefreshGrid();
            }
        }

        private void XtraFormMalzemes_Load_1(object sender, EventArgs e)
        {

        }
    }
}
