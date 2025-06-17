using DevExpress.XtraEditors;
using Microsoft.Identity.Client;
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
    public partial class XtraFormMalzemeGrup : DevExpress.XtraEditors.XtraForm
    {
        public ResultClass ResultClass { get; set; }
        MalzemeGrup MalzemeGrup;

        public XtraFormMalzemeGrup()
        {
            InitializeComponent();
            MalzemeGrup = new MalzemeGrup();
        }
        public XtraFormMalzemeGrup(int malzemeGrupId)
        {
            InitializeComponent();
            MalzemeGrupManager malzemeGrupManager = new MalzemeGrupManager();
            MalzemeGrup = malzemeGrupManager.GetMalzemeGrupById(malzemeGrupId);
            textEdit1.Text = MalzemeGrup.GrupAdi; // Corrected line to set the text of the textEdit1 control  
        }


        private void XtraFormMalzemeGrup_Load(object sender, EventArgs e)
        {
            ResultClass = new ResultClass();
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            MalzemeGrup.GrupAdi = textEdit1.Text.Trim();

            MalzemeGrupManager malzemeGrupManager = new MalzemeGrupManager();
            ResultClass = MalzemeGrup.Id > 0 ?
                malzemeGrupManager.UpdateMalzemeGrup(MalzemeGrup) :
                malzemeGrupManager.AddMalzemeGrup(MalzemeGrup);
            ResultClass.ShowDialog();

            if (ResultClass.Result)
            {
                this.Close();
            }
        }
           
    
    }
}