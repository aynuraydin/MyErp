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
        private List<MalzemeGrup> malzemeGruplari;  // <- burada tanımla
        private List<OlcuBırımı> olcuBirimleri;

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

          
        }
        




        private void barButtonItemKaydet_ItemClick_1(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OlcuBırımı secilenOlcuBirimi = comboBoxEdit2.SelectedItem as OlcuBırımı;

            if (secilenOlcuBirimi == null)
            {
                XtraMessageBox.Show("Lütfen bir ölçü birimi seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            Malzeme.OlcuBirimiId = secilenOlcuBirimi.Id;
            // Seçimi Malzeme nesnesine ata


            MalzemeGrup malzemeGrup = comboBoxEdit1.SelectedItem as MalzemeGrup;

            if (malzemeGrup == null)
            {
                XtraMessageBox.Show("Lütfen bir malzeme grubu seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            Malzeme.MalzemeGrupId = malzemeGrup.Id; // ID'yi ata
            Malzeme.Ad = textEdit1.Text.Trim();

            Malzeme.stokMiktari = Convert.ToDouble(textEdit2.Text);

            MalzemeManager malzemeManager = new MalzemeManager();
            ResultClass = Malzeme.Id > 0 ?
                malzemeManager.UpdateMalzeme(Malzeme) :
                malzemeManager.AddMalzeme(Malzeme);

            ResultClass.ShowDialog();

            if (ResultClass.Result)
            {
                this.Close();
            }

        }

        private void XtraFormdDepartment_Load(object sender, EventArgs e)
        {
            ResultClass = new ResultClass();
        }

        private void labelControl2_Click(object sender, EventArgs e)
        {

        }

        private void comboBoxEdit1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void XtraFormMalzeme_Load(object sender, EventArgs e)
        {
            ResultClass = new ResultClass();
            using (var context = new AppDbContext())
            {
                malzemeGruplari = context.malzemeGrups.ToList();
                comboBoxEdit1.Properties.Items.Clear();
                comboBoxEdit1.Properties.Items.AddRange(malzemeGruplari);

                OlcuBırımıManager olcuManager = new OlcuBırımıManager();
                olcuBirimleri = olcuManager.GetAllOlcuBirimleri();
                comboBoxEdit2.Properties.Items.Clear();
                comboBoxEdit2.Properties.Items.AddRange(olcuBirimleri.ToArray());

            }
            if (Malzeme != null && Malzeme.Id > 0)
            {
                textEdit1.Text = Malzeme.Ad;
                textEdit2.Text = Malzeme.stokMiktari.ToString();

                comboBoxEdit1.SelectedItem = malzemeGruplari.FirstOrDefault(mg => mg.Id == Malzeme.MalzemeGrupId);
                comboBoxEdit2.SelectedItem = olcuBirimleri.FirstOrDefault(ob => ob.Id == Malzeme.OlcuBirimiId);
            }
        }
    }
}
