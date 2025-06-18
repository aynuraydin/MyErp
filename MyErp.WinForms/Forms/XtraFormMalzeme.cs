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
            textEdit1.Text = Malzeme.Ad; // Fixed the property name to 'Text'  
        }
        private void barButtonItemKaydet_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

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
           

            string secilenGrupAdi = comboBoxEdit1.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(secilenGrupAdi))
            {
                XtraMessageBox.Show("Lütfen bir malzeme grubu seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Seçilen grup adından ID'yi bul
            var secilenGrup = malzemeGruplari.FirstOrDefault(x => x.GrupAdi == secilenGrupAdi);

            if (secilenGrup == null)
            {
                XtraMessageBox.Show("Seçilen malzeme grubu bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Malzeme.MalzemeGrupId = secilenGrup.Id; // ID'yi ata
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

        private void comboBoxEdit1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void XtraFormMalzeme_Load(object sender, EventArgs e)
        {
            using (var context = new AppDbContext())
            {
                var malzemeGruplari = context.malzemeGrups.ToList();
                comboBoxEdit1.Properties.Items.Clear();
                comboBoxEdit1.Properties.Items.AddRange(malzemeGruplari);

               

            

                OlcuBırımıManager olcuManager = new OlcuBırımıManager();
                olcuBirimleri = olcuManager.GetAllOlcuBirimleri();

                comboBoxEdit2.Properties.Items.AddRange(olcuBirimleri.ToArray()); // Nesneleri direkt ata



            }
            ResultClass = new ResultClass();
        }
    }
}
