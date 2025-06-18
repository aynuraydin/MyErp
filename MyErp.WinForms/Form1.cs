using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MyErp.WinForms.Forms;

namespace MyErp.WinForms
{
    public partial class Form1 : DevExpress.XtraEditors.XtraForm
    {
        public Form1()
        {
            InitializeComponent();

        }

        void OpenSingleForm(ref Form form)
        {
            Form form1 = form;

            Form ffff = MdiChildren.FirstOrDefault(f => f.Name == form1.Name);

            if (ffff != null)
            {
                ffff.BringToFront();
                return;
            }

            form1.MdiParent = this;
            form1.Show();
        }

        private void accordionControlElement2_Click(object sender, EventArgs e)
        {
            Form xtraFormDepartments = new XtraFormDepartments();
            OpenSingleForm(ref xtraFormDepartments);
        }

        private void accordionControlElement4_Click(object sender, EventArgs e)
        {
            Form xtraFormDepartments = new XtraFormMalzemeGrups();
            OpenSingleForm(ref xtraFormDepartments);
        }

        private void accordionControlMalzeme_Click(object sender, EventArgs e)
        {
            Form xtraFormMalzemes = new XtraFormMalzemes();
            OpenSingleForm(ref xtraFormMalzemes);
        }
    }
}
